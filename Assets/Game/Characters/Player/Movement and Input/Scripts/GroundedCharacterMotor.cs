using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class GroundedCharacterMotor : MonoBehaviour
{
    public event Action OnJumped;
    public event Action OnLanded;

    [Header("Dependencies")]
    [SerializeField] private MovementConfig config;
    [SerializeField] private MonoBehaviour inputSourceComponent;
    [SerializeField] private Transform cameraTransform;

    public bool IsGrounded { get; private set; }
    public Vector3 Velocity => _controller.velocity;
    public float PlanarSpeed => _planarVelocity.magnitude;

    private CharacterController _controller;
    private IInputSource _input;

    private Vector3 _planarVelocity;
    private float _verticalVelocity;
    private float _turnSmoothVelocity;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private Vector3 _groundNormal = Vector3.up;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = inputSourceComponent as IInputSource ?? GetComponent<IInputSource>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (_input == null)
        {
            Debug.LogError($"{nameof(GroundedCharacterMotor)} on {name} requires an {nameof(IInputSource)} component.", this);
            enabled = false;
        }

        if (config == null)
        {
            Debug.LogError($"{nameof(GroundedCharacterMotor)} on {name} is missing a {nameof(MovementConfig)} asset.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        UpdateGrounding(dt);
        UpdateJumpBuffer(dt);
        UpdatePlanarMovement(dt);
        UpdateVerticalMovement(dt);

        Vector3 displacement = (_planarVelocity + Vector3.up * _verticalVelocity) * dt;
        _controller.Move(displacement);
    }

    private void UpdateGrounding(float dt)
    {
        bool wasGrounded = IsGrounded;
        IsGrounded = _controller.isGrounded;

        if (IsGrounded)
        {
            _coyoteTimer = config.coyoteTime;

            if (!wasGrounded && _verticalVelocity <= 0f)
            {
                OnLanded?.Invoke();
            }

            if (_verticalVelocity < 0f)
            {
                _verticalVelocity = config.groundedStickForce;
            }

            SampleGroundNormal();
        }
        else
        {
            _coyoteTimer -= dt;
            _groundNormal = Vector3.up;
        }
    }

    private void SampleGroundNormal()
    {
        Vector3 origin = transform.position + _controller.center;
        float castDistance = (_controller.height * 0.5f) + config.slopeRayLength;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, castDistance, config.groundMask, QueryTriggerInteraction.Ignore))
        {
            _groundNormal = hit.normal;
        }
        else
        {
            _groundNormal = Vector3.up;
        }
    }

    private void UpdateJumpBuffer(float dt)
    {
        if (_input.ConsumeJumpPressed())
        {
            _jumpBufferTimer = config.jumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= dt;
        }
    }

    private void UpdatePlanarMovement(float dt)
    {
        Vector2 rawInput = _input.MoveInput;
        Vector3 desiredDirection = GetCameraRelativeDirection(rawInput);

        float targetSpeed = _input.IsSprinting ? config.sprintSpeed : config.walkSpeed;
        Vector3 targetVelocity = desiredDirection * targetSpeed;

        if (IsGrounded)
        {
            targetVelocity = Vector3.ProjectOnPlane(targetVelocity, _groundNormal).normalized * targetVelocity.magnitude;
        }

        float accelRate = desiredDirection.sqrMagnitude > 0.001f ? config.acceleration : config.deceleration;
        if (!IsGrounded)
        {
            accelRate *= config.airControl;
        }

        _planarVelocity = Vector3.MoveTowards(_planarVelocity, targetVelocity, accelRate * dt);

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            float targetYaw = Mathf.Atan2(desiredDirection.x, desiredDirection.z) * Mathf.Rad2Deg;
            float smoothedYaw = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetYaw,
                ref _turnSmoothVelocity,
                config.rotationSmoothTime
            );
            transform.rotation = Quaternion.Euler(0f, smoothedYaw, 0f);
        }
    }

    private void UpdateVerticalMovement(float dt)
    {
        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
        {
            _verticalVelocity = Mathf.Sqrt(config.jumpHeight * -2f * config.gravity);
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            IsGrounded = false;
            OnJumped?.Invoke();
        }

        _verticalVelocity += config.gravity * dt;
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.001f)
        {
            return Vector3.zero;
        }

        if (cameraTransform == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        return (forward * input.y + right * input.x).normalized;
    }
}