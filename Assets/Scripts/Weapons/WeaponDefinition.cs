using System.Collections.Generic;
using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Weapons
{
    [CreateAssetMenu(menuName = "A-La-Doom/Weapons/Weapon Definition", fileName = "Weapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [Header("Selection")]
        [SerializeField, Range(1, 7)] private int _slot = 2;
        [SerializeField, Tooltip("Order among weapons sharing the same slot.")]
        private int _slotOrder;
        [SerializeField, Tooltip("Higher is picked first when the current weapon runs out of ammo.")]
        private int _autoSelectPriority;

        [Header("Ammo")]
        [SerializeField, Tooltip("Leave empty for weapons that need no ammo (fist, chainsaw).")]
        private AmmoDefinition _ammo;
        [SerializeField, Min(0)] private int _ammoPerShot = 1;

        [Header("Attack")]
        [SerializeField] private ShotPattern _shot;
        [SerializeField, Tooltip("Doom: DSPUNCH, DSPISTOL, DSSHOTGN, …")]
        private SoundDefinition _fireSound;
        [SerializeField, Tooltip("Doom A_Punch: play fire sound only when the shot hits a damageable.")]
        private bool _fireSoundOnlyOnHit;

        [Header("Pickup")]
        [SerializeField, Tooltip("Doom: DSWPNUP.")]
        private SoundDefinition _pickupSound;

        [Header("Viewmodel")]
        [SerializeField] private Sprite _readySprite;
        [SerializeField] private WeaponFrame[] _fireFrames = new WeaponFrame[0];
        [SerializeField] private FlashFrame[] _flashFrames = new FlashFrame[0];

        public int Slot => _slot;

        public int SlotOrder => _slotOrder;

        public int AutoSelectPriority => _autoSelectPriority;

        public bool UsesAmmo => _ammo != null;

        public AmmoDefinition Ammo => _ammo;

        public int AmmoPerShot => _ammoPerShot;

        public ShotPattern Shot => _shot;

        public SoundDefinition FireSound => _fireSound;

        public bool FireSoundOnlyOnHit => _fireSoundOnlyOnHit;

        public SoundDefinition PickupSound => _pickupSound;

        public Sprite ReadySprite => _readySprite;

        public IReadOnlyList<WeaponFrame> FireFrames => _fireFrames;

        public IReadOnlyList<FlashFrame> FlashFrames => _flashFrames;
    }
}
