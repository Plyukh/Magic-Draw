using UnityEngine;
using UnityEngine.UI;

public class ItemIcon : Icon
{
    private void Awake()
    {
        unlockSystem = FindObjectOfType<UnlockSystem>();
        if (transform.childCount == 0)
        {
            return;
        }

        Transform frame = transform.GetChild(0);
        if (frame.childCount == 0)
        {
            return;
        }

        icon = frame.GetChild(0).GetComponent<Image>();
        UpdateLoked();
    }
}
