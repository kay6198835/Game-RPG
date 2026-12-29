using UnityEditor;

/// <summary>Hides Ability Bindings: a boss reads its Summon and Skills, not the player's slots.</summary>
[CustomEditor(typeof(BossData), true)]
[CanEditMultipleObjects]
public class BossDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "m_Script", "abilityBindings");
        serializedObject.ApplyModifiedProperties();
    }
}
