using DG.Tweening;
using TMPro;
using UnityEngine;

public class KeyInput : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _collision;
    [SerializeField] private TMP_Text _text;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        _text.DOFade(0, 0.5f);
        _collision.enabled = false;
        Destroy(gameObject);
    }
}
