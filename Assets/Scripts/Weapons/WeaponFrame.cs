using System;
using UnityEngine;

namespace ALaDoom.Weapons
{
[Serializable]
public sealed class WeaponFrame
{
    [SerializeField] private Sprite _sprite;
    [SerializeField, Min(1)] private int _tics = 4;
    [SerializeField, Tooltip("The shot happens when this frame starts.")] private bool _fires;
    [SerializeField, Tooltip("If the trigger is still held, restart the attack instead of playing this frame.")]
    private bool _checksRefire;

    public Sprite Sprite => _sprite;

    public int Tics => _tics;

    public bool Fires => _fires;

    public bool ChecksRefire => _checksRefire;
}
}