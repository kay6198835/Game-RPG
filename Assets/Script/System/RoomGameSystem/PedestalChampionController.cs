
using UIFlow;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PedestalChampionController : InteractiveObjectsRoom
{
    [SerializeField] private PlayerData dataChampition;
    protected override void Awake()
    {
        base.Awake();

    }

    protected override void OnInteract()
    {
        character.SetCharacterData(dataChampition);
        EventManager.Emit(EventID.ON_OPEN_DOOR);
    }

    protected override void SetInteractData()
    {
        interactData = new InteractData
        {
            textMessage = "Press " + interactData.keyCode + " to conversation class",
            keyCode = KeyCode.E
        };
    }

    void Start()
    {
        transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
    }


}