using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Runs the SubEffects at the points of each wave, with <see cref="AbilityContext.TargetPoint"/> on the point and the
/// wave's radius in AreaRadius. The radius picks the mode of the wave:
/// <br/>0: once per point, without a Target. For Deliveries (spawn an enemy, a meteor, a DamageArea).
/// <br/>Above 0: once per character of Enemy Mask in that radius, which is the Target. For Payloads (damage, slow).
/// A Delivery here would also run once per character, so do not mix the two in one emitter.
/// </summary>
public class WavePointEmitter : SpawnSummonBase
{
    [SerializeField]
    private List<DirImpactWave> dirsImpactWave;
    [SerializeField, Tooltip("Runtime: set bởi SetDir(). Editor: chọn dir để xem gizmo")]
    private int dirIndex;
    private List<ImpactWave> waves;          // mỗi phần tử ứng với 1 frame impact
    [SerializeField, Tooltip("Who the waves with a radius hit.")]
    private LayerMask enemyMask;
    [SerializeField, Min(1)] private int maxTargetsPerPoint = 16;

    private Collider2D[] _hitBuffer;
    private readonly HashSet<Collider2D> _hitThisWave = new();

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
        animator.SetFloat(GameConstants.AnimationName.Parameter.DIR, index);
        animator.Update(0f);
    }

    // Gọi từ Animation Event (clip RainArrows_dir N), Int = index của wave
    public void OnWaveImpact(int waveIndex)
    {
        if (waves == null) return;
        if (waveIndex < 0 || waveIndex >= waves.Count) return;
        if (waves[waveIndex].points == null || waves[waveIndex].points.Length == 0) return;

        //Debug.Log($"OnArrowImpact {waveIndex} {waves[waveIndex].points.Length}");
        OnImpact(waveIndex);
    }
    // Some Meteor clips call this by name from their Animation Event: do not rename.
    private void OnImpact(int waveIndex)
    {
        // The context is shared by every effect of this cast: restore it afterwards.
        Vector3 previousPoint = _context.TargetPoint;
        float previousRadius = _context.AreaRadius;
        _context.AreaRadius = waves[waveIndex].radius;
        _hitThisWave.Clear();
        foreach (Vector2 p in waves[waveIndex].points)
        {
            _context.TargetPoint = WorldPoint(p);
            _context.Target = null;
            if (waves[waveIndex].radius <= 0f) base.Execute();
            else HitCharacters(_context.TargetPoint, waves[waveIndex].radius);
        }
        _context.Target = null;
        _context.TargetPoint = previousPoint;
        _context.AreaRadius = previousRadius;
    }

    // Follows the rotation of the spawned object, like its picture. Not TransformPoint: the points ignore the scale.
    private Vector3 WorldPoint(Vector2 point) => transform.position + transform.rotation * (Vector3)point;

    // One hit per character and wave, even where the points of the wave overlap.
    private void HitCharacters(Vector2 point, float radius)
    {
        _hitBuffer ??= new Collider2D[Mathf.Max(1, maxTargetsPerPoint)];
        int count = Physics2D.OverlapCircleNonAlloc(point, radius, _hitBuffer, enemyMask);
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = _hitBuffer[i];
            // INegativeReceiver is only the hurtbox marker here.
            if (!hit.TryGetComponent(out INegativeReceiver _) || !_hitThisWave.Add(hit)) continue;
            _context.Target = hit;
            base.Execute();
        }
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
                Gizmos.DrawWireSphere(WorldPoint(p), radius);
        }
    }
}

[System.Serializable]
public class ImpactWave
{
    public Vector2[] points;
    [Tooltip("Hit radius. 0: the wave hits nobody and only runs the SubEffects at its points (spawn).")]
    public float radius = 0.3f;
    public Color gizmoColor = Color.black;
}   // các điểm tên rơi trong 1 frame
[System.Serializable]
public class DirImpactWave
{
    public List<ImpactWave> waves;
}   // các frame của 1 hướng bắn