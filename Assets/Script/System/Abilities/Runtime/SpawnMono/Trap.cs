using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Trap : SpawnSummonBase
{
    [SerializeField] private LayerMask _targetMask;
    [SerializeField] private Animator _animator;

    protected override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();
        _animator.enabled = false;
    }

    void OnEnable()
    {

        _animator.enabled = true;
        _animator.Play("Trap", 0, 0f);
        _animator.speed = 0f;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & _targetMask.value) != 0 &&
        other.GetComponent<IEffectReceiver>() != null)
        {
            _context.Target = other;
            _animator.speed = 1f;
        }
    }
    public override void DespawnOneSelf()
    {
        base.DespawnOneSelf();
        _animator.enabled = false;
    }
    public override void Execute()
    {
        Debug.Log("Trap Execute");
        base.Execute();
    }
}