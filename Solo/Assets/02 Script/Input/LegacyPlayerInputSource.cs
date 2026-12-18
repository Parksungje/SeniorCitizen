using UnityEngine;

public class LegacyPlayerInputSource : IPlayerInputSource
{
    private readonly Camera _camera;

    public LegacyPlayerInputSource(Camera camera)
    {
        _camera = camera;
    }

    public Vector2 MoveAxis => new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    public Vector2 PointerWorldPosition => _camera.ScreenToWorldPoint(Input.mousePosition);
    public bool IsFlashHeld => Input.GetMouseButton(0);
    public bool IsFlashReleased => Input.GetMouseButtonUp(0);
}
