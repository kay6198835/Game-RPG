using UnityEngine;

public class BossCore : CoreBase
{
    [SerializeField] protected Boss boss;

    public Boss Boss => boss;
    // The fallback covers components that read Data before this Awake has run.
    public override CharacterData Data
    {
        get
        {
            if (boss == null) boss = GetComponentInParent<Boss>();
            return boss != null ? boss.Data : null;
        }
    }

    protected override void Awake()
    {
        boss = GetComponentInParent<Boss>();
        base.Awake();
    }
}
