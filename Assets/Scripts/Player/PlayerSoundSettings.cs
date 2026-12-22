using System;
using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Player
{
    [Serializable]
    public sealed class PlayerSoundSettings
    {
        [SerializeField, Tooltip("Doom: DSOOF on a hard landing.")]
        private SoundDefinition _land;

        [SerializeField, Min(0f), Tooltip("Landing speed (m/s) that triggers the sound. 6.5 = falling about 1.3 m; a jump in place stays silent.")]
        private float _minLandingSpeed = 6.5f;

        [SerializeField, Tooltip("Doom: DSNOWAY when \"use\" hits a plain wall.")]
        private SoundDefinition _useFailed;

        [SerializeField, Tooltip("Doom: DSOOF when \"use\" is refused, e.g. a locked door.")]
        private SoundDefinition _useDenied;

        [SerializeField, Tooltip("Doom: DSPLPAIN when the player takes damage.")]
        private SoundDefinition _pain;

        public SoundDefinition Land => _land;

        public float MinLandingSpeed => _minLandingSpeed;

        public SoundDefinition UseFailed => _useFailed;

        public SoundDefinition UseDenied => _useDenied;

        public SoundDefinition Pain => _pain;
    }
}
