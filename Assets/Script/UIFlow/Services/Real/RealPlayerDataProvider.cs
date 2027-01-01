using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIFlow
{
    /// <summary>
    /// Cầu nối tới nhân vật thật trong LoadRandomMap. Đã nối:
    /// - Máu / mana hiện tại (IVitalComponent) và tối đa + level + chỉ số (IStatService) → HUD, bảng Nhân vật.
    /// - Hotbar từ CharacterData.AbilityBindings (4 ô Primary/Secondary/Utility/Ultimate = phím 1–4) và
    ///   cooldown thật từ AbilityHolder.AbilityCooldownStarted.
    /// - Sự kiện chết (ON_PLAYER_DEATH) → Game Over.
    /// - Cộng điểm chỉ số ở tab Nhân vật qua StatPointSession (IPlayerStatService của chính Player) — thay UI stats cũ
    ///   (StatsUIController) từng nằm trong Canvas của LoadRandomMap.
    ///
    /// Cách tìm Player mà không dùng FindObjectOfType: Player tự báo ON_PLAYER_READY (kèm ICharacter gốc)
    /// sau khi máu/mana được nạp. Provider được tạo sẵn từ UIBootstrap ở scene Menu/Loading, nên luôn nghe kịp
    /// trước khi LoadRandomMap chạy Start(). Từ ICharacter gốc, lấy từng thành phần bằng GetComponentInChildren
    /// (đúng quy ước ADR-0005).
    ///
    /// Lưu ý: từ 49c58e35 PlayerDeathState bắn ON_PLAYER_DEATH một lần (frame AnimationOnAction); cờ _deathReported
    /// vẫn giữ để PlayerDied chắc chắn chỉ chạy một lần mỗi lần chết.
    /// </summary>
    public class RealPlayerDataProvider : IPlayerDataProvider, IDisposable
    {
        private const string DefaultName = GameConstants.UIText.NO_CLASS;

        // Các ô của hotbar theo thứ tự hiển thị, kèm phím trong PlayerInput.inputactions (map Control).
        private static readonly (AbilitySlot slot, string key)[] HotbarSlots =
        {
            (AbilitySlot.Primary, "1"),
            (AbilitySlot.Secondary, "2"),
            (AbilitySlot.Utility, "3"),
            (AbilitySlot.Ultimate, "4"),
        };
        // Thứ tự enum: chỉ số chính (0–4) trước, chỉ số phụ (100+) sau.
        private static readonly StatType[] StatTypes = (StatType[])Enum.GetValues(typeof(StatType));
        private static readonly Color EmptySlotColor = new(1f, 1f, 1f, 0.08f);
        private static readonly Color BoundSlotColor = new(0.95f, 0.85f, 0.4f);

        private readonly PlayerStatsData _stats = new() { characterName = DefaultName, className = DefaultName, level = 1 };
        private readonly List<SkillSlotData> _hotbar = new();
        private readonly List<AbilityDefinition> _hotbarAbilities = new();   // Same order as _hotbar; null = empty slot
        private readonly List<SkillNodeData> _skillTree = new();
        private readonly List<StatRowData> _statRows = new();
        private IVitalComponent _vital;
        private IPlayerStatService _statService;
        private IStatService<Core> _statEvents;
        private IWallet _wallet;
        private CoreBase _core;
        private AbilityHolder _abilityHolder;
        private StatPointSession _statSession;
        private bool _deathReported;
        private IStatusFeed _statusFeed;

        public event Action<PlayerStatsData> StatsChanged;
        public event Action PlayerDied;
        public event Action HotbarChanged;
        public event Action HotbarCostsChanged;
        public event Action<StatusChangeKind, StatusIconData> StatusesChanged;

        public int GetStatuses(List<StatusIconData> buffer)
        {
            if (_statusFeed == null)
            {
                buffer.Clear();
                return 0;
            }
            return _statusFeed.CopyStatuses(buffer);
        }

        public int SkillPoints => 0;

        public RealPlayerDataProvider()
        {
            EventManager.Resgister(EventID.ON_PLAYER_DEATH, OnPlayerDeath);
            EventManager.Resgister(EventID.ON_PLAYER_READY, OnPlayerReady);
        }

        public void Dispose()
        {
            EventManager.UnResgister(EventID.ON_PLAYER_DEATH, OnPlayerDeath);
            EventManager.UnResgister(EventID.ON_PLAYER_READY, OnPlayerReady);
            Unbind();
        }

        public PlayerStatsData GetStats()
        {
            RefreshStats();
            return _stats;
        }

        public IReadOnlyList<SkillSlotData> GetHotbar() => _hotbar;

        // TODO: nối logic thật — project chưa có cây kỹ năng (chỉ có TalentManager hardcode).
        public IReadOnlyList<SkillNodeData> GetSkillTree() => _skillTree;

        public bool TryUnlockSkill(string skillId) => false;

        public int UnspentStatPoints => _statSession?.PointsRemaining ?? 0;
        public int CurrentCoins => _wallet?.GetCurrentCoin() ?? 0;
        public int CostLevelUp => _statService?.GetLevelUpRequiredExp() ?? 0;
        public bool CanLevelUp => CostLevelUp > 0 && CurrentCoins >= CostLevelUp;

        public int StatPointsAtOpen => _statSession?.PointsAtOpen ?? 0;

        public bool CanRespec => _statSession != null && _statSession.CanRestore;

        public IReadOnlyList<StatRowData> GetStatRows()
        {
            _statRows.Clear();
            if (_statService == null) return _statRows;

            // Đọc thẳng Stat: StatSheet.RecalculateAll() ghi kết quả vào Stat, StatsViewDTO chỉ là bản copy hiển thị.
            foreach (StatType type in StatTypes)
            {
                Stat stat = _statService.GetStat(type);
                if (stat == null) continue;
                _statRows.Add(new StatRowData
                {
                    statType = type,
                    statName = GameConstants.StatTypeName.TryGetValue(type, out string name) ? name : type.ToString(),
                    finalValue = stat.FinalValue,
                    equipmentValue = stat.EquipmentValue,
                    isPrimary = type.IsPrimary(),
                    spentThisSession = _statSession?.SpentThisSession(type) ?? 0,
                });
            }
            return _statRows;
        }

        public void BeginStatSession()
        {
            if (_statSession == null) return;
            _statSession.Begin();
        }

        public bool TryChangeStat(StatType statType, int delta)
        {
            if (_statSession == null || delta == 0) return false;
            bool changed = delta > 0 ? _statSession.TryIncrease(statType) : _statSession.TryDecrease(statType);
            if (changed) OnVitalsChanged();   // Max HP/Mana đổi theo VIT/INT → HUD và tab Nhân vật vẽ lại
            return changed;
        }

        public bool TryLevelUp()
        {
            if (_statService == null || !_statService.TryLevelup()) return false;
            _statSession?.SyncPoints();
            OnVitalsChanged();
            return true;
        }

        public void AcceptStats()
        {
            if (_statSession == null) return;
            _statSession.Accept();
            OnVitalsChanged();
        }

        public void RevertStats()
        {
            if (_statSession == null || !_statSession.HasChanges) return;
            _statSession.Revert();
            OnVitalsChanged();
        }

        public void RespecStats()
        {
            if (_statSession == null) return;
            _statSession.Restore();
            OnVitalsChanged();
        }

        public void Respawn()
        {
            // Gameplay hiện không có đường hồi sinh tại chỗ (BUG-087), nên "hồi sinh" = load lại scene gameplay.
            // Player mới sẽ báo ON_PLAYER_READY và provider tự gắn lại.
            _deathReported = false;
            SceneFlow.EnterGameplay();
        }

        private void OnPlayerReady(object payload)
        {
            if (payload is not ICharacter character) return;
            // Chạy bên trong VitalStatsComponent.Reborn() của gameplay → không để lỗi UI ném ngược vào đó.
            try
            {
                Bind(character);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void Bind(ICharacter character)
        {
            Unbind();
            Transform root = character.Transform;
            _vital = root.GetComponentInChildren<IVitalComponent>();
            _statService = root.GetComponentInChildren<IPlayerStatService>();
            _abilityHolder = root.GetComponentInChildren<AbilityHolder>();
            _wallet = root.GetComponentInChildren<IWallet>();
            if (_vital == null || _statService == null)
            {
                Debug.LogWarning("[RealPlayerDataProvider] Player thiếu IVitalComponent hoặc IStatService — HUD không có dữ liệu.");
                Unbind();
                return;
            }

            // IStatService chỉ là phần chung player/enemy; cộng điểm cần bản của player (IPlayerStatService).
            if (_statService is IPlayerStatService playerStatService) _statSession = new StatPointSession(playerStatService);

            _deathReported = false;
            _vital.CurrentStatsChanged += OnVitalChanged;
            _statEvents = root.GetComponentInChildren<IStatService<Core>>();
            _statEvents?.ResignStatsChange(OnStatChanged);
            if (_abilityHolder != null) _abilityHolder.AbilityCooldownStarted += OnCooldownStarted;
            _statusFeed = root.GetComponentInChildren<IStatusFeed>();
            if (_statusFeed != null) _statusFeed.StatusesChanged += OnStatusesChanged;
            OnStatusesChanged(StatusChangeKind.Cleared, default);

            _core = root.GetComponentInChildren<CoreBase>();
            BuildHotbar(_core);
            RefreshHotbarCosts();
            HotbarChanged?.Invoke();
            OnVitalsChanged();
        }

        private void Unbind()
        {
            if (_vital != null) _vital.CurrentStatsChanged -= OnVitalChanged;
            _statEvents?.UnResignStatsChange(OnStatChanged);
            _statEvents = null;
            if (_abilityHolder != null) _abilityHolder.AbilityCooldownStarted -= OnCooldownStarted;
            bool hadStatusFeed = _statusFeed != null;
            if (_statusFeed != null) _statusFeed.StatusesChanged -= OnStatusesChanged;
            _statusFeed = null;
            if (hadStatusFeed) OnStatusesChanged(StatusChangeKind.Cleared, default);
            _vital = null;
            _core = null;
            _statService = null;
            _abilityHolder = null;
            _statSession = null;
        }

        // Raised from inside the receiver's Update / ApplyStatus: a UI exception must not break the gameplay loop.
        private void OnStatusesChanged(StatusChangeKind kind, StatusIconData data)
        {
            try
            {
                StatusesChanged?.Invoke(kind, data);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        // HUD chỉ hiện HP / Mana; các vital khác (Coin) không cần vẽ lại.
        private void OnVitalChanged(VitalStatType vitalStatType)
        {
            if (vitalStatType == VitalStatType.HP || vitalStatType == VitalStatType.Mana) OnVitalsChanged();
            RefreshHotbarCosts();
        }

        // INT scales the costs; an item or a buff can move it without touching HP or Mana.
        private void OnStatChanged(StatType statType)
        {
            if (statType == StatType.INT) RefreshHotbarCosts();
        }

        private void OnVitalsChanged()
        {
            // Hàm này chạy BÊN TRONG VitalStatsBase.Reduction/Recovery của gameplay: lỗi ở UI không được
            // ném ngược vào đó (sẽ làm hỏng luồng nhận damage), nên chặn và log tại đây.
            try
            {
                RefreshStats();
                StatsChanged?.Invoke(_stats);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void RefreshStats()
        {
            // Tên / class lấy từ save đang chơi (game chưa lưu tên trong gameplay).
            SaveSlotData save = FindSelectedSave();
            _stats.characterName = save != null && !string.IsNullOrEmpty(save.characterName) ? save.characterName : DefaultName;
            // Class = the PlayerData currently applied (changes when a Champion pedestal swaps it); save only as fallback.
            _stats.className = _core != null && _core.Data != null ? _core.Data.DisplayName
                : save != null && !string.IsNullOrEmpty(save.className) ? save.className : DefaultName;

            if (save != null) save.className = _stats.className;

            if (_vital == null || _statService == null) return;

            // Giá trị hiện tại được nạp từ chính GetFullStat() (VitalStatsBase.Reborn), nên cùng bộ khóa:
            // kiểm tra khóa ở đây tránh KeyNotFoundException của GetCurrentStatValue (BUG-066).
            Dictionary<StatType, float> full = _statService.GetFullStat();
            _stats.level = _statService.GetLevel();
            _stats.maxHP = _statService.GetStatValue(StatType.HP);
            _stats.maxMana = _statService.GetStatValue(StatType.Mana);
            _stats.currentHP = _vital.GetCurrentStatValue(VitalStatType.HP);
            _stats.currentMana = _vital.GetCurrentStatValue(VitalStatType.Mana);
            //_stats.currentHP = full.ContainsKey(StatType.HP) ? _vital.GetCurrentStatValue(VitalStatType.HP) : 0f;
            // TODO: nối logic thật — gameplay chưa có EXP; expToNextLevel = 0 thì HUD ẩn thanh EXP.
            _stats.exp = _wallet.GetCurrentCoin();
            _stats.expToNextLevel = _statService.GetLevelUpRequiredExp();

            _stats.attributes.Clear();
            foreach (KeyValuePair<StatType, float> pair in full)
            {
                _stats.attributes.Add(new StatLine(pair.Key.ToString(), pair.Value));
            }
        }

        private void BuildHotbar(CoreBase core)
        {
            _hotbar.Clear();
            _hotbarAbilities.Clear();
            List<AbilityBinding> bindings = core != null && core.Data != null ? core.Data.AbilityBindings : null;

            foreach ((AbilitySlot slot, string key) in HotbarSlots)
            {
                AbilityDefinition ability = FindAbility(bindings, slot);
                _hotbarAbilities.Add(ability);
                _hotbar.Add(new SkillSlotData
                {
                    keyLabel = key,
                    skillName = ability != null ? ability.DisplayName : string.Empty,
                    icon = ability != null ? ability.Icon : null,
                    iconColor = ability != null ? BoundSlotColor : EmptySlotColor,
                    cooldownSeconds = ability != null ? ability.Cooldown : 0f,
                });
            }
        }

        private void RefreshHotbarCosts()
        {
            // Chạy bên trong Reduction/Recovery của gameplay như OnVitalsChanged: không để lỗi UI ném ngược vào đó.
            try
            {
                if (_abilityHolder == null) return;
                bool changed = false;
                for (int i = 0; i < _hotbar.Count; i++) changed |= RefreshCosts(_hotbar[i].costs, _hotbarAbilities[i]);
                if (changed) HotbarCostsChanged?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private bool RefreshCosts(List<SkillCostData> shown, AbilityDefinition ability)
        {
            if (ability == null) return false;

            bool changed = false;
            int count = 0;
            foreach (StatCost cost in ability.Costs)
            {
                if (cost == null) continue;
                float amount = AbilityDefinition.GetCost(cost, _abilityHolder);
                if (amount <= 0f) continue;

                SkillCostData data = new(cost.statType, amount, amount <= _abilityHolder.GetCurrentStatValue(cost.statType));
                if (count == shown.Count)
                {
                    shown.Add(data);
                    changed = true;
                }
                else if (!shown[count].Equals(data))
                {
                    shown[count] = data;
                    changed = true;
                }
                count++;
            }

            if (count < shown.Count)
            {
                shown.RemoveRange(count, shown.Count - count);
                changed = true;
            }
            return changed;
        }

        private static AbilityDefinition FindAbility(List<AbilityBinding> bindings, AbilitySlot slot)
        {
            if (bindings == null) return null;
            foreach (AbilityBinding binding in bindings)
            {
                if (binding != null && binding.Slot == slot && binding.Ability != null) return binding.Ability;
            }
            return null;
        }

        private void OnCooldownStarted(AbilitySlot slot, float duration)
        {
            int index = Array.FindIndex(HotbarSlots, entry => entry.slot == slot);
            if (index < 0) return;
            if (index < _hotbar.Count) _hotbar[index].cooldownSeconds = duration;
            UIEvents.UseSkill(index);
        }

        private static SaveSlotData FindSelectedSave()
        {
            ISaveProvider saves = UIServices.Save;
            foreach (SaveSlotData slot in saves.GetSlots())
            {
                if (slot.slotIndex == saves.SelectedSlot) return slot;
            }
            return null;
        }

        private void OnPlayerDeath(object _)
        {
            if (_deathReported) return;
            _deathReported = true;
            PlayerDied?.Invoke();
        }
    }
}
