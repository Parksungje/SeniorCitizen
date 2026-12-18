using UnityEngine;

public interface IPlayerInputSource
{
    Vector2 MoveAxis { get; }
    Vector2 PointerWorldPosition { get; }
    bool IsFlashHeld { get; }
    bool IsFlashReleased { get; }
}
