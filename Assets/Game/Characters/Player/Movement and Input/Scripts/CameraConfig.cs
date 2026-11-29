using UnityEngine;

[CreateAssetMenu(fileName = "CameraConfig", menuName = "Local/Camera Config Object")]
public class CameraConfig : ScriptableObject
{
    [Header("Orbit & Distance")]
    public float distance = 5.5f;
    public float minDistance = 1.0f;
    public Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    public float minPitch = -35f;
    public float maxPitch = 70f;

    [Header("Sensitivity & Smoothing")]
    public float mouseSensitivity = 0.15f;
    public float stickSensitivity = 180f;
    public float rotationSmoothTime = 0.04f;
    public float positionSmoothTime = 0.03f;
    public bool invertY = false;

    [Header("Collision")]
    public float collisionRadius = 0.25f;
    public LayerMask collisionMask = ~0;
}