using UnityEngine;
using UnityEngine.Events;

namespace ALaDoom.Combat
{
public sealed class Damageable : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int _maxHealth = 20;
    [SerializeField] private ImpactKind _impactKind = ImpactKind.Puff;
    [SerializeField] private UnityEvent _died = new();

    public Health Health { get; private set; }

    private void Awake()
    {
        Health = new Health(_maxHealth);
        Health.DiedEvent += OnDied;
    }

    private void OnDestroy()
    {
        if (Health != null)
            Health.DiedEvent -= OnDied;
    }

    public ImpactKind ImpactKind => _impactKind;

    public void ApplyDamage(in DamageInfo info)
    {
        Health.ApplyDamage(info);
    }

    private void OnDied()
    {
        _died.Invoke();
    }
}
}