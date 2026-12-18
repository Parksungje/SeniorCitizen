using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    [SerializeField] private GameObject failUI;

    private void Update()
    {
        if (Time.timeScale != 0)
            return;

        failUI.SetActive(true);
        Time.timeScale = 1;
        SceneManager.LoadScene("GameStart");
    }
}
