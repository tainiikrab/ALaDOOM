using System;
using ALaDoom.Combat;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace ALaDoom.Effects
{
public sealed class PooledImpactEffects : IImpactEffects, IDisposable
{
    private readonly ObjectPool<ImpactEffect> _blood;
    private readonly ObjectPool<ImpactEffect> _puffs;
    private readonly Action<ImpactEffect> _releaseBlood;
    private readonly Action<ImpactEffect> _releasePuff;
    private readonly Transform _root;
    private readonly ImpactEffectSettings _settings;

    public PooledImpactEffects(ImpactEffectSettings settings)
    {
        _settings = settings;
        _root = new GameObject("ImpactEffects").transform;
        _puffs = CreatePool(settings.PuffPrefab);
        _blood = CreatePool(settings.BloodPrefab);
        _releasePuff = _puffs != null ? _puffs.Release : null;
        _releaseBlood = _blood != null ? _blood.Release : null;
    }

    public void Dispose()
    {
        _puffs?.Dispose();
        _blood?.Dispose();
        if (_root != null)
            Object.Destroy(_root.gameObject);
    }

    public void Spawn(ImpactKind kind, Vector3 point, Vector3 normal)
    {
        Vector3 position = point + normal * _settings.SurfaceOffset;
        switch (kind)
        {
            case ImpactKind.Puff:
                SpawnFrom(_puffs, _releasePuff, position, "Puff");
                break;
            case ImpactKind.Blood:
                SpawnFrom(_blood, _releaseBlood, position, "Blood");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
        }
    }

    private static void SpawnFrom(
        ObjectPool<ImpactEffect> pool,
        Action<ImpactEffect> release,
        Vector3 position,
        string name)
    {
        pool.Get().Play(position, release);
    }

    private ObjectPool<ImpactEffect> CreatePool(ImpactEffect prefab)
    {
        if (prefab == null)
            return null;

        return new ObjectPool<ImpactEffect>(
            () => Object.Instantiate(prefab, _root),
            effect => effect.gameObject.SetActive(true),
            effect => effect.gameObject.SetActive(false),
            effect =>
            {
                if (effect != null)
                    Object.Destroy(effect.gameObject);
            },
            false,
            _settings.DefaultCapacity,
            _settings.MaxPooled);
    }
}
}