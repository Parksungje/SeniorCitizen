using UnityEngine;

public abstract class SceneLoadButton : MonoBehaviour
{
    private readonly ISceneNavigator _navigator = new SceneNavigator();

    protected abstract string TargetScene { get; }

    public void ScenceLoad()
    {
        _navigator.Load(TargetScene);
    }
}
