using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class SelfCorrectionEngine
{
    public SelfCorrectionResult Apply(NpcProfile npc, SceneContext scene, NpcEvaluation evaluation)
    {
        var dominant = npc.Psychology.FunctionStack.Dominant;
        var mode = dominant switch
        {
            CognitiveFunction.Se => "Action and sensory grounding",
            CognitiveFunction.Si => "Routine and chronological order",
            CognitiveFunction.Ne => "Reframing through options and humor",
            CognitiveFunction.Ni => "Solitude and symbolic synthesis",
            CognitiveFunction.Te => "Planning, procedure, and command",
            CognitiveFunction.Ti => "Analysis and conceptual distance",
            CognitiveFunction.Fe => "Social repair and atmosphere management",
            CognitiveFunction.Fi => "Private values alignment and protective loyalty",
            _ => "Pause and breathe"
        };

        var blocked = scene.IsPublic && scene.GroupTension >= 65f && npc.Psychology.PersonaStrength >= 70f;
        var affordance = ComputeAffordance(dominant, scene);
        var stressReduction = blocked ? 0f : Clamp((evaluation.SelfCorrectionPotential * 0.18f) + (affordance * 0.22f) - (evaluation.Instability * 0.08f));
        var shadowReduction = blocked ? 0f : Clamp((npc.Psychology.SelfIntegration * 0.06f) + (affordance * 0.10f));
        var integrationGain = blocked ? 0f : Clamp((npc.State.InsightCapacity * 0.06f) + (npc.State.GuiltSensitivity * 0.04f) - (npc.State.TraumaActivation * 0.05f));

        if (!blocked)
        {
            npc.State.StressLoad = Clamp(npc.State.StressLoad - stressReduction);
            npc.Psychology.ShadowPressure = Clamp(npc.Psychology.ShadowPressure - shadowReduction);
            npc.Psychology.SelfIntegration = Clamp(npc.Psychology.SelfIntegration + integrationGain);
            npc.State.MaskIntegrity = Clamp(npc.State.MaskIntegrity + (stressReduction * 0.08f));
        }
        else
        {
            npc.Psychology.EnantiodromiaRisk = Clamp(npc.Psychology.EnantiodromiaRisk + 4f);
            npc.State.ShadowLeakage = Clamp(npc.State.ShadowLeakage + 5f);
        }

        var notes = new List<string>();
        notes.Add(blocked
            ? "Preferred self-correction mode is blocked by public pressure or role demands."
            : "Preferred self-correction mode reduces stress and narrows the gap between persona and shadow.");

        if (npc.Psychology.FunctionStack.Inferior == CognitiveFunction.Se && evaluation.StateBand >= StateBand.Disintegrating)
        {
            notes.Add("Inferior Se leak may trigger impulsive physical action.");
        }

        if (npc.Psychology.FunctionStack.Inferior == CognitiveFunction.Fi && evaluation.StateBand >= StateBand.Disintegrating)
        {
            notes.Add("Inferior Fi leak may convert cold control into wounded moral rage.");
        }

        return new SelfCorrectionResult
        {
            Mode = mode,
            Blocked = blocked,
            StressReduction = stressReduction,
            ShadowReduction = shadowReduction,
            IntegrationGain = integrationGain,
            Notes = notes
        };
    }

    private static float ComputeAffordance(CognitiveFunction dominant, SceneContext scene) => dominant switch
    {
        CognitiveFunction.Se => (100f - scene.PhysicalConfinement + scene.Safety + scene.ViolenceOpportunity) / 3f,
        CognitiveFunction.Si => (100f - scene.GossipVolume + scene.Safety + (100f - scene.StatusCompetition)) / 3f,
        CognitiveFunction.Ne => (100f - scene.PhysicalConfinement + 100f - scene.MoralJudgmentClimate + 100f - scene.AuthorityPresence) / 3f,
        CognitiveFunction.Ni => (100f - scene.SocialDensity + scene.SymbolicIntensity + 100f - scene.CrowdAnger) / 3f,
        CognitiveFunction.Te => (scene.AuthorityPresence + 100f - scene.GossipVolume + 100f - scene.CrowdAnger) / 3f,
        CognitiveFunction.Ti => (100f - scene.SocialDensity + 100f - scene.CrowdAnger + 100f - scene.GossipVolume) / 3f,
        CognitiveFunction.Fe => (scene.SocialDensity + 100f - scene.CrowdAnger + 100f - scene.GroupTension) / 3f,
        CognitiveFunction.Fi => (100f - scene.SocialDensity + 100f - scene.MoralJudgmentClimate + scene.Safety) / 3f,
        _ => 50f
    };

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);
}
