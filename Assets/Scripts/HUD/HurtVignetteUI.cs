using ALaDoom.Combat;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace ALaDoom.HUD
{
[RequireComponent(typeof(Image))]
public sealed class HurtVignetteUI : MonoBehaviour
{
    [SerializeField]
    private float _flashAlpha = 0.6f;
    [SerializeField]
    private float _fadeSeconds = 0.5f;

    private float _alpha;
    private Health _health;
    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        _health.DamagedEvent += OnDamaged;
        SetAlpha(0f);
    }

    private void Update()
    {
        if (_alpha <= 0f)
            return;

        float fadeStep = _fadeSeconds > 0f ? Time.deltaTime / _fadeSeconds : _alpha;
        SetAlpha(_alpha - fadeStep);
    }

    private void OnDestroy()
    {
        if (_health != null)
            _health.DamagedEvent -= OnDamaged;
    }

    [Inject]
    public void Construct(Player.Player player)
    {
        _health = player.Health;
    }

    private void OnDamaged(DamageInfo _)
    {
        SetAlpha(_flashAlpha);
    }

    private void SetAlpha(float alpha)
    {
        _alpha = Mathf.Clamp01(alpha);
        Color color = _image.color;
        color.a = _alpha;
        _image.color = color;
    }
}
}