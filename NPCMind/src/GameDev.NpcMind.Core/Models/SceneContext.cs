using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class SceneContext
{
    public string SceneId { get; set; } = Guid.NewGuid().ToString("N");
    public SceneType SceneType { get; set; } = SceneType.QuietObservation;
    public bool IsPublic { get; set; }
    public float SocialDensity { get; set; } = 35f;
    public float EvidencePressure { get; set; } = 15f;
    public float AuthorityPresence { get; set; } = 20f;
    public float ViolenceOpportunity { get; set; } = 5f;
    public float EconomicScarcityCue { get; set; } = 10f;
    public float StatusCompetition { get; set; } = 15f;
    public float SymbolicIntensity { get; set; } = 10f;
    public float Safety { get; set; } = 70f;
    public float GroupTension { get; set; } = 15f;
    public float CrowdFear { get; set; } = 10f;
    public float CrowdAnger { get; set; } = 10f;
    public float GroupthinkPressure { get; set; } = 10f;
    public float GossipVolume { get; set; } = 10f;
    public float MoralJudgmentClimate { get; set; } = 20f;
    public float PhysicalConfinement { get; set; } = 15f;
    public float LightingOppression { get; set; } = 10f;
    public float WeatherStress { get; set; } = 0f;
    public List<string> PresentNpcIds { get; set; } = new();
    public Dictionary<string, float> GroupMood { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
