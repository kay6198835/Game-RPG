using UnityEngine;

// Renders the MapGridController sprites (layer Minimap) into a RenderTexture that the HUD shows.
// Culling mask, target texture and orthographic size are set in the Inspector.
[RequireComponent(typeof(Camera))]
public class MinimapCamera : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _zOffset = -10f;

    private void LateUpdate()
    {
        if (_target == null) return;
        Vector3 position = _target.position;
        transform.position = new Vector3(position.x, position.y, position.z + _zOffset);
    }
}
