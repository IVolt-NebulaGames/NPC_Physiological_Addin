using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class IntentionEngine
{
    public IReadOnlyList<IntentionCandidate> Score(NpcProfile npc, NpcEvaluation evaluation, SceneContext scene, SocialSignalProfile actor, ExtremeBehaviorResult extreme)
    {
        var t = npc.Traits;
        var s = npc.State;
        var p = npc.Psychology;
        var motives = npc.Motives;

        var candidates = new List<IntentionCandidate>
        {
            Candidate(IntentType.Observe,
                Clamp((s.DetailObservation * 0.32f) + (t[HumanTrait.Curiosity] * 0.18f) + (100f - evaluation.TrustTowardActor) * 0.10f + (100f - scene.SocialDensity) * 0.10f + (Function(npc, CognitiveFunction.Si) * 0.10f) + (Function(npc, CognitiveFunction.Ni) * 0.10f)),
                dialogueTone: DialogueTone.Calm,
                rationale: "Collects information before committing publicly."),

            Candidate(IntentType.Investigate,
                Clamp((motives[MotiveType.Truth] * 0.25f) + (motives[MotiveType.Curiosity] * 0.20f) + (s.DetailObservation * 0.15f) + (s.PatternBias * 0.10f) + (Function(npc, CognitiveFunction.Ni) * 0.10f) + (Function(npc, CognitiveFunction.Ti) * 0.10f) - (scene.AuthorityPresence * 0.05f)),
                dialogueTone: DialogueTone.Clinical,
                rationale: "Seeks causal clarity or hidden structure."),

            Candidate(IntentType.Comfort,
                Clamp((t[HumanTrait.Empathy] * 0.24f) + (t[HumanTrait.Compassion] * 0.18f) + (motives[MotiveType.Protection] * 0.18f) + (motives[MotiveType.Love] * 0.10f) + (Function(npc, CognitiveFunction.Fe) * 0.12f) + (Function(npc, CognitiveFunction.Fi) * 0.10f) - (evaluation.ThreatFromActor * 0.12f) - (scene.CrowdAnger * 0.08f)),
                dialogueTone: DialogueTone.Warm,
                rationale: "Moves to soothe distress and keep bonds intact."),

            Candidate(IntentType.Deescalate,
                Clamp((t[HumanTrait.Warmth] * 0.18f) + (motives[MotiveType.Protection] * 0.14f) + (scene.CrowdAnger * 0.10f) + (scene.GroupTension * 0.14f) + (Function(npc, CognitiveFunction.Fe) * 0.18f) + (Function(npc, CognitiveFunction.Te) * 0.08f)),
                dialogueTone: DialogueTone.Calm,
                rationale: "Prioritizes reducing open conflict."),

            Candidate(IntentType.Accuse,
                Clamp((evaluation.ProjectionRisk * 0.22f) + (t[HumanTrait.Suspicion] * 0.18f) + (scene.CrowdAnger * 0.10f) + (scene.MoralJudgmentClimate * 0.08f) + (motives[MotiveType.Justice] * 0.12f) + (motives[MotiveType.Revenge] * 0.10f) + (extreme.AggressionModifier * 0.10f) - (evaluation.TrustTowardActor * 0.08f)),
                dialogueTone: DialogueTone.Hostile,
                rationale: "Externalizes threat through blame.",
                shadowDriven: evaluation.ProjectionRisk >= 60f),

            Candidate(IntentType.HideEvidence,
                Clamp((motives[MotiveType.Protection] * 0.18f) + (motives[MotiveType.Control] * 0.12f) + (s.SecrecyLoad * 0.20f) + (s.EvidencePressure * 0.18f) + (s.DeceptionSkill * 0.12f) + (s.CleanupCompetence * 0.10f) - (s.HonestyUrge * 0.12f) - (evaluation.ConfessionPressure * 0.08f)),
                dialogueTone: DialogueTone.Evasive,
                rationale: "Preserves a person, hierarchy, or narrative by pruning facts.",
                shadowDriven: true),

            Candidate(IntentType.ControlNarrative,
                Clamp((t[HumanTrait.SocialMasking] * 0.18f) + (t[HumanTrait.Manipulativeness] * 0.16f) + (motives[MotiveType.Status] * 0.12f) + (motives[MotiveType.Control] * 0.14f) + (s.DeceptionSkill * 0.12f) + (Function(npc, CognitiveFunction.Fe) * 0.10f) + (Function(npc, CognitiveFunction.Te) * 0.10f) + (extreme.ManipulationModifier * 0.12f)),
                dialogueTone: DialogueTone.Persuasive,
                rationale: "Shapes what the room believes happened."),

            Candidate(IntentType.ProtectTarget,
                Clamp((motives[MotiveType.Protection] * 0.28f) + (t[HumanTrait.Loyalty] * 0.20f) + (s.AttachmentThreat * 0.12f) + (Function(npc, CognitiveFunction.Fi) * 0.12f) + (Function(npc, CognitiveFunction.Fe) * 0.10f) - (evaluation.ConfessionPressure * 0.08f)),
                dialogueTone: DialogueTone.Formal,
                rationale: "Shields a person even at the expense of truth."),

            Candidate(IntentType.Manipulate,
                Clamp((t[HumanTrait.Manipulativeness] * 0.24f) + (s.DeceptionSkill * 0.18f) + (motives[MotiveType.Control] * 0.12f) + (motives[MotiveType.Status] * 0.10f) + (Function(npc, CognitiveFunction.Ne) * 0.08f) + (Function(npc, CognitiveFunction.Fe) * 0.08f) + (extreme.ManipulationModifier * 0.12f) - (evaluation.ThreatFromActor * 0.08f)),
                dialogueTone: DialogueTone.Persuasive,
                rationale: "Tests leverage and redirects the social frame."),

            Candidate(IntentType.Confess,
                Clamp((evaluation.ConfessionPressure * 0.35f) + (s.GuiltSensitivity * 0.18f) + (motives[MotiveType.Truth] * 0.12f) + (Function(npc, CognitiveFunction.Fi) * 0.08f) + (actor.MoralCredibility * 0.10f) - (s.DeceptionSkill * 0.10f) - (s.FearThreshold * 0.08f)),
                dialogueTone: DialogueTone.Confessional,
                rationale: "Moves toward truth release or sacrificial admission."),

            Candidate(IntentType.Flee,
                Clamp((evaluation.ThreatFromActor * 0.24f) + (s.CorneredState * 0.16f) + (s.ShameSensitivity * 0.12f) + (t[HumanTrait.Impulsivity] * 0.12f) + (Function(npc, CognitiveFunction.Se) * 0.10f) + (extreme.WithdrawalModifier * 0.08f) - (scene.PhysicalConfinement * 0.08f)),
                dialogueTone: DialogueTone.Pleading,
                rationale: "Exits rather than risk exposure or domination.",
                shadowDriven: evaluation.StateBand >= StateBand.Cornered),

            Candidate(IntentType.Bargain,
                Clamp((s.DeceptionSkill * 0.18f) + (evaluation.ComplianceTowardActor * 0.14f) + (motives[MotiveType.Security] * 0.14f) + (motives[MotiveType.Control] * 0.10f) + (t[HumanTrait.Charisma] * 0.10f) + (Function(npc, CognitiveFunction.Te) * 0.08f) + (Function(npc, CognitiveFunction.Fe) * 0.08f)),
                dialogueTone: DialogueTone.Persuasive,
                rationale: "Trades information, loyalty, or compliance for protection."),

            Candidate(IntentType.TestLoyalty,
                Clamp((motives[MotiveType.Belonging] * 0.16f) + (motives[MotiveType.Protection] * 0.14f) + (t[HumanTrait.Loyalty] * 0.14f) + (evaluation.GroupSusceptibility * 0.14f) + (s.AttachmentThreat * 0.10f) + (scene.GroupTension * 0.08f) + (Function(npc, CognitiveFunction.Fe) * 0.08f) + (Function(npc, CognitiveFunction.Fi) * 0.08f)),
                dialogueTone: DialogueTone.Formal,
                rationale: "Seeks proof of who is truly inside the circle."),

            Candidate(IntentType.Sabotage,
                Clamp((evaluation.HarmRisk * 0.22f) + (t[HumanTrait.Envy] * 0.10f) + (motives[MotiveType.Revenge] * 0.16f) + (s.SecrecyLoad * 0.10f) + (s.CleanupCompetence * 0.08f) + (extreme.AggressionModifier * 0.08f) + (extreme.ManipulationModifier * 0.08f) - (t[HumanTrait.Compassion] * 0.10f)),
                dialogueTone: DialogueTone.Bitter,
                rationale: "Damages evidence, plans, or bonds rather than confronting directly.",
                shadowDriven: true),

            Candidate(IntentType.SeekAlliance,
                Clamp((motives[MotiveType.Security] * 0.16f) + (motives[MotiveType.Belonging] * 0.18f) + (evaluation.TrustTowardActor * 0.18f) + (actor.HelpfulnessSignal * 0.10f) + (Function(npc, CognitiveFunction.Fe) * 0.08f) + (Function(npc, CognitiveFunction.Ne) * 0.06f) - (evaluation.ThreatFromActor * 0.10f)),
                dialogueTone: DialogueTone.Warm,
                rationale: "Seeks stabilizing coalition or private safety."),

            Candidate(IntentType.Confront,
                Clamp((evaluation.HarmRisk * 0.14f) + (t[HumanTrait.Dominance] * 0.20f) + (motives[MotiveType.Justice] * 0.12f) + (motives[MotiveType.Power] * 0.12f) + (Function(npc, CognitiveFunction.Se) * 0.08f) + (Function(npc, CognitiveFunction.Te) * 0.08f) + (scene.CrowdAnger * 0.08f)),
                dialogueTone: DialogueTone.Commanding,
                rationale: "Pushes directly into conflict to force a resolution."),

            Candidate(IntentType.Gossip,
                Clamp((scene.GossipVolume * 0.20f) + (t[HumanTrait.Charisma] * 0.14f) + (t[HumanTrait.Curiosity] * 0.14f) + (s.RumorSusceptibility * 0.10f) + (Function(npc, CognitiveFunction.Ne) * 0.10f) + (Function(npc, CognitiveFunction.Fe) * 0.08f) + (evaluation.NarrativeDistortion * 0.10f)),
                dialogueTone: DialogueTone.Mocking,
                rationale: "Uses circulating story fragments as social currency."),

            Candidate(IntentType.Submit,
                Clamp((evaluation.ComplianceTowardActor * 0.28f) + (evaluation.ThreatFromActor * 0.12f) + (seeminglyLowPower(npc) * 0.10f) + (scene.AuthorityPresence * 0.14f) - (t[HumanTrait.Independence] * 0.16f)),
                dialogueTone: DialogueTone.Formal,
                rationale: "Defers to authority or higher status to avoid greater harm."),

            Candidate(IntentType.Command,
                Clamp((t[HumanTrait.Dominance] * 0.22f) + (t[HumanTrait.NeedForControl] * 0.16f) + (motives[MotiveType.Control] * 0.18f) + (scene.AuthorityPresence * 0.12f) + (Function(npc, CognitiveFunction.Te) * 0.14f)),
                dialogueTone: DialogueTone.Commanding,
                rationale: "Attempts to seize scene leadership or define procedure."),

            Candidate(IntentType.Withdraw,
                Clamp((evaluation.ThreatFromActor * 0.14f) + (s.StressLoad * 0.10f) + (t[HumanTrait.Independence] * 0.14f) + (extreme.WithdrawalModifier * 0.18f) + (Function(npc, CognitiveFunction.Fi) * 0.08f) + (Function(npc, CognitiveFunction.Ni) * 0.08f) - (scene.PhysicalConfinement * 0.06f)),
                dialogueTone: DialogueTone.Evasive,
                rationale: "Pulls inward to preserve self-control or secrecy."),

            Candidate(IntentType.Scapegoat,
                Clamp((evaluation.ProjectionRisk * 0.24f) + (scene.CrowdAnger * 0.14f) + (scene.GroupthinkPressure * 0.14f) + (s.SecrecyLoad * 0.10f) + (motives[MotiveType.Protection] * 0.08f) + (t[HumanTrait.Manipulativeness] * 0.08f)),
                dialogueTone: DialogueTone.Hostile,
                rationale: "Offers a target to stabilize the group and redirect danger.",
                shadowDriven: true),

            Candidate(IntentType.Misdirect,
                Clamp((evaluation.NarrativeDistortion * 0.14f) + (t[HumanTrait.Manipulativeness] * 0.18f) + (s.DeceptionSkill * 0.20f) + (motives[MotiveType.Security] * 0.10f) + (scene.GossipVolume * 0.08f) + (Function(npc, CognitiveFunction.Ne) * 0.10f) + (extreme.ManipulationModifier * 0.08f)),
                dialogueTone: DialogueTone.Evasive,
                rationale: "Introduces plausible alternatives to delay exposure."),

            Candidate(IntentType.EnforceOrder,
                Clamp((t[HumanTrait.Discipline] * 0.18f) + (t[HumanTrait.NeedForControl] * 0.16f) + (motives[MotiveType.Security] * 0.14f) + (scene.AuthorityPresence * 0.10f) + (scene.GroupTension * 0.10f) + (Function(npc, CognitiveFunction.Si) * 0.08f) + (Function(npc, CognitiveFunction.Te) * 0.10f)),
                dialogueTone: DialogueTone.Formal,
                rationale: "Restores procedural stability as a defense against chaos."),

            Candidate(IntentType.AppealToGroup,
                Clamp((evaluation.GroupSusceptibility * 0.18f) + (scene.SocialDensity * 0.12f) + (scene.MoralJudgmentClimate * 0.10f) + (motives[MotiveType.Belonging] * 0.12f) + (t[HumanTrait.Charisma] * 0.10f) + (Function(npc, CognitiveFunction.Fe) * 0.12f)),
                dialogueTone: DialogueTone.Persuasive,
                rationale: "Uses crowd norms, family myth, class identity, or shared grief."),

        };

        return candidates
            .OrderByDescending(candidate => candidate.Score)
            .Take(6)
            .ToList();
    }

    private static IntentionCandidate Candidate(IntentType intent, float score, DialogueTone dialogueTone, string rationale, bool shadowDriven = false, string? targetNpcId = null)
        => new()
        {
            Intent = intent,
            Score = score,
            Tone = dialogueTone,
            Rationale = rationale,
            IsShadowDriven = shadowDriven,
            TargetNpcId = targetNpcId
        };

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);

    private static float seeminglyLowPower(NpcProfile npc)
        => npc.SocioEconomics.SocialClass switch
        {
            SocialClass.Underclass or SocialClass.WorkingClass => 70f,
            SocialClass.LowerMiddle or SocialClass.Middle => 40f,
            _ => 15f
        };

    private static float Function(NpcProfile npc, CognitiveFunction function)
    {
        var stack = npc.Psychology.FunctionStack;
        return function == stack.Dominant ? npc.Psychology.DominantStrength
            : function == stack.Auxiliary ? npc.Psychology.AuxiliaryStrength
            : function == stack.Tertiary ? npc.Psychology.TertiaryStrength
            : function == stack.Inferior ? npc.Psychology.InferiorStrength
            : 0f;
    }
}
