using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Trap : SpawnSummonBase
{
    [SerializeField] private LayerMask _targetMask;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _damage;

    protected override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();
        _animator.enabled = false;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & _targetMask.value) != 0)
        {
            _animator.enabled = true;
            _context.Target = other;
        }
    }
    public override void DespawnOneSelf()
    {
        base.DespawnOneSelf();
        _animator.enabled = false;
    }

    public override void Execute()
    {
        base.Execute();
    }
}