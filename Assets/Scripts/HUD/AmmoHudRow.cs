using System;
using ALaDoom.Weapons;
using TMPro;
using UnityEngine;

namespace ALaDoom.HUD
{
[Serializable]
public sealed class AmmoHudRow
{
    [SerializeField] private AmmoDefinition _ammo;
    [SerializeField] private TMP_Text _current;
    [SerializeField] private TMP_Text _max;

    public AmmoDefinition Ammo => _ammo;

    public void Refresh(IAmmoStorage storage)
    {
        _current.SetText("{0}", storage.Get(_ammo));
        _max.SetText("{0}", _ammo.MaxAmount);
    }
}
}