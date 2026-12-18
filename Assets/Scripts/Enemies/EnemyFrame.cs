using System;
using UnityEngine;

namespace ALaDoom.Enemies
{
[Serializable]
public sealed class EnemyFrame
{
    [SerializeField] private Sprite _sprite;
    [SerializeField, Min(1)] private int _tics = 4;
    [SerializeField, Tooltip("attacks at this frame")] private bool _attacks;

    public Sprite Sprite => _sprite;

    public int Tics => _tics;

    public bool Attacks => _attacks;
}
}