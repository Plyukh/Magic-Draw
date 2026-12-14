using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

await Wait.Until(() => Time.frameCount > 20);

Transform settings = null;
Scene scene = SceneManager.GetActiveScene();
foreach (GameObject root in scene.GetRootGameObjects())
{
    Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
    for (int i = 0; i < transforms.Length; i++)
    {
        if (transforms[i].name == "Settings")
        {
            settings = transforms[i];
            break;
        }
    }

    if (settings != null)
    {
        break;
    }
}

if (settings == null)
{
    return "missing";
}

settings.gameObject.SetActive(true);
StringBuilder report = new StringBuilder();
report.Append("active");
Transform cursor = settings;
while (cursor != null)
{
    report.Append(" / ").Append(cursor.name).Append(cursor.gameObject.activeInHierarchy ? "" : "(off)");
    cursor = cursor.parent;
}

int languages = 0;
Transform[] children = settings.GetComponentsInChildren<Transform>(true);
for (int i = 0; i < children.Length; i++)
{
    if (children[i].parent != null && children[i].parent.name == "Language" && children[i].GetComponent<UnityEngine.UI.Button>() != null)
    {
        languages++;
        report.Append(" | ").Append(children[i].name).Append(children[i].gameObject.activeSelf ? "" : " hidden");
    }
}

report.Append(" buttons=").Append(languages);
return report.ToString();
