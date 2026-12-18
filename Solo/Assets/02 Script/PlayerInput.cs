using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private GameObject failUI;

    private GameOverFlow _gameOver;

    private void Awake()
    {
        _gameOver = new GameOverFlow(new SceneNavigator(), failUI);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Prisoner"))
            return;

        Destroy(gameObject);
        _gameOver.Trigger();
    }
}
