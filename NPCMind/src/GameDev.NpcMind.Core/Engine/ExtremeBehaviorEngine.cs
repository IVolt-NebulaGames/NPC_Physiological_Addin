using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class ExtremeBehaviorEngine
{
    public ExtremeBehaviorResult Evaluate(NpcProfile npc, NpcEvaluation evaluation)
    {
        if (evaluation.StateBand < StateBand.Disintegrating)
        {
            return new ExtremeBehaviorResult
            {
                IsActive = false,
                Label = "No crisis archetype takeover",
                Notes = Array.Empty<string>()
            };
        }

        var notes = new List<string>();
        var aggressionModifier = 0f;
        var manipulationModifier = 0f;
        var withdrawalModifier = 0f;
        var label = npc.Psychology.Archetypes.Crisis.ToString();

        switch (npc.Psychology.Archetypes.Crisis)
        {
            case CrisisArchetype.Judge:
                manipulationModifier += 6f;
                notes.Add("Turns moral certainty into condemnation and punishment.");
                break;
            case CrisisArchetype.Berserker:
                aggressionModifier += 14f;
                notes.Add("Moves toward immediate coercion or physical acting out.");
                break;
            case CrisisArchetype.ShadowQueen:
                manipulationModifier += 12f;
                notes.Add("Uses status, shame, and emotional leverage to dominate the room.");
                break;
            case CrisisArchetype.GodComplex:
                manipulationModifier += 10f;
                notes.Add("Treats people like variables inside a superior plan.");
                break;
            case CrisisArchetype.Trickster:
            case CrisisArchetype.TricksterMystic:
                manipulationModifier += 14f;
                notes.Add("Disorients others through ambiguity, symbols, and misdirection.");
                break;
            case CrisisArchetype.Avenger:
                aggressionModifier += 10f;
                notes.Add("Frames retaliation as justice.");
                break;
            case CrisisArchetype.ResentfulServant:
                manipulationModifier += 6f;
                withdrawalModifier += 4f;
                notes.Add("Performs duty while quietly sabotaging the target.");
                break;
            case CrisisArchetype.Voyeur:
                withdrawalModifier += 6f;
                manipulationModifier += 6f;
                notes.Add("Collects revelations and leaks them at the most destabilizing moment.");
                break;
            case CrisisArchetype.Martyr:
            case CrisisArchetype.MartyrJudge:
                withdrawalModifier += 8f;
                notes.Add("May confess falsely or absorb blame to control the moral frame.");
                break;
            case CrisisArchetype.Saboteur:
                manipulationModifier += 8f;
                aggressionModifier += 4f;
                notes.Add("Damages plans, evidence, or trust rather than engaging directly.");
                break;
            case CrisisArchetype.Executioner:
            case CrisisArchetype.Tyrant:
                aggressionModifier += 10f;
                manipulationModifier += 8f;
                notes.Add("Escalates to procedural cruelty, surveillance, or command force.");
                break;
            case CrisisArchetype.OracleOfDoom:
                withdrawalModifier += 4f;
                manipulationModifier += 10f;
                notes.Add("Uses inevitability and symbolic dread to shape decisions.");
                break;
            case CrisisArchetype.ColdStrategist:
                manipulationModifier += 12f;
                notes.Add("Subordinates empathy to a long-term winning line.");
                break;
        }

        npc.State.ShadowLeakage = Math.Clamp(npc.State.ShadowLeakage + 8f, 0f, 100f);
        npc.State.MaskIntegrity = Math.Clamp(npc.State.MaskIntegrity - 6f, 0f, 100f);

        return new ExtremeBehaviorResult
        {
            IsActive = true,
            Label = label,
            AggressionModifier = aggressionModifier,
            ManipulationModifier = manipulationModifier,
            WithdrawalModifier = withdrawalModifier,
            Notes = notes
        };
    }
}
