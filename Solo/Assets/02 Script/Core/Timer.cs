using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TMP_Text timerText;
    public float time = 120;

    private float _remaining;

    private void Start()
    {
        _remaining = time;
    }

    private void Update()
    {
        Tick();
    }

    private void Tick()
    {
        if (Mathf.Floor(_remaining) <= 0)
        {
            Time.timeScale = 0;
            return;
        }

        _remaining -= Time.deltaTime;
        timerText.text = Mathf.Floor(_remaining).ToString();
    }
}
