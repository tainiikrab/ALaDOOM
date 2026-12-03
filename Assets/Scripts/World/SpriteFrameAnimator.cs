using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(SpriteRenderer))]
public sealed class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] _frames;
    [SerializeField, Min(0.01f)] private float _secondsPerFrame = 0.2f;

    private SpriteRenderer _renderer;
    private int _index;
    private float _timer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _renderer.sprite = _frames[0];

        if (_frames.Length == 1)
            enabled = false;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _secondsPerFrame)
            return;

        _timer -= _secondsPerFrame;
        _index = (_index + 1) % _frames.Length;
        _renderer.sprite = _frames[_index];
    }
}
}
