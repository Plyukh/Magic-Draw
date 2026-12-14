using UnityEngine;
using UnityEngine.UI;

public class CanvasEffect : MonoBehaviour
{
    public float speed;
    public float addX;
    public float addY;
    private Vector2 startPosition;
    private RectTransform rectTransform;
    private Text label;
    private bool size;

    private void Start()
    {
        label = GetComponent<Text>();
        label.color += new Color32(0,0,0,255);

        rectTransform = GetComponent<RectTransform>();

        rectTransform.anchoredPosition = new Vector2(startPosition.x, startPosition.y + addY) * addX;
    }

    private void Update()
    {
        int fontSize = label.fontSize;
        if (fontSize >= 100)
        {
            size = true;
        }
        if (size)
        {
            label.fontSize = fontSize - 1;
        }
        else
        {
            label.fontSize = fontSize + 1;
        }

        rectTransform.anchoredPosition += new Vector2(0, speed);
        if (label.fontSize == 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeEffect(Vector2 Position)
    {
        startPosition = Position;
    }
    public void TakeEffect(Vector2 Position, string Text)
    {
        if (label == null)
        {
            label = GetComponent<Text>();
        }

        label.text = Text;
        startPosition = Position;
    }
}
