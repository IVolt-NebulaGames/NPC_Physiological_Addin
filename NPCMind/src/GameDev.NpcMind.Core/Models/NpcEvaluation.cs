using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class NpcEvaluation
{
    public float Instability { get; init; }
    public float SelfCorrectionPotential { get; init; }
    public float WitnessReliability { get; init; }
    public float ConfessionPressure { get; init; }
    public float HarmRisk { get; init; }
    public float GroupSusceptibility { get; init; }
    public float StatusPanic { get; init; }
    public float ProjectionRisk { get; init; }
    public float NarrativeDistortion { get; init; }
    public float TrustTowardActor { get; init; }
    public float ThreatFromActor { get; init; }
    public float ComplianceTowardActor { get; init; }
    public StateBand StateBand { get; init; } = StateBand.Stable;
    public IReadOnlyList<string> Flags { get; init; } = Array.Empty<string>();
}
