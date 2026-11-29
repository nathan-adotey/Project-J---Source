using UnityEngine;

public interface IInputSource
{
    Vector2 MoveInput { get; }
    bool IsSprinting { get; }
    bool ConsumeJumpPressed();
}