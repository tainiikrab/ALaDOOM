using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace ALaDoom.HUD
{
[RequireComponent(typeof(Image))]
public sealed class FaceAnimatorUI : MonoBehaviour
{
    [SerializeField] private Sprite[] _looks;
    [SerializeField] private float _holdSeconds = 2f;

    private Image _image;
    private float _timer;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer < _holdSeconds)
            return;

        _timer -= _holdSeconds;
        _image.sprite = _looks[Random.Range(0, _looks.Length)];
    }
}
}
