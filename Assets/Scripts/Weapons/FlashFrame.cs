using System;
using UnityEngine;

namespace ALaDoom.Weapons
{
    [Serializable]
    public sealed class FlashFrame
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField, Min(1)] private int _tics = 4;

        public Sprite Sprite => _sprite;

        public int Tics => _tics;
    }
}
