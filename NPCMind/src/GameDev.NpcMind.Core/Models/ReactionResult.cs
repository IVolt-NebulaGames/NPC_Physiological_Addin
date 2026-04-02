using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class ReactionResult
{
    public IntentType Intention { get; init; }
    public ReactionType PrimaryReaction { get; init; }
    public DialogueTone Tone { get; init; }
    public float TrustDelta { get; init; }
    public float SuspicionDelta { get; init; }
    public float Disclosure { get; init; }
    public float Aggression { get; init; }
    public float Cooperation { get; init; }
    public bool InvokesGroup { get; init; }
    public bool AltersEvidence { get; init; }
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}
