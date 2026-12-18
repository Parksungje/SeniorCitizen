using UnityEngine;

public abstract class Prisoner : MonoBehaviour
{
    private static int _caughtCount;

    private readonly ISceneNavigator _navigator = new SceneNavigator();

    protected abstract int TotalCount { get; }
    protected abstract string NextScene { get; }

    private void Awake()
    {
        _caughtCount = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Light"))
            return;

        Destroy(gameObject);
        _caughtCount++;

        if (_caughtCount == TotalCount)
            _navigator.Load(NextScene);
    }
}
