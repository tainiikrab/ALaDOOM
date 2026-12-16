using ALaDoom.Weapons;
using TMPro;
using UnityEngine;
using VContainer;

namespace ALaDoom.HUD
{
public sealed class AmmoHudUI : MonoBehaviour
{
    [SerializeField, Tooltip("ammo of the weapon in hands.")]
    private TMP_Text _currentWeaponAmmo;
    [SerializeField, Tooltip("BULL / SHEL / RCKT / CELL table.")]
    private AmmoHudRow[] _rows;

    private IArsenal _arsenal;

    private void Start()
    {
        _arsenal.SelectedChangedEvent += OnSelectedChanged;
        _arsenal.Ammo.ChangedEvent += OnAmmoChanged;

        RefreshCurrentWeapon();
        foreach (AmmoHudRow row in _rows)
            row.Refresh(_arsenal.Ammo);
    }

    private void OnDestroy()
    {
        if (_arsenal == null)
            return;

        _arsenal.SelectedChangedEvent -= OnSelectedChanged;
        _arsenal.Ammo.ChangedEvent -= OnAmmoChanged;
    }

    [Inject]
    public void Construct(IArsenal arsenal)
    {
        _arsenal = arsenal;
    }

    private void OnSelectedChanged(WeaponDefinition _)
    {
        RefreshCurrentWeapon();
    }

    private void OnAmmoChanged(AmmoDefinition ammo)
    {
        WeaponDefinition selected = _arsenal.Selected;
        if (selected != null && selected.Ammo == ammo)
            RefreshCurrentWeapon();

        foreach (AmmoHudRow row in _rows)
        {
            if (row.Ammo == ammo)
                row.Refresh(_arsenal.Ammo);
        }
    }

    private void RefreshCurrentWeapon()
    {
        WeaponDefinition selected = _arsenal.Selected;
        if (selected == null || !selected.UsesAmmo)
            _currentWeaponAmmo.SetText(string.Empty);
        else
            _currentWeaponAmmo.SetText("{0}", _arsenal.Ammo.Get(selected.Ammo));
    }
}
}