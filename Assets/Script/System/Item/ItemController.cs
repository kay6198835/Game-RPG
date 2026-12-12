using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
public class ItemController : InteractiveObjects
{
    [SerializeField] private SpriteRenderer ItemSprite;
    [SerializeField] private string NameItem;
    [SerializeField] private Animator animator;
    [SerializeField] private IReadOnlyList<ItemEffectDefinitionSO> effects;
    [SerializeField] private AnimationClip baseIdleClip;
    private AnimatorOverrideController overrideController;

    protected override void Awake()
    {
        base.Awake();
        ItemSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = overrideController;
    }

    public void SetDataItem(ItemSO data)
    {
        ItemSprite.sprite = data.ItemSprite;
        name = data.ItemName;
        effects = data.Effects;

        bool hasClip = data.AnimationClip != null;
        animator.enabled = hasClip;
        if (!hasClip) return;
        overrideController[baseIdleClip] = data.AnimationClip;
        animator.Play(0, 0, 0f);
    }

    public override bool Interact(Interact interactor)
    {
        if (interactor == null)
        {
            Debug.LogWarning("Interact: interactor is null");
            return false;
        }
        ICharacter target = interactor.GetComponentInParent<ICharacter>();
        if (target == null)
        {
            Debug.LogWarning("Interact: interactor has no owning character");
            return false;
        }
        foreach (var effect in effects)
        {
            if (effect == null)
            {
                Debug.LogWarning("Interact: effect is null");
                continue;
            }
            effect.Apply(target);
        }
        EventManager.Emit(EventID.ON_COLLECT_ITEM, gameObject);
        return true;
    }


}