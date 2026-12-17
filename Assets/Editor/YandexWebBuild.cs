using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class YandexWebBuild
{
    const string OutputFolder = "Builds/Yandex";
    const long SizeLimit = 100L * 1024L * 1024L;

    [MenuItem("Build/Yandex Games")]
    public static void Build()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Yandex Games", "Выйди из Play Mode и запусти сборку ещё раз.", "OK");
            return;
        }

        var previous = EditorUserBuildSettings.activeBuildTarget;
        var previousGroup = BuildPipeline.GetBuildTargetGroup(previous);
        var projectRoot = Directory.GetParent(Application.dataPath).FullName;
        var output = Path.Combine(projectRoot, "Builds", "Yandex");
        var zipPath = Path.Combine(projectRoot, "Builds", "Yandex.zip");

        try
        {
            if (Directory.Exists(output))
                Directory.Delete(output, true);
            Directory.CreateDirectory(output);

            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            };

            if (options.scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("Yandex Games", "В Build Settings нет включённых сцен.", "OK");
                return;
            }

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorUtility.DisplayDialog("Yandex Games", "Сборка не удалась: " + report.summary.result, "OK");
                return;
            }

            if (File.Exists(zipPath))
                File.Delete(zipPath);

            var bytes = 0L;
            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (var file in Directory.GetFiles(output, "*", SearchOption.AllDirectories))
                {
                    bytes += new FileInfo(file).Length;
                    var entry = file.Substring(output.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Replace('\\', '/');
                    zip.CreateEntryFromFile(file, entry, System.IO.Compression.CompressionLevel.Optimal);
                }
            }

            var megabytes = bytes / (1024d * 1024d);
            var message = "Архив: " + zipPath + "\nРазмер папки: " + megabytes.ToString("0.0") + " МБ.";
            if (bytes > SizeLimit)
                message += "\n\nПапка больше 100 МБ. Яндекс такой архив не примет.";
            EditorUtility.DisplayDialog("Yandex Games", message, "OK");
        }
        finally
        {
            if (EditorUserBuildSettings.activeBuildTarget != previous)
                EditorUserBuildSettings.SwitchActiveBuildTarget(previousGroup, previous);
        }
    }
}
