using System.Collections.Generic;
using ALaDoom.Combat;
using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(Collider))]
public sealed class DamageZone : MonoBehaviour
{
    [SerializeField, Min(1)] private int _damage = 2;
    [SerializeField, Min(0.01f)] private float _tickInterval = 0.5f;

    private readonly HashSet<IDamageable> _targetsInside = new();
    private float _timer;

    private void Update()
    {
        if (_targetsInside.Count == 0)
            return;

        _timer += Time.deltaTime;
        if (_timer < _tickInterval)
            return;

        _timer -= _tickInterval;

        var info = new DamageInfo(_damage, transform.position, Vector3.up, transform);
        foreach (IDamageable target in _targetsInside)
            target.ApplyDamage(in info);
    }

    private void OnTriggerEnter(Collider other)
    {
        var damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null)
            return;

        if (_targetsInside.Add(damageable))
        {
            if (_targetsInside.Count == 1)
                _timer = _tickInterval;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null)
            _targetsInside.Remove(damageable);
    }
}
}
