using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class IntentionCandidate
{
    public IntentType Intent { get; init; }
    public float Score { get; init; }
    public DialogueTone Tone { get; init; }
    public string Rationale { get; init; } = string.Empty;
    public bool IsShadowDriven { get; init; }
    public string? TargetNpcId { get; init; }
}
