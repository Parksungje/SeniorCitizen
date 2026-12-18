using DG.Tweening;
using TMPro;
using UnityEngine;

public class TextFade : MonoBehaviour
{
    private Tween _tween;

    public void Fade(TMP_Text text, float value, float duration)
    {
        _tween?.Kill();
        _tween = text.DOFade(value, duration);
    }
}
