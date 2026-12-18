using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
    private SpriteRenderer _renderer;
    private Camera _camera;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _camera = Camera.main;
    }

    private void Update()
    {
        Vector2 mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);
        _renderer.flipX = mousePosition.x < transform.position.x;
    }
}
