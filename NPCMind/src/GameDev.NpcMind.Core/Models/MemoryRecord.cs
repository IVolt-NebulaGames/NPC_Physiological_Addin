namespace GameDev.NpcMind.Core.Models;

public sealed class MemoryRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Fact { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public string Narrative { get; set; } = string.Empty;
    public float EmotionalWeight { get; set; } = 40f;
    public float Distortion { get; set; } = 10f;
    public float Confidence { get; set; } = 70f;
    public float Suppression { get; set; } = 0f;
    public float Rehearsal { get; set; } = 0f;
    public List<string> LinkedNpcIds { get; set; } = new();
    public List<string> Tags { get; set; } = new();
}
