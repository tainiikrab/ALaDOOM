using UnityEngine;

namespace ALaDoom.Audio
{
[RequireComponent(typeof(AudioSource))]
public sealed class SoundSource : MonoBehaviour
{
    private const float CloseDistance = 5f;
    private const float ClipDistance = 37.5f;

    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.spatialBlend = 1f;
        _source.rolloffMode = AudioRolloffMode.Linear;
        _source.minDistance = CloseDistance;
        _source.maxDistance = ClipDistance;
        _source.dopplerLevel = 0f;
    }

    public void Play(SoundDefinition sound)
    {
        _source.clip = sound.Clip;
        _source.outputAudioMixerGroup = sound.Output;
        _source.volume = sound.Volume;
        _source.Play();
    }

    public void Stop()
    {
        _source.Stop();
    }
}
}