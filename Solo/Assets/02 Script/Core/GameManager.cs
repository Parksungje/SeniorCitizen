using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int totalEnemyCount;
    public int stage;

    private void Awake()
    {
        stage = 0;
    }
}
