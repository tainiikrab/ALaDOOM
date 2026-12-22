using UnityEngine;

namespace ALaDoom.World
{
[RequireComponent(typeof(Renderer))]
public sealed class AnimatedFlat : MonoBehaviour
{
    [SerializeField] private Texture[] _frames;
    [SerializeField] private float _secondsPerFrame = 0.25f;
    private int _index;

    private Material _material;
    private float _timer;

    private void Awake()
    {
        _material = GetComponent<Renderer>().sharedMaterial;
        _material.mainTexture = _frames[0];
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _secondsPerFrame)
            return;

        _timer -= _secondsPerFrame;
        _index = (_index + 1) % _frames.Length;
        _material.mainTexture = _frames[_index];
    }
}
}