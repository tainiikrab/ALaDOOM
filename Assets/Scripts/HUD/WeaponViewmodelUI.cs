using System.Collections.Generic;
using ALaDoom.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace ALaDoom.HUD
{
public sealed class WeaponViewmodelUI : MonoBehaviour, IWeaponViewmodel
{
    private static readonly Vector2 TopLeft = new(0f, 1f);

    [SerializeField] private Image _frame;
    [SerializeField] private Image _flash;
    [SerializeField, Tooltip("Where every patch pivot lands, from the view's top-left, in Doom pixels.")]
    private Vector2 _pivotPosition = new(1f, -16f);
    [SerializeField, Min(0f), Tooltip("Drop of a fully lowered weapon")]
    private float _loweredOffset = 96f;

    private IReadOnlyList<FlashFrame> _flashFrames;
    private int _flashIndex;
    private float _flashTimer;
    private float _lowered;

    private Vector2 CurrentPosition => _pivotPosition + new Vector2(0f, -_loweredOffset * _lowered);

    private void Awake()
    {
        Hide();
    }

    private void Update()
    {
        _flashTimer -= Time.deltaTime;
        while (_flashTimer <= 0f)
        {
            _flashIndex++;
            if (_flashIndex >= _flashFrames.Count)
            {
                StopFlash();
                return;
            }

            FlashFrame frame = _flashFrames[_flashIndex];
            _flashTimer += DoomTics.ToSeconds(frame.Tics);
            Place(_flash, frame.Sprite);
        }
    }

    public void ShowFrame(Sprite sprite)
    {
        _frame.enabled = true;
        Place(_frame, sprite);
    }

    public void SetLowered(float lowered01)
    {
        _lowered = lowered01;
        Vector2 position = CurrentPosition;
        _frame.rectTransform.anchoredPosition = position;
        _flash.rectTransform.anchoredPosition = position;
    }

    public void PlayFlash(IReadOnlyList<FlashFrame> frames)
    {
        if (frames.Count == 0)
            return;

        _flashFrames = frames;
        _flashIndex = 0;
        _flashTimer = DoomTics.ToSeconds(frames[0].Tics);
        _flash.enabled = true;
        Place(_flash, frames[0].Sprite);
        enabled = true;
    }

    public void Hide()
    {
        _frame.enabled = false;
        StopFlash();
    }

    private void StopFlash()
    {
        _flashFrames = null;
        _flash.enabled = false;
        enabled = false;
    }

    private void Place(Image image, Sprite sprite)
    {
        image.sprite = sprite;
        RectTransform rect = image.rectTransform;
        Vector2 size = sprite.rect.size;
        rect.anchorMin = TopLeft;
        rect.anchorMax = TopLeft;
        rect.pivot = sprite.pivot / size;
        rect.sizeDelta = size;
        rect.anchoredPosition = CurrentPosition;
    }
}
}