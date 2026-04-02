using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class NpcSimulationEngine
{
    private readonly SocioEconomicResponseEngine _socioEconomicResponseEngine = new();
    private readonly GroupDynamicsEngine _groupDynamicsEngine = new();
    private readonly DerivedMetricCalculator _derivedMetricCalculator = new();
    private readonly SelfCorrectionEngine _selfCorrectionEngine = new();
    private readonly ExtremeBehaviorEngine _extremeBehaviorEngine = new();
    private readonly IntentionEngine _intentionEngine = new();
    private readonly ReactionEngine _reactionEngine = new();

    public SimulationTickResult Step(NpcProfile npc, SceneContext scene, SocialSignalProfile actor)
    {
        var notes = new List<string>();
        notes.AddRange(_groupDynamicsEngine.Apply(npc, scene));
        notes.AddRange(_socioEconomicResponseEngine.ApplySceneAndActorPressure(npc, scene, actor));

        npc.State.EvidencePressure = Blend(npc.State.EvidencePressure, scene.EvidencePressure, 0.55f);
        npc.State.ThreatPerception = Blend(npc.State.ThreatPerception, (scene.GroupTension * 0.30f) + (actor.ThreatSignal * 0.30f) + (scene.AuthorityPresence * 0.15f), 0.45f);
        npc.State.Fatigue = Clamp(npc.State.Fatigue + (scene.SocialDensity * 0.05f) + (scene.WeatherStress * 0.08f));
        npc.State.CorneredState = Clamp((scene.PhysicalConfinement * 0.24f) + (npc.State.EvidencePressure * 0.22f) + (npc.State.PublicExposure * 0.16f) + (npc.State.StatusThreat * 0.12f));
        npc.State.StressLoad = Clamp(npc.State.StressLoad + (scene.GroupTension * 0.10f) + (scene.CrowdFear * 0.05f) + (npc.State.EvidencePressure * 0.06f));

        var preEvaluation = _derivedMetricCalculator.Evaluate(npc, scene, actor);
        var selfCorrection = _selfCorrectionEngine.Apply(npc, scene, preEvaluation);
        notes.AddRange(selfCorrection.Notes);

        var postCorrectionEvaluation = _derivedMetricCalculator.Evaluate(npc, scene, actor);
        var extreme = _extremeBehaviorEngine.Evaluate(npc, postCorrectionEvaluation);
        notes.AddRange(extreme.Notes);

        var intentions = _intentionEngine.Score(npc, postCorrectionEvaluation, scene, actor, extreme);
        var selected = intentions[0];
        var reaction = _reactionEngine.Resolve(npc, selected, postCorrectionEvaluation, scene, actor, extreme);
        notes.AddRange(reaction.Notes);

        npc.State.MaskIntegrity = Clamp(npc.State.MaskIntegrity + (reaction.Cooperation * 0.02f) - (reaction.Aggression * 0.03f));
        npc.State.ShadowLeakage = Clamp(npc.State.ShadowLeakage + (reaction.Aggression * 0.04f) + (selected.IsShadowDriven ? 6f : 0f) - (selfCorrection.ShadowReduction * 0.20f));
        npc.State.SecrecyLoad = Clamp(npc.State.SecrecyLoad + (reaction.AltersEvidence ? 8f : -1f) + (selected.Intent is IntentType.HideEvidence or IntentType.Misdirect ? 4f : 0f));
        npc.State.PublicExposure = Clamp(npc.State.PublicExposure + (scene.IsPublic ? 4f : -3f) + (reaction.InvokesGroup ? 2f : 0f));

        return new SimulationTickResult
        {
            NpcId = npc.Id,
            NpcName = npc.Name,
            Evaluation = postCorrectionEvaluation,
            SelfCorrectionMode = selfCorrection.Mode,
            SelfCorrectionBlocked = selfCorrection.Blocked,
            ExtremeState = extreme.Label,
            SelectedIntention = selected,
            TopIntentions = intentions,
            Reaction = reaction,
            Notes = notes
        };
    }

    private static float Blend(float current, float target, float factor)
        => Clamp((current * (1f - factor)) + (target * factor));

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);
}
