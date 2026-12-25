using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Reports positions, not hits: each wave runs the SubEffects once per point, with
/// <see cref="AbilityContext.TargetPoint"/> on that point, the wave's radius in AreaRadius and no Target. A Delivery SubEffect acts there
/// (SpawnSummonEffect with PositionType = Target); it finds who is hit and carries the Payloads.
/// </summary>
public class WavePointEmitter : SpawnSummonBase
{
    [SerializeField]
    private List<DirImpactWave> dirsImpactWave;
    [SerializeField, Tooltip("Runtime: set bởi SetDir(). Editor: chọn dir để xem gizmo")]
    private int dirIndex;
    private List<ImpactWave> waves;          // mỗi phần tử ứng với 1 frame impact

    public override void Launch(float lifetime, AbilityContext context, Action<AbilityContext> callback)
    {
        base.Launch(lifetime, context, callback);
        SetDir(_context.DirectionIndex);
    }

    // Gọi khi object được enable, trước khi animation chạy tới wave đầu tiên
    private void SetDir(int index)
    {
        if (index < 0 || index >= dirsImpactWave.Count)
        {
            Debug.LogWarning($"[WavePointEmitter] dir {index} out of range (0..{dirsImpactWave.Count - 1})", this);
            waves = null;
            return;
        }
        dirIndex = index;
        waves = dirsImpactWave[index].waves;
        animator.SetFloat("Dir", index);
        animator.Update(0f);
    }

    // Gọi từ Animation Event (clip RainArrows_dir N), Int = index của wave
    public void OnArrowImpact(int waveIndex)
    {
        if (waves == null) return;
        if (waveIndex < 0 || waveIndex >= waves.Count) return;
        if (waves[waveIndex].points == null || waves[waveIndex].points.Length == 0) return;

        //Debug.Log($"OnArrowImpact {waveIndex} {waves[waveIndex].points.Length}");
        DamageEnemiesInWave(waveIndex);
    }
    // Some Meteor clips call this by name from their Animation Event: do not rename.
    private void DamageEnemiesInWave(int waveIndex)
    {
        // The context is shared by every effect of this cast: restore it afterwards.
        Vector3 previousPoint = _context.TargetPoint;
        float previousRadius = _context.AreaRadius;
        _context.AreaRadius = waves[waveIndex].radius;
        foreach (Vector2 p in waves[waveIndex].points)
        {
            _context.TargetPoint = transform.position + (Vector3)p;
            _context.Target = null;
            base.Execute();
        }
        _context.TargetPoint = previousPoint;
        _context.AreaRadius = previousRadius;
    }

    void OnDrawGizmosSelected()
    {
        if (dirsImpactWave == null || dirIndex < 0 || dirIndex >= dirsImpactWave.Count) return;
        var dir = dirsImpactWave[dirIndex];
        if (dir.waves == null) return;
        foreach (var w in dir.waves)
        {
            if (w.points == null) continue;
            // Phần tử thêm bằng nút "+" trong Inspector bị Unity zero-init (bỏ qua initializer): alpha = 0, radius = 0
            var color = w.gizmoColor;
            if (color.a <= 0f) color.a = 1f;
            Gizmos.color = color;
            float radius = w.radius > 0f ? w.radius : 0.3f;
            foreach (var p in w.points)
                Gizmos.DrawWireSphere(transform.position + (Vector3)p, radius);
        }
    }
}

[System.Serializable]
public class ImpactWave
{
    public Vector2[] points;
    [Tooltip("Size of the DamageArea spawned at each point. 0 keeps the size of its prefab.")]
    public float radius = 0.3f;
    public Color gizmoColor = Color.black;
}   // các điểm tên rơi trong 1 frame
[System.Serializable]
public class DirImpactWave
{
    public List<ImpactWave> waves;
}   // các frame của 1 hướng bắn