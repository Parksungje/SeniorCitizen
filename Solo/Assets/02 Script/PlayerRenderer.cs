using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
    private SpriteRenderer _renderer;
    private IPlayerInputSource _input;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _input = new LegacyPlayerInputSource(Camera.main);
    }

    private void Update()
    {
        _renderer.flipX = _input.PointerWorldPosition.x < transform.position.x;
    }
}
