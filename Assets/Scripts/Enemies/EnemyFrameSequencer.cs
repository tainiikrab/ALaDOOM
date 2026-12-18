using System;
using ALaDoom.Weapons;
using UnityEngine;

namespace ALaDoom.Enemies
{
/// <summary>Plays a Doom-tics frame sequence on a SpriteRenderer. Idle/Chase loop; the rest hold their last frame.</summary>
public sealed class EnemyFrameSequencer
{
    private readonly SpriteRenderer _renderer;
    private int _frameIndex;

    private EnemyFrame[] _frames;
    private float _frameTimer;
    private bool _looping;

    public EnemyFrameSequencer(SpriteRenderer renderer)
    {
        _renderer = renderer;
    }

    /// <summary>action raised if the shot should happen now</summary>
    public event Action AttackFrameReached;

    public void Play(EnemyFrame[] frames, bool loop)
    {
        _frames = frames;
        _looping = loop;
        _frameIndex = 0;
        _frameTimer = 0f;
        ShowFrame();
    }

    /// <returns>returns true if a non-looping sequence just finished</returns>
    public bool Tick()
    {
        _frameTimer -= Time.deltaTime;
        if (_frameTimer > 0f)
            return false;

        if (_frameIndex + 1 < _frames.Length)
        {
            _frameIndex++;
            ShowFrame();
            return false;
        }

        if (_looping)
        {
            _frameIndex = 0;
            ShowFrame();
            return false;
        }

        // holds the last corpse frame
        _frameTimer = float.PositiveInfinity;
        return true;
    }

    private void ShowFrame()
    {
        EnemyFrame frame = _frames[_frameIndex];
        _renderer.sprite = frame.Sprite;
        _frameTimer = DoomTics.ToSeconds(frame.Tics);
        if (frame.Attacks)
            AttackFrameReached?.Invoke();
    }
}
}