using UnityEngine.SceneManagement;

public class SceneNavigator : ISceneNavigator
{
    public void Load(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
