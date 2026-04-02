using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class LifeEvent
{
    public LifeEventKind Kind { get; set; } = LifeEventKind.Success;
    public int AgeOccurred { get; set; }
    public float EmotionalImpact { get; set; } = 40f;
    public float StatusImpact { get; set; }
    public float SecurityImpact { get; set; }
    public float MeaningImpact { get; set; }
    public string Summary { get; set; } = string.Empty;
}
