using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Keys and on-screen list of the BossSkillTest scene. Keys only: a click would also be the player's attack.
public class BossSkillTestPanel : MonoBehaviour
{
    // 1-4 are the player's abilities, F1-F3 the class switch of CombatTestBootstrap.
    private static readonly Key[] SkillKeys =
        { Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9, Key.Digit0, Key.Minus, Key.Equals };
    private static readonly string[] SkillKeyNames = { "5", "6", "7", "8", "9", "0", "-", "=" };

    [SerializeField] private BossSkillTestController controller;
    [SerializeField] private float width = 300f;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        IReadOnlyList<AbilityDefinition> abilities = controller.Abilities;
        for (int i = 0; i < abilities.Count && i < SkillKeys.Length; i++)
        {
            if (keyboard[SkillKeys[i]].wasPressedThisFrame) controller.Cast(abilities[i]);
        }
        if (keyboard[Key.T].wasPressedThisFrame) controller.ToggleAI();
        if (keyboard[Key.P].wasPressedThisFrame) controller.ChangePhase();
        if (keyboard[Key.H].wasPressedThisFrame) controller.TogglePlayerImmortal();
        if (keyboard[Key.R].wasPressedThisFrame) controller.Restart();
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(Screen.width - width - 10f, 10f, width, Screen.height - 20f));
        GUILayout.BeginVertical(GUI.skin.box);
        DrawBoss();
        GUILayout.Space(6f);
        GUILayout.Label($"[T] Boss AI: {OnOff(controller.IsAIEnabled)}");
        GUILayout.Label("[P] Change to phase 2");
        GUILayout.Label($"[H] Player immortal: {OnOff(controller.IsPlayerImmortal)}");
        GUILayout.Label("[R] Restart (new boss)");
        GUILayout.Label("[F1-F3] Player class");
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    private void DrawBoss()
    {
        if (controller.Boss == null)
        {
            GUILayout.Label("No boss in this room");
            return;
        }
        GUILayout.Label($"Phase {controller.Phase}   HP {controller.HP:0}   Mana {controller.Mana:0}");
        GUILayout.Label($"State {controller.Boss.StateMachine.CurrentState?.GetType().Name}   Distance {controller.PlayerDistance:0.0}");
        GUILayout.Space(6f);
        IReadOnlyList<AbilityDefinition> abilities = controller.Abilities;
        for (int i = 0; i < abilities.Count && i < SkillKeys.Length; i++)
        {
            AbilityDefinition ability = abilities[i];
            string status = controller.Requested == ability ? "queued" : controller.IsReady(ability) ? "ready" : "cooldown / mana";
            GUILayout.Label($"[{SkillKeyNames[i]}] {ability.name}   {status}");
        }
    }

    private static string OnOff(bool value) => value ? "ON" : "OFF";
}
