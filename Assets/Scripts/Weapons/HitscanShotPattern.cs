using ALaDoom.Combat;
using UnityEngine;

namespace ALaDoom.Weapons
{
[CreateAssetMenu(menuName = "A-La-Doom/Weapons/Hitscan Shot", fileName = "HitscanShot")]
public sealed class HitscanShotPattern : ShotPattern
{
    private const int MaxHitsPerRay = 16;

    private static readonly RaycastHit[] Hits = new RaycastHit[MaxHitsPerRay];

    [Header("Pellets"), SerializeField, Min(1)]
    private int _pellets = 1;
    [SerializeField, Min(0f), Tooltip("Max yaw deviation in degrees.")]
    private float _horizontalSpread = 5.6f;
    [SerializeField, Min(0f), Tooltip("Max pitch deviation in degrees.")]
    private float _verticalSpread;
    [SerializeField, Tooltip("The first shot of a trigger pull ignores spread.")]
    private bool _firstShotAccurate;
    [SerializeField, Min(0.1f)] private float _range = 64f;

    [Header("Damage per pellet = base * Random(min..max)"), SerializeField, Min(0)]
    private int _damageBase = 5;
    [SerializeField, Min(0)] private int _damageMinMultiplier = 1;
    [SerializeField, Min(0)] private int _damageMaxMultiplier = 3;

    public override bool Fire(
        Vector3 origin,
        Quaternion aim,
        Transform owner,
        LayerMask hitMask,
        bool isRefire,
        IImpactEffects effects)
    {
        bool accurate = _firstShotAccurate && !isRefire;
        bool hitDamageable = false;
        for (int i = 0; i < _pellets; i++)
        {
            Vector3 direction = accurate ? aim * Vector3.forward : Scatter(aim);
            if (FirePellet(origin, direction, owner, hitMask, effects))
                hitDamageable = true;
        }

        return hitDamageable;
    }

    private Vector3 Scatter(Quaternion aim)
    {
        float yaw = (Random.value - Random.value) * _horizontalSpread;
        float pitch = (Random.value - Random.value) * _verticalSpread;
        return aim * Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
    }

    private bool FirePellet(Vector3 origin, Vector3 direction, Transform owner, LayerMask hitMask,
        IImpactEffects effects)
    {
        int count = Physics.RaycastNonAlloc(origin, direction, Hits, _range, hitMask, QueryTriggerInteraction.Ignore);
        if (!TryFindClosest(count, owner, out RaycastHit hit))
            return false;

        var target = hit.collider.GetComponentInParent<IDamageable>();
        if (target == null)
        {
            effects.Spawn(ImpactKind.Puff, hit.point, hit.normal);
            return false;
        }

        int damage = _damageBase * Random.Range(_damageMinMultiplier, _damageMaxMultiplier + 1);
        target.ApplyDamage(new DamageInfo(damage, hit.point, direction, owner));
        effects.Spawn(target.ImpactKind, hit.point, hit.normal);
        return true;
    }

    private static bool TryFindClosest(int count, Transform owner, out RaycastHit closest)
    {
        closest = default;
        float best = float.PositiveInfinity;
        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = Hits[i];
            if (hit.distance <= 0f || hit.distance >= best || hit.collider.transform.IsChildOf(owner))
                continue;

            best = hit.distance;
            closest = hit;
        }

        return !float.IsPositiveInfinity(best);
    }
}
}