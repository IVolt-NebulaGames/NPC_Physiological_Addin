namespace GameDev.NpcMind.Core.Models;

public sealed class SocialSignalProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public float WarmthSignal { get; set; } = 50f;
    public float CompetenceSignal { get; set; } = 50f;
    public float AuthoritySignal { get; set; } = 50f;
    public float ApparentStatus { get; set; } = 50f;
    public float WealthDisplay { get; set; } = 50f;
    public float VulnerabilitySignal { get; set; } = 20f;
    public float ThreatSignal { get; set; } = 20f;
    public float FamiliaritySignal { get; set; } = 0f;
    public float IntimacySignal { get; set; } = 0f;
    public float InGroupSimilarity { get; set; } = 30f;
    public float MoralCredibility { get; set; } = 50f;
    public float UnpredictabilitySignal { get; set; } = 30f;
    public float AttractionSignal { get; set; } = 0f;
    public float NeedinessSignal { get; set; } = 0f;
    public float SuspicionSignal { get; set; } = 0f;
    public float HelpfulnessSignal { get; set; } = 50f;
    public float ReputationSignal { get; set; } = 50f;
}
