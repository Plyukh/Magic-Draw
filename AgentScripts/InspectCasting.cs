using UnityEngine;
using UnityEditor;

var root = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Effects/Casting Effect.prefab");
var systems = root.GetComponentsInChildren<ParticleSystem>(true);
var lines = new System.Text.StringBuilder();
foreach (var ps in systems)
{
    var main = ps.main;
    var emission = ps.emission;
    var renderer = ps.GetComponent<ParticleSystemRenderer>();
    lines.Append(ps.gameObject.name);
    lines.Append(" space=").Append(main.simulationSpace);
    lines.Append(" emitterVel=").Append(main.emitterVelocityMode);
    lines.Append(" scaling=").Append(main.scalingMode);
    lines.Append(" max=").Append(main.maxParticles);
    lines.Append(" life=").Append(main.startLifetime.constant);
    lines.Append(" speed=").Append(main.startSpeed.constant);
    lines.Append(" size=").Append(main.startSize.constant);
    lines.Append(" rate=").Append(emission.rateOverTime.constantMin).Append("-").Append(emission.rateOverTime.constantMax);
    lines.Append(" rateMode=").Append(emission.rateOverTime.mode);
    lines.Append(" duration=").Append(main.duration);
    lines.Append(" loop=").Append(main.loop);
    lines.Append(" culling=").Append(main.cullingMode);
    lines.Append(" inherit=").Append(ps.inheritVelocity.enabled);
    lines.Append(" inheritMode=").Append(ps.inheritVelocity.mode);
    lines.Append(" sizeOL=").Append(ps.sizeOverLifetime.enabled);
    lines.Append(" colorOL=").Append(ps.colorOverLifetime.enabled);
    lines.Append(" renderer=").Append(renderer != null && renderer.enabled);
    lines.Append(" renderMode=").Append(renderer != null ? renderer.renderMode.ToString() : "-");
    lines.Append('\n');
}
return lines.ToString();
