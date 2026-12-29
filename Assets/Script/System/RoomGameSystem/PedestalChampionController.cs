
using UIFlow;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PedestalChampionController : InteractiveObjectsRoom
{
    [SerializeField] private ClassPreviewData preview;

    protected override bool OpensDoorOnInteract => false;

    protected override void OnInteract()
    {
        if (preview == null || preview.ClassData == null)
        {
            Debug.LogError($"[{name}] ClassPreviewData or its Class Data is not assigned; class cannot be picked.", this);
            return;
        }
        ICharacter picker = character;
        if (!UIEvents.RequestClassPreview(preview, () => ApplyClass(picker))) ApplyClass(picker);
    }

    private void ApplyClass(ICharacter picker)
    {
        picker.SetCharacterData(preview.ClassData);
        EventManager.Emit(EventID.ON_OPEN_DOOR);
    }

    protected override void SetInteractData()
    {
        interactData.textMessage = "Press " + interactData.keyCode + " to conversation class";
    }

    void Start()
    {
        transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
    }
}