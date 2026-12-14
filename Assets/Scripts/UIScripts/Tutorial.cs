using UnityEngine;

public class Tutorial : MonoBehaviour
{
    [SerializeField] GameObject[] tutorialObjects;
    [SerializeField] bool[] completeTutorial;

    private GameObject rightEnemy, leftEnemy;

    public bool[] CompleteTutorials
    {
        get
        {
            return completeTutorial;
        }
        set
        {
            completeTutorial = value;
        }
    }

    const float screenPadding = 24f;

    void LateUpdate()
    {
        for (int i = 0; i < tutorialObjects.Length; i++)
        {
            GameObject hint = tutorialObjects[i];
            if (hint == null || !hint.activeInHierarchy)
            {
                continue;
            }

            if (hint.name != "Draw Left" && hint.name != "Draw Right")
            {
                KeepInside(hint.transform as RectTransform, screenPadding);
            }

            Transform cursor = hint.transform.Find("Cursor");
            if (cursor != null)
            {
                KeepInside(cursor as RectTransform, screenPadding);
            }

            Transform draw = hint.transform.Find("Draw Image");
            if (draw != null)
            {
                KeepInside(draw as RectTransform, screenPadding);
            }
        }
    }

    static void KeepInside(RectTransform rect, float padding)
    {
        if (rect == null)
        {
            return;
        }

        Canvas canvas = rect.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return;
        }

        RectTransform area = canvas.transform as RectTransform;
        Vector3[] corners = new Vector3[4];
        Vector3[] bounds = new Vector3[4];
        rect.GetWorldCorners(corners);
        area.GetWorldCorners(bounds);

        float minX = corners[0].x;
        float maxX = corners[0].x;
        float minY = corners[0].y;
        float maxY = corners[0].y;
        float areaMinX = bounds[0].x;
        float areaMaxX = bounds[0].x;
        float areaMinY = bounds[0].y;
        float areaMaxY = bounds[0].y;
        for (int i = 1; i < 4; i++)
        {
            minX = Mathf.Min(minX, corners[i].x);
            maxX = Mathf.Max(maxX, corners[i].x);
            minY = Mathf.Min(minY, corners[i].y);
            maxY = Mathf.Max(maxY, corners[i].y);
            areaMinX = Mathf.Min(areaMinX, bounds[i].x);
            areaMaxX = Mathf.Max(areaMaxX, bounds[i].x);
            areaMinY = Mathf.Min(areaMinY, bounds[i].y);
            areaMaxY = Mathf.Max(areaMaxY, bounds[i].y);
        }

        float shiftX = 0f;
        float shiftY = 0f;
        if (minX < areaMinX + padding)
        {
            shiftX = areaMinX + padding - minX;
        }
        else if (maxX > areaMaxX - padding)
        {
            shiftX = areaMaxX - padding - maxX;
        }

        if (minY < areaMinY + padding)
        {
            shiftY = areaMinY + padding - minY;
        }
        else if (maxY > areaMaxY - padding)
        {
            shiftY = areaMaxY - padding - maxY;
        }

        if (shiftX != 0f || shiftY != 0f)
        {
            rect.position += new Vector3(shiftX, shiftY, 0f);
        }
    }

    public void ShowTutorial(int Index)
    {
        if (!completeTutorial[0] && Index == 0)
        {
            tutorialObjects[0].SetActive(true);
        }
        if (!completeTutorial[1] && Index == 1)
        {
            tutorialObjects[1].SetActive(true);
        }
        if (!completeTutorial[2] && Index == 2)
        {
            if (FindObjectOfType<CompanyManager>().currentStage == 2 && FindObjectsOfType<ScrollAnimations>().Length > 0)
            {
                tutorialObjects[2].SetActive(true);
            }
        }
        if (!completeTutorial[3] && Index == 3)
        {
            if (FindObjectsOfType<ItemIcon>().Length > 0 || FindObjectsOfType<EnemyIcon>().Length > 0 ||
                FindObjectsOfType<LocationIcon>().Length > 0)
            {
                tutorialObjects[3].SetActive(true);
            }
        }
    }

    public void CompleteTutorial(int Index)
    {
        if(completeTutorial[Index] == false)
        {
            if (Index == 2 || Index == 3)
            {
                if (tutorialObjects[2].activeInHierarchy)
                {
                    completeTutorial[Index] = true;
                    tutorialObjects[Index].SetActive(false);
                }
                else if (tutorialObjects[3].activeInHierarchy)
                {
                    completeTutorial[Index] = true;
                    tutorialObjects[Index].SetActive(false);
                }
            }
            else
            {
                completeTutorial[Index] = true;
                tutorialObjects[Index].SetActive(false);
            }
  
            ES3.Save("Tutorials", this);
        }
    }
}
