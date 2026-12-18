using ALaDoom.Combat;
using TMPro;
using UnityEngine;
using VContainer;

namespace ALaDoom.HUD
{
public sealed class HealthHudUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private Health _health;

    private void Start()
    {
        _health.DamagedEvent += OnDamaged;
        _health.HealedEvent += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.DamagedEvent -= OnDamaged;
            _health.HealedEvent -= Refresh;
        }
    }

    [Inject]
    public void Construct(Player.Player player)
    {
        _health = player.Health;
    }

    private void OnDamaged(DamageInfo _)
    {
        Refresh();
    }

    private void Refresh()
    {
        _text.SetText("{0}", _health.Current);
    }
}
}
