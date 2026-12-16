using System;
using UnityEngine;

namespace ALaDoom.World
{
public sealed class DoorRaiseAnimator : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _raiseHeight;
    [SerializeField, Min(0.01f)] private float _speed = 8f;
    [SerializeField] private Renderer _renderer;
    private float _doorBottomAtClosed;
    private float _height;

    private LockedDoor _lockedDoor;
    private float _moved;
    private bool _opening;

    private void Awake()
    {
        if (_renderer == null)
            _renderer = GetComponent<Renderer>();

        _lockedDoor = GetComponentInParent<LockedDoor>();

        _height = _raiseHeight;
        if (_height <= 0f)
            _height = _renderer != null ? _renderer.bounds.size.y * 0.8f : 2.75f;

        if (_renderer != null)
            _doorBottomAtClosed = _renderer.bounds.min.y;

        enabled = false;
    }

    private void Update()
    {
        float next = Mathf.MoveTowards(_moved, _opening ? _height : 0f, _speed * Time.deltaTime);

        if (!_opening
            && _lockedDoor != null
            && _lockedDoor.TryGetMinimumDoorBottomWorldY(out float minBottomY))
        {
            float minMoved = Mathf.Max(0f, minBottomY - _doorBottomAtClosed);
            if (next < minMoved)
            {
                next = minMoved;
                _opening = true;
                BlockedEvent?.Invoke();
            }
        }

        transform.position += Vector3.up * (next - _moved);
        _moved = next;

        if (Mathf.Approximately(_moved, _opening ? _height : 0f))
            enabled = false;
    }

    public event Action OpeningStartedEvent;

    public event Action ClosingStartedEvent;

    public event Action BlockedEvent;

    public void Toggle()
    {
        bool wasMoving = enabled;
        _opening = !_opening;
        enabled = true;

        if (wasMoving)
            return;

        if (_opening)
            OpeningStartedEvent?.Invoke();
        else
            ClosingStartedEvent?.Invoke();
    }
}
}