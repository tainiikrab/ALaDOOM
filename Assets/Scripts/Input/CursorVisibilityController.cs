using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALaDoom.Input
{
[RequireComponent(typeof(CinemachineInputAxisController))]
public sealed class CursorVisibilityController : MonoBehaviour
{
    [SerializeField] private bool _hideCursorOnStart = true;
    private bool _cursorVisible;
    private IInputManager _inputManager;

    private CinemachineInputAxisController _lookController;

    private bool CanLook => !_cursorVisible && Cursor.lockState == CursorLockMode.Locked;

    private void Awake()
    {
        _lookController = GetComponent<CinemachineInputAxisController>();
    }

    private void Start()
    {
        _cursorVisible = !_hideCursorOnStart;
        _inputManager.ToggleCursorPressedEvent += OnToggleCursorPressed;
        ApplyCursor();
    }

    private void Update()
    {
        if (_cursorVisible && _inputManager.IsAttackPressed)
            SetCursorVisible(false);
    }

    private void OnEnable()
    {
        _lookController.ReadControlValueOverride = ReadValue;
    }

    private void OnDisable()
    {
        _lookController.ReadControlValueOverride = null;
    }

    private void OnDestroy()
    {
        if (_inputManager != null)
            _inputManager.ToggleCursorPressedEvent -= OnToggleCursorPressed;
    }

    [Inject]
    public void Construct(IInputManager inputManager)
    {
        _inputManager = inputManager;
    }

    private void OnToggleCursorPressed()
    {
        SetCursorVisible(!_cursorVisible);
    }

    public void SetGameplayLocked(bool locked)
    {
        SetCursorVisible(!locked);
    }

    private void SetCursorVisible(bool visible)
    {
        _cursorVisible = visible;
        ApplyCursor();
    }

    private void ApplyCursor()
    {
        Cursor.visible = _cursorVisible;
        Cursor.lockState = _cursorVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private float ReadValue(
        InputAction action,
        IInputAxisOwner.AxisDescriptor.Hints hint,
        Object context,
        CinemachineInputAxisController.Reader.ControlValueReader defaultReader)
    {
        return CanLook ? defaultReader(action, hint, context, defaultReader) : 0f;
    }
}
}