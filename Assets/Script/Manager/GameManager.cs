using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField, Min(-1)] private int targetFPS = 30;

    private void Start()
    {
        ApplyFrameRate();
    }

    private void OnValidate()
    {
        if (Application.isPlaying) ApplyFrameRate();
    }

    private void ApplyFrameRate()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFPS;
    }
}
