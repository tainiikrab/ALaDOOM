using UnityEngine;
using UnityEngine.Audio;

namespace ALaDoom.Audio
{
[CreateAssetMenu(menuName = "A-La-Doom/Sound Definition", fileName = "Sound")]
public sealed class SoundDefinition : ScriptableObject
{
    [SerializeField] private AudioClip _clip;
    [SerializeField] private AudioMixerGroup _output;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    public AudioClip Clip => _clip;

    public AudioMixerGroup Output => _output;

    public float Volume => _volume;
}
}