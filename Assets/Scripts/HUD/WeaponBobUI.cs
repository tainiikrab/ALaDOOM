using ALaDoom.Input;
using ALaDoom.Locomotion;
using UnityEngine;
using VContainer;

namespace ALaDoom.HUD
{
public sealed class WeaponBobUI : MonoBehaviour
{
    private const float MoveDeadZoneSqr = 0.01f;
    private const float AirGrace = 0.25f;

    [SerializeField] private CharacterController _controller;
    [SerializeField] private RectTransform _sprite;
    [SerializeField] private float _maxBobPixels = 16f * (1080f / 200f);
    [SerializeField] private float _bobCycleDuration = 2.13f;

    private readonly BobEnvelope _envelope = new();

    private IInputManager _input;
    private Vector2 _restPosition;
    private float _phaseRadians;
    private float _airTime;

    private float AngularSpeed => Mathf.PI * 2f / _bobCycleDuration;

    [Inject]
    public void Construct(IInputManager input)
    {
        _input = input;
    }

    private void Awake()
    {
        _restPosition = _sprite.anchoredPosition;
    }

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;
        Vector3 velocity = _controller.velocity;
        bool grounded = _controller.isGrounded;
        _airTime = grounded ? 0f : _airTime + deltaTime;

        bool walking = _input.Move.sqrMagnitude > MoveDeadZoneSqr;
        bool canBob = walking && (grounded || (_airTime < AirGrace && velocity.y <= 0f));
        velocity.y = 0f;
        _envelope.Update(velocity.magnitude, canBob, deltaTime);

        _phaseRadians = Mathf.Repeat(_phaseRadians + AngularSpeed * deltaTime, Mathf.PI * 2f);

        float amplitude = _envelope.Weight * _maxBobPixels;
        float x = amplitude * Mathf.Cos(_phaseRadians);
        float y = amplitude * Mathf.Sin(_phaseRadians % Mathf.PI);

        _sprite.anchoredPosition = new Vector2(_restPosition.x + x, _restPosition.y - y);
    }
}
}