
using UIFlow;
using Unity.VisualScripting;
using UnityEngine;

public class BonfireController : InteractiveObjectsRoom
{
    private IVitalComponent<CoreBase> vital;
    protected override void Awake()
    {
        base.Awake();
        interactData.textMessage = "Press " + interactData.keyCode.ToString() + " to open stats";
    }

    protected override void OnInteract()
    {
        UIEvents.RequestStats();
        character.Core.TryGetCapability(out vital);
        vital.ResetVital();
    }

    protected override void SetInteractData()
    {
        interactData = new InteractData
        {
            textMessage = "Press " + interactData.keyCode + " to upgrade stats",
            keyCode = KeyCode.E
        };
    }
}