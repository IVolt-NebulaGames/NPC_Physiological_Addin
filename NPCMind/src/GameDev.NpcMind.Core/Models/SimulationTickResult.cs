namespace GameDev.NpcMind.Core.Models;

public sealed class SimulationTickResult
{
    public string NpcId { get; init; } = string.Empty;
    public string NpcName { get; init; } = string.Empty;
    public NpcEvaluation Evaluation { get; init; } = new();
    public string SelfCorrectionMode { get; init; } = string.Empty;
    public bool SelfCorrectionBlocked { get; init; }
    public string ExtremeState { get; init; } = string.Empty;
    public IntentionCandidate SelectedIntention { get; init; } = new();
    public IReadOnlyList<IntentionCandidate> TopIntentions { get; init; } = Array.Empty<IntentionCandidate>();
    public ReactionResult Reaction { get; init; } = new();
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}
