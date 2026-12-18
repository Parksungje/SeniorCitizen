using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightActive : MonoBehaviour
{
    private Light2D _light;
    private PolygonCollider2D _polygon;
    private IPlayerInputSource _input;

    private void Awake()
    {
        _polygon = GetComponent<PolygonCollider2D>();
        _light = GetComponent<Light2D>();
        _input = new LegacyPlayerInputSource(Camera.main);
    }

    private void Update()
    {
        if (_input.IsFlashHeld)
            SetLit(true);
        else if (_input.IsFlashReleased)
            SetLit(false);
    }

    private void SetLit(bool value)
    {
        _polygon.enabled = value;
        _light.enabled = value;
    }
}
