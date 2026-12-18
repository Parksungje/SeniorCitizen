using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightActive : MonoBehaviour
{
    private Light2D _light;
    private PolygonCollider2D _polygon;

    private void Awake()
    {
        _polygon = GetComponent<PolygonCollider2D>();
        _light = GetComponent<Light2D>();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
            Flash(true);
        else if (Input.GetMouseButtonUp(0))
            Flash(false);
    }

    private void Flash(bool value)
    {
        _polygon.enabled = value;
        _light.enabled = value;
    }
}
