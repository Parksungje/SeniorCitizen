using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private GameObject failUI;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Prisoner"))
            return;

        Destroy(gameObject);
        failUI.SetActive(true);
        SceneManager.LoadScene("GameStart");
    }
}
