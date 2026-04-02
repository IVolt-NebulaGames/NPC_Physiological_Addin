namespace GameDev.NpcMind.Core.Models;

public sealed class SelfCorrectionResult
{
    public string Mode { get; init; } = string.Empty;
    public bool Blocked { get; init; }
    public float StressReduction { get; init; }
    public float ShadowReduction { get; init; }
    public float IntegrationGain { get; init; }
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}

public sealed class ExtremeBehaviorResult
{
    public bool IsActive { get; init; }
    public string Label { get; init; } = string.Empty;
    public float AggressionModifier { get; init; }
    public float ManipulationModifier { get; init; }
    public float WithdrawalModifier { get; init; }
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}
