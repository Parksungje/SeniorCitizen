using UnityEngine;

public class Movement : MonoBehaviour
{
    private static readonly int MoveHash = Animator.StringToHash("Move");

    [SerializeField] private float speed = 5f;

    private Animator _animator;
    private IPlayerInputSource _input;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _input = new LegacyPlayerInputSource(Camera.main);
    }

    private void Update()
    {
        Vector3 direction = _input.MoveAxis;
        transform.position += direction * (speed * Time.deltaTime);
        _animator.SetBool(MoveHash, direction != Vector3.zero);
    }
}
