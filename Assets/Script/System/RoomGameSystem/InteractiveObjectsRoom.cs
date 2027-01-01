using UnityEngine;
using UIFlow;
[RequireComponent(typeof(CircleCollider2D))]
public abstract class InteractiveObjectsRoom : InteractiveObjects
{
    [SerializeField] protected CircleCollider2D circleCollider;
    protected ICharacter character;
    [SerializeField] protected LayerMask layerMask;
    [SerializeField] protected InteractData interactData;

    public override bool Interact(Interact interactor)
    {
        character = interactor.GetComponentInParent<ICharacter>();
        if (character != null)
        {
            OnInteract();
            if (OpensDoorOnInteract) EventManager.Emit(EventID.ON_OPEN_DOOR);
            return true;
        }
        return false;
    }
    protected virtual void OnEnable() => Setup();
    protected virtual void OnDisable() => Cleanup();
    protected virtual void Setup() { }
    protected virtual void Cleanup() { character = null; }
    protected abstract void OnInteract();
    // False when the interaction is only a request (class preview) and the object opens the door itself later.
    protected virtual bool OpensDoorOnInteract => true;
    protected abstract void SetInteractData();

    protected override void Awake()
    {
        base.Awake();
        circleCollider = GetComponent<CircleCollider2D>();
        layerMask = LayerMask.GetMask(GameConstants.LayerName.PLAYER);
        SetInteractData();
    }

    private bool IsInLayerMask(int layer) => (layerMask.value & (1 << layer)) != 0;

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsInLayerMask(collision.gameObject.layer))
        {
            UIEvents.SwitchInteractiveNotification(interactData);
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {

        if (IsInLayerMask(collision.gameObject.layer))
        {
            UIEvents.SwitchInteractiveNotification();
        }
    }
}