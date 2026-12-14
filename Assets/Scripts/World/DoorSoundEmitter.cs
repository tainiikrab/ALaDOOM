using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(DoorRaiseAnimator))]
public sealed class DoorSoundEmitter : MonoBehaviour
{
    [SerializeField] private SoundDefinition _open;
    [SerializeField] private SoundDefinition _close;
    [SerializeField]
    private SoundSource _source;

    private DoorRaiseAnimator _door;

    private void Awake()
    {
        _door = GetComponent<DoorRaiseAnimator>();
    }

    private void OnEnable()
    {
        _door.OpeningStartedEvent += PlayOpen;
        _door.BlockedEvent += PlayOpen;
        _door.ClosingStartedEvent += PlayClose;
    }

    private void OnDisable()
    {
        _door.OpeningStartedEvent -= PlayOpen;
        _door.BlockedEvent -= PlayOpen;
        _door.ClosingStartedEvent -= PlayClose;
    }

    private void PlayOpen()
    {
        _source.Play(_open);
    }

    private void PlayClose()
    {
        _source.Play(_close);
    }
}
}