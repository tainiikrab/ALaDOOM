using System;
using UnityEngine;

namespace ALaDoom.Weapons
{
[Serializable]
public sealed class WeaponSwitchSettings
{
    [SerializeField, Min(1)] private int _lowerTics = 16;
    [SerializeField, Min(1)] private int _raiseTics = 16;

    public float LowerSeconds => DoomTics.ToSeconds(_lowerTics);

    public float RaiseSeconds => DoomTics.ToSeconds(_raiseTics);
}
}