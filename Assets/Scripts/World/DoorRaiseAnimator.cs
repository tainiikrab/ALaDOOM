using UnityEngine;

namespace ALaDoom.World
{
public sealed class DoorRaiseAnimator : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _raiseHeight;
    [SerializeField, Min(0.01f)] private float _speed = 8f;
    [SerializeField] private Renderer _renderer;

    private LockedDoor _lockedDoor;
    private bool _opening;
    private float _moved;
    private float _height;
    private float _doorBottomAtClosed;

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

    public void Toggle()
    {
        _opening = !_opening;
        enabled = true;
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
            }
        }

        transform.position += Vector3.up * (next - _moved);
        _moved = next;

        if (Mathf.Approximately(_moved, _opening ? _height : 0f))
            enabled = false;
    }
}
}