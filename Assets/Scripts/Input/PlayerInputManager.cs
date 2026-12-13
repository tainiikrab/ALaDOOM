using System;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace ALaDoom.Input
{
public sealed class PlayerInputManager : IStartable, IDisposable, IInputManager
{
    private readonly InputSystem_Actions _actions = new();
    private readonly InputAction[] _weaponSlots;

    public PlayerInputManager()
    {
        InputSystem_Actions.PlayerActions player = _actions.Player;
        _weaponSlots = new[]
        {
            player.WeaponSlot1,
            player.WeaponSlot2,
            player.WeaponSlot3,
            player.WeaponSlot4,
            player.WeaponSlot5,
            player.WeaponSlot6,
            player.WeaponSlot7
        };
    }

    public void Dispose()
    {
        _actions.Player.ToggleCursor.started -= OnToggleCursorPressed;
        _actions.Player.Disable();
        _actions.Dispose();
    }

    public event Action ToggleCursorPressedEvent;

    public Vector2 Move => _actions.Player.Move.ReadValue<Vector2>();

    public bool IsSprintPressed => _actions.Player.Sprint.IsPressed();

    public bool WasJumpPressedThisFrame => _actions.Player.Jump.WasPressedThisFrame();

    public bool WasInteractPressedThisFrame => _actions.Player.Interact.WasPressedThisFrame();

    public bool IsAttackPressed => _actions.Player.Attack.IsPressed();

    public bool WasNextWeaponPressedThisFrame => _actions.Player.Next.WasPressedThisFrame();

    public bool WasPreviousWeaponPressedThisFrame => _actions.Player.Previous.WasPressedThisFrame();

    public int WeaponSlotPressedThisFrame
    {
        get
        {
            for (int i = 0; i < _weaponSlots.Length; i++)
            {
                if (_weaponSlots[i].WasPressedThisFrame())
                    return i + 1;
            }

            return 0;
        }
    }

    public void Start()
    {
        _actions.Player.Enable();
        _actions.Player.ToggleCursor.started += OnToggleCursorPressed;
    }

    private void OnToggleCursorPressed(InputAction.CallbackContext _)
    {
        ToggleCursorPressedEvent?.Invoke();
    }
}

public interface IInputManager
{
    Vector2 Move { get; }
    bool IsSprintPressed { get; }
    bool WasJumpPressedThisFrame { get; }
    bool WasInteractPressedThisFrame { get; }
    bool IsAttackPressed { get; }
    bool WasNextWeaponPressedThisFrame { get; }
    bool WasPreviousWeaponPressedThisFrame { get; }

    /// <summary>starts from 1, 0 when none.</summary>
    int WeaponSlotPressedThisFrame { get; }

    event Action ToggleCursorPressedEvent;
}
}