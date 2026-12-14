using UnityEngine;
using UnityEditor;

if (EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Exit Play Mode before editing the prefab.");

var path = "Assets/Prefabs/Effects/Casting Effect.prefab";
var root = PrefabUtility.LoadPrefabContents(path);
try
{
    var systems = root.GetComponentsInChildren<ParticleSystem>(true);
    foreach (var ps in systems)
    {
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.emitterVelocityMode = ParticleSystemEmitterVelocityMode.Custom;
        main.emitterVelocity = Vector3.zero;
        main.maxParticles = 320;
        var emission = ps.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(75f, 100f);
        EditorUtility.SetDirty(ps);
    }

    PrefabUtility.SaveAsPrefabAsset(root, path);
}
finally
{
    PrefabUtility.UnloadPrefabContents(root);
}

var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
var check = new System.Text.StringBuilder();
foreach (var ps in saved.GetComponentsInChildren<ParticleSystem>(true))
{
    var main = ps.main;
    var emission = ps.emission;
    check.Append(ps.gameObject.name);
    check.Append(" space=").Append(main.simulationSpace);
    check.Append(" emitter=").Append(main.emitterVelocityMode);
    check.Append(" vel=").Append(main.emitterVelocity.ToString("F2"));
    check.Append(" max=").Append(main.maxParticles);
    check.Append(" life=").Append(main.startLifetime.constant.ToString("F2"));
    check.Append(" rate=").Append(emission.rateOverTime.constantMin.ToString("F0"));
    check.Append("-").Append(emission.rateOverTime.constantMax.ToString("F0"));
    check.Append('\n');
}
return check.ToString();
