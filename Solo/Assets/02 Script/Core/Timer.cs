using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TMP_Text timerText;
    public float time = 120;

    private float _remaining;

    public event Action Expired;

    public bool IsExpired { get; private set; }

    private void Start()
    {
        _remaining = time;
    }

    private void Update()
    {
        if (IsExpired)
            return;

        if (Mathf.Floor(_remaining) <= 0)
        {
            IsExpired = true;
            Expired?.Invoke();
            return;
        }

        _remaining -= Time.deltaTime;
        timerText.text = Mathf.Floor(_remaining).ToString();
    }
}
