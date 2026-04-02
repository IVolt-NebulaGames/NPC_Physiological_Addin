using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class SocioEconomicProfile
{
    public SocialClass SocialClass { get; set; } = SocialClass.Middle;
    public WealthTier WealthTier { get; set; } = WealthTier.Middle;
    public EducationTier EducationTier { get; set; } = EducationTier.College;
    public OccupationClass OccupationClass { get; set; } = OccupationClass.Service;
    public CultureOrientation CultureOrientation { get; set; } = CultureOrientation.Mixed;
    public float SocialCapital { get; set; } = 50f;
    public float CulturalCapital { get; set; } = 50f;
    public float ResourceSecurity { get; set; } = 50f;
    public float UpwardMobilityBelief { get; set; } = 50f;
    public float ClassAnxiety { get; set; } = 35f;
    public float StatusThreatSensitivity { get; set; } = 45f;
    public float InstitutionalTrust { get; set; } = 50f;
    public float AuthorityDeference { get; set; } = 45f;
    public float ScarcityMindset { get; set; } = 30f;
    public float ReputationDependence { get; set; } = 50f;
    public float CommunityEmbeddedness { get; set; } = 50f;
    public float OutGroupSuspicion { get; set; } = 25f;
    public float InGroupPreference { get; set; } = 50f;
    public float ClassSolidarity { get; set; } = 50f;
    public float Elitism { get; set; } = 20f;
    public float MoralTraditionalism { get; set; } = 50f;
    public float Cosmopolitanism { get; set; } = 50f;
}
