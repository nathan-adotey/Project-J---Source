using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitFollowCamera : MonoBehaviour
{
    [Header("Targets & Config")]
    [SerializeField] private Transform target;
    [SerializeField] private CameraConfig config;
    [SerializeField] private bool lockCursorInPlayMode = true;

    [Header("Input Action Reference (Optional)")]
    [SerializeField] private InputActionReference lookAction;

    [Header("Inline Fallback Look Action")]
    [SerializeField] private InputAction fallbackLookAction = new InputAction("Look", InputActionType.Value);

    private float _yaw;
    private float _pitch = 15f;
    private float _smoothYaw;
    private float _smoothPitch;
    private float _yawVel;
    private float _pitchVel;
    private Vector3 _currentPos;
    private Vector3 _posVel;
    private bool _usingReference;

    private void Awake()
    {
        _usingReference = lookAction != null && lookAction.action != null;

        if (!_usingReference && fallbackLookAction.bindings.Count == 0)
        {
            fallbackLookAction.AddBinding("<Mouse>/delta");
            fallbackLookAction.AddBinding("<Gamepad>/rightStick");
        }

        Vector3 angles = transform.eulerAngles;
        _yaw = _smoothYaw = angles.y;
        _pitch = _smoothPitch = NormalizePitch(angles.x);

        if (target != null)
        {
            _currentPos = target.position + config.pivotOffset;
        }
    }

    private void OnEnable()
    {
        GetLookAction().Enable();

        if (lockCursorInPlayMode && Application.isPlaying)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        GetLookAction().Disable();

        if (lockCursorInPlayMode)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void LateUpdate()
    {
        if (target == null || config == null) return;

        float dt = Time.deltaTime;
        ReadLookDelta(dt, out float deltaYaw, out float deltaPitch);

        _yaw += deltaYaw;
        _pitch = Mathf.Clamp(_pitch + deltaPitch, config.minPitch, config.maxPitch);

        _smoothYaw = Mathf.SmoothDampAngle(_smoothYaw, _yaw, ref _yawVel, config.rotationSmoothTime);
        _smoothPitch = Mathf.SmoothDamp(_smoothPitch, _pitch, ref _pitchVel, config.rotationSmoothTime);

        Quaternion orbitRotation = Quaternion.Euler(_smoothPitch, _smoothYaw, 0f);
        Vector3 pivot = target.position + config.pivotOffset;
        Vector3 desiredDir = orbitRotation * Vector3.back;

        float targetDist = ResolveCameraDistance(pivot, desiredDir);
        Vector3 desiredPos = pivot + desiredDir * targetDist;

        _currentPos = Vector3.SmoothDamp(_currentPos, desiredPos, ref _posVel, config.positionSmoothTime);
        transform.SetPositionAndRotation(_currentPos, orbitRotation);
    }

    private void ReadLookDelta(float dt, out float deltaYaw, out float deltaPitch)
    {
        InputAction action = GetLookAction();
        Vector2 raw = action.ReadValue<Vector2>();

        float x = 0f;
        float y = 0f;

        if (action.activeControl != null && action.activeControl.device is Gamepad)
        {
            x = raw.x * config.stickSensitivity * dt;
            y = raw.y * config.stickSensitivity * dt;
        }
        else
        {
            x = raw.x * config.mouseSensitivity;
            y = raw.y * config.mouseSensitivity;
        }

        float ySign = config.invertY ? 1f : -1f;
        deltaYaw = x;
        deltaPitch = y * ySign;
    }

    private float ResolveCameraDistance(Vector3 pivot, Vector3 dirFromPivot)
    {
        float maxDist = Mathf.Max(config.distance, config.minDistance);

        if (Physics.SphereCast(
            pivot,
            config.collisionRadius,
            dirFromPivot,
            out RaycastHit hit,
            maxDist,
            config.collisionMask,
            QueryTriggerInteraction.Ignore))
        {
            return Mathf.Clamp(hit.distance - config.collisionRadius * 0.5f, config.minDistance, maxDist);
        }

        return maxDist;
    }

    private static float NormalizePitch(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    private InputAction GetLookAction() => _usingReference ? lookAction.action : fallbackLookAction;
}