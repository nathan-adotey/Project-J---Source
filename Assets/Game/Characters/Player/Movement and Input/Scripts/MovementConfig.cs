using UnityEngine;

[CreateAssetMenu(fileName = "MovementConfig", menuName = "Local/Movement Config Object")]
public class MovementConfig : ScriptableObject
{
    [Header("Planar Movement")]
    public float walkSpeed = 5.5f;
    public float sprintSpeed = 9.0f;
    public float acceleration = 28f;
    public float deceleration = 32f;
    [Range(0f, 1f)] public float airControl = 0.45f;
    public float rotationSmoothTime = 0.08f;

    [Header("Grounding & Slopes")]
    public float groundedStickForce = -4f;
    public float slopeRayLength = 1.4f;
    public LayerMask groundMask = ~0;

    [Header("Jumping & Gravity")]
    public float jumpHeight = 1.8f;
    public float gravity = -24f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;
}