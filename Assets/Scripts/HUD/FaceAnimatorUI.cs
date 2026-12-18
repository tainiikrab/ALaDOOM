using System;
using ALaDoom.Combat;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Random = UnityEngine.Random;

namespace ALaDoom.HUD
{
[RequireComponent(typeof(Image))]
public sealed class FaceAnimatorUI : MonoBehaviour
{
    private const int Tiers = 5;

    [SerializeField, Tooltip("5 levels, 0 = healthiest")]
    private FaceTier[] _stareTiers = new FaceTier[Tiers];
    [SerializeField, Tooltip("5 levels, 0 = healthiest")]
    private Sprite[] _ouchFaces = new Sprite[Tiers];
    [SerializeField] private Sprite _deadFace;
    [SerializeField] private float _lookHoldSeconds = 2f;
    [SerializeField] private float _ouchHoldSeconds = 0.5f;
    private bool _dead;
    private Health _health;

    private Image _image;
    private bool _showingOuch;
    private float _timer;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        _health.DamagedEvent += OnDamaged;
        _health.HealedEvent += OnHealed;
        _health.DiedEvent += OnDied;
        ShowRandomLook();
    }

    private void Update()
    {
        if (_dead)
            return;

        _timer += Time.deltaTime;
        float hold = _showingOuch ? _ouchHoldSeconds : _lookHoldSeconds;
        if (_timer < hold)
            return;

        _timer -= hold;
        _showingOuch = false;
        ShowRandomLook();
    }

    private void OnDestroy()
    {
        if (_health == null)
            return;

        _health.DamagedEvent -= OnDamaged;
        _health.HealedEvent -= OnHealed;
        _health.DiedEvent -= OnDied;
    }

    [Inject]
    public void Construct(Player.Player player)
    {
        _health = player.Health;
    }

    private void OnDamaged(DamageInfo _)
    {
        if (_dead)
            return;

        _showingOuch = true;
        _timer = 0f;
        _image.sprite = _ouchFaces[CurrentTier()];
    }

    private void OnHealed()
    {
        if (_dead)
            return;

        _showingOuch = false;
        _timer = 0f;
        ShowRandomLook();
    }

    private void OnDied()
    {
        _dead = true;
        _image.sprite = _deadFace;
    }

    private void ShowRandomLook()
    {
        Sprite[] variants = _stareTiers[CurrentTier()].Variants;
        _image.sprite = variants[Random.Range(0, variants.Length)];
    }

    private int CurrentTier()
    {
        int tier = (_health.Max - _health.Current) * Tiers / _health.Max;
        return Mathf.Clamp(tier, 0, Tiers - 1);
    }
}

[Serializable]
public struct FaceTier
{
    [SerializeField] private Sprite[] _variants;

    public Sprite[] Variants => _variants;
}
}