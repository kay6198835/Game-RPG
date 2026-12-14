
using UIFlow;
using Unity.VisualScripting;
using UnityEngine;

public class BonfireController : InteractiveObjectsRoom
{
    protected override void Awake()
    {
        base.Awake();
        interactData.textMessage = "Press " + interactData.keyCode.ToString() + " to open stats";

    }

    protected override void OnInteract()
    {
        UIEvents.RequestStats();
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