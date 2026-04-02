namespace GameDev.NpcMind.Core.Models;

public sealed class RelationshipEdge
{
    public string TargetNpcId { get; set; } = string.Empty;
    public float Trust { get; set; } = 50f;
    public float Fear { get; set; } = 0f;
    public float Respect { get; set; } = 50f;
    public float Attachment { get; set; } = 20f;
    public float Dependency { get; set; } = 0f;
    public float Jealousy { get; set; } = 0f;
    public float Projection { get; set; } = 0f;
    public float Attraction { get; set; } = 0f;
    public float Loyalty { get; set; } = 40f;
    public float Resentment { get; set; } = 0f;
    public float SharedSecrets { get; set; } = 0f;
    public float Leverage { get; set; } = 0f;
    public float Grievance { get; set; } = 0f;
    public float Empathy { get; set; } = 50f;
    public float Suspicion { get; set; } = 10f;

    public float BondScore()
        => Math.Clamp((Trust * 0.30f) + (Respect * 0.20f) + (Attachment * 0.20f) + (Loyalty * 0.20f) + (Empathy * 0.10f) - (Fear * 0.15f) - (Resentment * 0.20f), 0f, 100f);
}
