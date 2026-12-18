using TMPro;
using UnityEngine;

public class ActiveChanger : MonoBehaviour
{
    private static readonly Color Hidden = new Color(1, 1, 1, 0);

    [SerializeField] private bool active;
    [SerializeField] private bool useText;

    public void ActiveSwitch()
    {
        active = !active;

        if (useText)
            GetComponent<TMP_Text>().color = active ? Color.white : Hidden;
        else
            gameObject.SetActive(active);
    }
}
