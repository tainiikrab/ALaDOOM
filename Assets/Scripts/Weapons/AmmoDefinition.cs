using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Weapons
{
    [CreateAssetMenu(menuName = "A-La-Doom/Weapons/Ammo Definition", fileName = "Ammo")]
    public sealed class AmmoDefinition : ScriptableObject
    {
        [SerializeField, Min(0)] private int _maxAmount = 200;
        [SerializeField, Tooltip("Doom: DSITEMUP.")]
        private SoundDefinition _pickupSound;

        public int MaxAmount => _maxAmount;

        public SoundDefinition PickupSound => _pickupSound;
    }
}
