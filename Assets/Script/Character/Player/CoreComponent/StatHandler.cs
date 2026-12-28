using UnityEngine;

public class StatHandler : StatHandlerBase<Core>, IPlayerStatService
{
    WalletComponent wallet;
    [SerializeField] private int requiredExp;
    [SerializeField] private int maxLevel = GameConstants.SettingStats.LEVEL_MAX;
    [Tooltip("Coins for the next level = base cost x level ^ exponent, rounded up.")]
    [SerializeField, Range(1f, 200f)] private float levelUpBaseCost = 15f;
    [SerializeField, Range(1f, 3f)] private float levelUpCostExponent = 1.3f;

    protected override void Start()
    {
        base.Start();
        core.GetCoreComponent(out wallet);
    }
    public int GetLevelUpStatsBonus()
    {
        return Sheet != null ? Sheet.GetLevelUpStatsBonus() : 0;
    }

    public void AddPrimaryPoint(StatType statType, int amount)
    {
        // amount must be forwarded: Decrease/Revert pass a negative value.
        Sheet?.AddPrimaryPoint(statType, amount);
    }

    public bool TryLevelup()
    {
        // 0 = no next level (max level reached): never charge for it.
        int cost = GetRequiredExpForNextLevel();
        if (cost <= 0 || Sheet == null || wallet == null) return false;
        if (!wallet.TryPayCoin(cost)) return false;
        if (Sheet.LevelUp()) return true;

        wallet.AddCoins(cost);
        return false;
    }

    private int GetRequiredExpForNextLevel()
    {
        int currentLevel = GetLevel();
        if (currentLevel < 1 || currentLevel >= maxLevel)
            return 0;

        requiredExp = Mathf.CeilToInt(levelUpBaseCost * Mathf.Pow(currentLevel, levelUpCostExponent));

        return requiredExp;
    }

    public int GetLevelUpRequiredExp()
    {
        return GetRequiredExpForNextLevel();
    }
}
