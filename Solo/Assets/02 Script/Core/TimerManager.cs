using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private GameObject failUI;
    [SerializeField] private Timer timer;

    private GameOverFlow _gameOver;

    private void Awake()
    {
        _gameOver = new GameOverFlow(new SceneNavigator(), failUI);

        if (timer == null)
            timer = FindFirstObjectByType<Timer>();
    }

    private void OnEnable()
    {
        if (timer != null)
            timer.Expired += _gameOver.Trigger;
    }

    private void OnDisable()
    {
        if (timer != null)
            timer.Expired -= _gameOver.Trigger;
    }
}
