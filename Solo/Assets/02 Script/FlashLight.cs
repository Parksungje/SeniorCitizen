using UnityEngine;

public class FlashLight : MonoBehaviour
{
    private IPlayerInputSource _input;

    private void Awake()
    {
        _input = new LegacyPlayerInputSource(Camera.main);
    }

    private void Update()
    {
        Vector2 direction = _input.PointerWorldPosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
