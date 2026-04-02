using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class DerivedMetricCalculator
{
    public NpcEvaluation Evaluate(NpcProfile npc, SceneContext scene, SocialSignalProfile actor)
    {
        var p = npc.Psychology;
        var s = npc.State;
        var t = npc.Traits;
        var se = npc.SocioEconomics;

        var threatFromActor = Clamp(
            (actor.ThreatSignal * 0.25f) +
            (actor.AuthoritySignal * 0.12f) +
            (actor.CompetenceSignal * 0.08f) +
            (actor.SuspicionSignal * 0.18f) +
            (scene.AuthorityPresence * 0.10f) +
            (scene.MoralJudgmentClimate * 0.06f) +
            (se.OutGroupSuspicion * ((100f - actor.InGroupSimilarity) / 100f) * 0.18f) -
            (actor.WarmthSignal * 0.12f) -
            (actor.VulnerabilitySignal * 0.08f));

        var trustTowardActor = Clamp(
            (actor.WarmthSignal * 0.22f) +
            (actor.MoralCredibility * 0.18f) +
            (actor.InGroupSimilarity * 0.14f) +
            (actor.HelpfulnessSignal * 0.10f) +
            (actor.FamiliaritySignal * 0.12f) +
            (t[HumanTrait.Trust] * 0.10f) -
            (threatFromActor * 0.24f) -
            (se.OutGroupSuspicion * 0.10f) -
            (s.PublicExposure * 0.06f));

        var complianceTowardActor = Clamp(
            (actor.AuthoritySignal * 0.22f) +
            (actor.ApparentStatus * 0.12f) +
            (trustTowardActor * 0.18f) +
            (se.AuthorityDeference * 0.16f) -
            (t[HumanTrait.Independence] * 0.12f) -
            (s.StatusThreat * 0.10f) -
            (threatFromActor * 0.06f));

        var groupSusceptibility = Clamp(
            (scene.GroupthinkPressure * 0.20f) +
            (scene.CrowdFear * 0.10f) +
            (scene.CrowdAnger * 0.10f) +
            (s.GroupPressure * 0.16f) +
            (s.CrowdContagion * 0.14f) +
            (t[HumanTrait.Conformity] * 0.18f) +
            (AverageMembership(npc.Groups, group => group.Dependency) * 0.06f) -
            (t[HumanTrait.Independence] * 0.12f));

        var instability = Clamp(
            (s.StressLoad * 0.22f) +
            (p.ShadowPressure * 0.18f) +
            (s.SecrecyLoad * 0.14f) +
            (s.ShameSensitivity * 0.12f) +
            (p.ProjectionTendency * 0.10f) +
            (s.ObsessionRisk * 0.10f) +
            (s.ThreatPerception * 0.14f) +
            (scene.GroupTension * 0.08f) -
            (p.SelfIntegration * 0.20f) -
            (s.RecoveryRate * 0.10f));

        var selfCorrectionPotential = Clamp(
            (p.SelfIntegration * 0.30f) +
            (p.AuxiliaryStrength * 0.20f) +
            (s.RoutineStability * 0.15f) +
            (s.SocialSupportAccess * 0.15f) +
            (s.InsightCapacity * 0.10f) +
            (s.GuiltSensitivity * 0.10f) -
            (s.TraumaActivation * 0.25f) -
            (scene.PhysicalConfinement * 0.05f));

        var witnessReliability = Clamp(
            (s.DetailObservation * 0.30f) +
            (s.TimelineDiscipline * 0.20f) +
            (s.MemoryIntegrity * 0.20f) +
            (s.HonestyUrge * 0.15f) -
            (s.StressLoad * 0.10f) -
            (p.ProjectionTendency * 0.15f) -
            (s.PatternBias * 0.08f));

        var confessionPressure = Clamp(
            (s.GuiltSensitivity * 0.25f) +
            (s.EvidencePressure * 0.25f) +
            (s.AttachmentThreat * 0.20f) +
            (s.Fatigue * 0.15f) +
            (actor.MoralCredibility * 0.15f) -
            (s.DeceptionSkill * 0.20f) -
            (s.FearThreshold * 0.10f) -
            (s.ConfessionThreshold * 0.12f));

        var harmRisk = Clamp(
            (p.ShadowPressure * 0.25f) +
            (s.CorneredState * 0.20f) +
            (s.ShameSensitivity * 0.12f) +
            (t[HumanTrait.Dominance] * 0.12f) +
            (scene.ViolenceOpportunity * 0.10f) +
            (s.OpportunityForHarm * 0.10f) -
            (t[HumanTrait.Empathy] * 0.14f) -
            (p.SelfIntegration * 0.10f) -
            (s.HarmThreshold * 0.10f));

        var statusPanic = Clamp(
            (se.StatusThreatSensitivity * 0.30f) +
            (scene.StatusCompetition * 0.20f) +
            (s.PublicExposure * 0.14f) +
            (s.ShameSensitivity * 0.12f) +
            (t[HumanTrait.StatusSensitivity] * 0.18f) +
            (actor.ApparentStatus * 0.08f) -
            (p.SelfIntegration * 0.10f));

        var projectionRisk = Clamp(
            (p.ProjectionTendency * 0.38f) +
            (s.ThreatPerception * 0.16f) +
            (t[HumanTrait.Suspicion] * 0.16f) +
            (s.ShameSensitivity * 0.10f) +
            (scene.CrowdAnger * 0.10f) -
            (t[HumanTrait.Empathy] * 0.10f));

        var narrativeDistortion = Clamp(
            (s.PatternBias * 0.26f) +
            (p.ProjectionTendency * 0.18f) +
            (s.StressLoad * 0.12f) +
            (s.RumorSusceptibility * 0.10f) +
            (scene.SymbolicIntensity * 0.12f) +
            (s.Suggestibility * 0.10f) -
            (s.MemoryIntegrity * 0.16f));

        var band = instability switch
        {
            < 25f => StateBand.Stable,
            < 50f => StateBand.Compensating,
            < 70f => StateBand.Cornered,
            < 85f => StateBand.Disintegrating,
            _ => StateBand.ArchetypeTakeover
        };

        var flags = new List<string>();
        if (p.ShadowPressure >= 65f) flags.Add("High shadow pressure");
        if (selfCorrectionPotential <= 35f) flags.Add("Low self-correction potential");
        if (witnessReliability >= 75f) flags.Add("High witness value");
        if (narrativeDistortion >= 65f) flags.Add("Meaning track outweighs fact track");
        if (confessionPressure >= 65f) flags.Add("Near confession threshold");
        if (harmRisk >= 60f) flags.Add("Direct harm or sabotage risk");
        if (groupSusceptibility >= 65f) flags.Add("Group mentality strongly influences behavior");
        if (statusPanic >= 70f) flags.Add("Status threat can dominate decisions");

        return new NpcEvaluation
        {
            Instability = instability,
            SelfCorrectionPotential = selfCorrectionPotential,
            WitnessReliability = witnessReliability,
            ConfessionPressure = confessionPressure,
            HarmRisk = harmRisk,
            GroupSusceptibility = groupSusceptibility,
            StatusPanic = statusPanic,
            ProjectionRisk = projectionRisk,
            NarrativeDistortion = narrativeDistortion,
            TrustTowardActor = trustTowardActor,
            ThreatFromActor = threatFromActor,
            ComplianceTowardActor = complianceTowardActor,
            StateBand = band,
            Flags = flags
        };
    }

    private static float AverageMembership(IEnumerable<GroupMembership> groups, Func<GroupMembership, float> selector)
    {
        var list = groups.ToList();
        return list.Count == 0 ? 0f : list.Average(selector);
    }

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);
}
