using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class SocioEconomicResponseEngine
{
    public IReadOnlyList<string> ApplySceneAndActorPressure(NpcProfile npc, SceneContext scene, SocialSignalProfile actor)
    {
        var notes = new List<string>();
        var se = npc.SocioEconomics;
        var state = npc.State;

        var statusThreat = Clamp(
            (scene.StatusCompetition * 0.30f) +
            (actor.ApparentStatus * 0.18f) +
            (actor.AuthoritySignal * 0.08f) +
            (se.StatusThreatSensitivity * 0.20f) +
            (se.ReputationDependence * 0.10f) -
            (actor.WarmthSignal * 0.06f));
        state.StatusThreat = Blend(state.StatusThreat, statusThreat, 0.55f);

        var scarcityPressure = Clamp(
            (scene.EconomicScarcityCue * 0.40f) +
            (se.ScarcityMindset * 0.28f) +
            ((actor.WealthDisplay - 50f) * 0.10f) +
            (state.EconomicThreat * 0.20f));
        state.ScarcityPressure = Blend(state.ScarcityPressure, scarcityPressure, 0.50f);

        if (actor.ApparentStatus >= 70f && se.AuthorityDeference >= 60f)
        {
            state.MaskIntegrity = Clamp(state.MaskIntegrity + 4f);
            notes.Add("High-status actor increases formal restraint.");
        }

        if (actor.WealthDisplay >= 70f && se.ClassSolidarity >= 65f && se.SocialClass <= SocialClass.WorkingClass)
        {
            npc.Traits[HumanTrait.Envy] = Clamp(npc.Traits[HumanTrait.Envy] + 6f);
            notes.Add("Visible wealth triggers class resentment.");
        }

        if (actor.InGroupSimilarity <= 25f && se.OutGroupSuspicion >= 55f)
        {
            state.ThreatPerception = Clamp(state.ThreatPerception + 6f);
            notes.Add("Out-group signal elevates suspicion.");
        }

        if (actor.VulnerabilitySignal >= 60f && npc.Motives[MotiveType.Protection] >= 65f)
        {
            npc.Traits[HumanTrait.Compassion] = Clamp(npc.Traits[HumanTrait.Compassion] + 4f);
            notes.Add("Visible vulnerability activates protective motive.");
        }

        if (scene.StatusCompetition >= 65f && se.ReputationDependence >= 70f)
        {
            state.PublicExposure = Clamp(state.PublicExposure + 8f);
            notes.Add("Public hierarchy makes the NPC defend face.");
        }

        return notes;
    }

    private static float Blend(float current, float target, float factor)
        => Clamp((current * (1f - factor)) + (target * factor));

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);
}
