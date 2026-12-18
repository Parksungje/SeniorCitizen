using UnityEngine;

public class Movement : MonoBehaviour
{
    private static readonly int MoveHash = Animator.StringToHash("Move");

    [SerializeField] private float speed = 5f;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Vector3 direction = new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), 0);
        transform.position += direction * (speed * Time.deltaTime);
        _animator.SetBool(MoveHash, direction != Vector3.zero);
    }
}
