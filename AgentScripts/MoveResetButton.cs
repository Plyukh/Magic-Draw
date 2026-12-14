using UnityEditor.SceneManagement;
using UnityEngine;

var scene = EditorSceneManager.GetActiveScene();
Transform reset = null;
foreach (GameObject root in scene.GetRootGameObjects())
{
    Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
    for (int i = 0; i < transforms.Length; i++)
    {
        if (transforms[i].name == "Reset Button")
        {
            reset = transforms[i];
            break;
        }
    }

    if (reset != null)
    {
        break;
    }
}

if (reset == null)
{
    return "reset button missing";
}

RectTransform rect = reset.GetComponent<RectTransform>();
rect.anchoredPosition = new Vector2(175.20013f, -80f);
EditorSceneManager.MarkSceneDirty(scene);
EditorSceneManager.SaveScene(scene);
return rect.anchoredPosition.x + "," + rect.anchoredPosition.y;
