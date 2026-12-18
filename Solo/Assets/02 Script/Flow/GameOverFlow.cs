using UnityEngine;

public class GameOverFlow
{
    private readonly ISceneNavigator _navigator;
    private readonly GameObject _failUI;

    public GameOverFlow(ISceneNavigator navigator, GameObject failUI)
    {
        _navigator = navigator;
        _failUI = failUI;
    }

    public void Trigger()
    {
        if (_failUI != null)
            _failUI.SetActive(true);

        Time.timeScale = 1;
        _navigator.Load(SceneNames.GameStart);
    }
}
