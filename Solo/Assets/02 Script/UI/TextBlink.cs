using System.Collections;
using TMPro;
using UnityEngine;

public class TextBlink : MonoBehaviour
{
    private const string Message = "Click to Start";

    private readonly WaitForSeconds _interval = new WaitForSeconds(0.6f);

    private TMP_Text _text;
    private Coroutine _blink;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        _blink = StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        if (_blink != null)
            StopCoroutine(_blink);
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            _text.text = string.Empty;
            yield return _interval;
            _text.text = Message;
            yield return _interval;
        }
    }
}
