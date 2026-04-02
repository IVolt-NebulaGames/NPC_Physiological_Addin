using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class ArchetypalProfile
{
    public PersonaArchetype Persona { get; set; } = PersonaArchetype.Caregiver;
    public WoundArchetype Wound { get; set; } = WoundArchetype.Orphan;
    public CrisisArchetype Crisis { get; set; } = CrisisArchetype.Judge;
}
