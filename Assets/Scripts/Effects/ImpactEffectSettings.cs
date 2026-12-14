using System;
using UnityEngine;

namespace ALaDoom.Effects
{
[Serializable]
public sealed class ImpactEffectSettings
{
    [SerializeField] private ImpactEffect _puffPrefab;
    [SerializeField] private ImpactEffect _bloodPrefab;
    [SerializeField, Min(0)] private int _defaultCapacity = 16;
    [SerializeField, Min(1)] private int _maxPooled = 64;
    [SerializeField, Min(0f), Tooltip("Distance from the walls")]
    private float _surfaceOffset = 0.125f;

    public ImpactEffect PuffPrefab => _puffPrefab;

    public ImpactEffect BloodPrefab => _bloodPrefab;

    public int DefaultCapacity => _defaultCapacity;

    public int MaxPooled => _maxPooled;

    public float SurfaceOffset => _surfaceOffset;
}
}