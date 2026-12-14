using System;
using UnityEngine;

namespace ALaDoom.Effects
{
[RequireComponent(typeof(SpriteRenderer))]
public sealed class ImpactEffect : MonoBehaviour
{
    [SerializeField] private Sprite[] _frames;
    [SerializeField, Min(0.01f)] private float _secondsPerFrame = 4f / 35f;
    private Action<ImpactEffect> _finished;
    private int _index;

    private SpriteRenderer _renderer;
    private float _timer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        while (_timer >= _secondsPerFrame)
        {
            _timer -= _secondsPerFrame;
            _index++;
            if (_index >= _frames.Length)
            {
                _finished(this);
                return;
            }

            _renderer.sprite = _frames[_index];
        }
    }

    public void Play(Vector3 position, Action<ImpactEffect> finished)
    {
        transform.position = position;
        _finished = finished;
        _index = 0;
        _timer = 0f;
        _renderer.sprite = _frames[0];
    }
}
}