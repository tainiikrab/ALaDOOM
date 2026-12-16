using TMPro;
using UnityEngine;

namespace ALaDoom.HUD
{
[RequireComponent(typeof(TextMeshProUGUI))]
public sealed class FpsCounterUI : MonoBehaviour
{
    [SerializeField] private float _sampleSeconds = 0.25f;
    [SerializeField] private float _sizeScale = 4f;
    private float _elapsed;
    private int _frames;

    private TextMeshProUGUI _label;

    private void Awake()
    {
        _label = GetComponent<TextMeshProUGUI>();
        _label.fontSize = _label.font.faceInfo.pointSize * _sizeScale;
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.overflowMode = TextOverflowModes.Overflow;
        _label.alignment = TextAlignmentOptions.TopLeft;
        _label.raycastTarget = false;
        _label.text = "FPS 0";
    }

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;
        _frames++;
        if (_elapsed < _sampleSeconds)
            return;

        int fps = Mathf.RoundToInt(_frames / _elapsed);
        _label.text = $"FPS {fps}";
        _elapsed = 0f;
        _frames = 0;
    }
}
}