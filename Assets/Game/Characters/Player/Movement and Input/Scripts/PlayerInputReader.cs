using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, IInputSource
{
    [Header("Input Action References")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Inline Fallback Actions (Used if References Are Empty)")]
    [SerializeField] private InputAction fallbackMoveAction = new InputAction("Move", InputActionType.Value);
    [SerializeField] private InputAction fallbackJumpAction = new InputAction("Jump", InputActionType.Button);
    [SerializeField] private InputAction fallbackSprintAction = new InputAction("Sprint", InputActionType.Button);

    public Vector2 MoveInput { get; private set; }
    public bool IsSprinting { get; private set; }

    private bool _jumpPressedThisFrame;
    private bool _usingReferences;

    private void Awake()
    {
        _usingReferences = moveAction != null && jumpAction != null && sprintAction != null;

        if (!_usingReferences)
        {
            ConfigureFallbackBindings();
        }
    }

    private void ConfigureFallbackBindings()
    {
        if (fallbackMoveAction.bindings.Count == 0)
        {
            fallbackMoveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            fallbackMoveAction.AddBinding("<Gamepad>/leftStick");
        }

        if (fallbackJumpAction.bindings.Count == 0)
        {
            fallbackJumpAction.AddBinding("<Keyboard>/space");
            fallbackJumpAction.AddBinding("<Gamepad>/buttonSouth");
        }

        if (fallbackSprintAction.bindings.Count == 0)
        {
            fallbackSprintAction.AddBinding("<Keyboard>/leftShift");
            fallbackSprintAction.AddBinding("<Gamepad>/leftStickPress");
        }
    }

    private void OnEnable()
    {
        InputAction jump = GetJumpAction();
        GetMoveAction().Enable();
        jump.Enable();
        GetSprintAction().Enable();

        jump.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        InputAction jump = GetJumpAction();
        jump.performed -= OnJumpPerformed;

        GetMoveAction().Disable();
        jump.Disable();
        GetSprintAction().Disable();
    }

    private void Update()
    {
        MoveInput = Vector2.ClampMagnitude(GetMoveAction().ReadValue<Vector2>(), 1f);
        IsSprinting = GetSprintAction().IsPressed();
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        _jumpPressedThisFrame = true;
    }

    public bool ConsumeJumpPressed()
    {
        if (!_jumpPressedThisFrame) return false;
        _jumpPressedThisFrame = false;
        return true;
    }

    private InputAction GetMoveAction() => _usingReferences ? moveAction.action : fallbackMoveAction;
    private InputAction GetJumpAction() => _usingReferences ? jumpAction.action : fallbackJumpAction;
    private InputAction GetSprintAction() => _usingReferences ? sprintAction.action : fallbackSprintAction;
}