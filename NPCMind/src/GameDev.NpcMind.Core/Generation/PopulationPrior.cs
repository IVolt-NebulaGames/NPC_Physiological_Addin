using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Generation;

public sealed class PopulationPrior
{
    public string Name { get; set; } = string.Empty;
    public int AttitudeMean { get; set; }
    public int AttitudeDeviation { get; set; } = 25;
    public float PersonaMean { get; set; } = 60f;
    public float ShadowMean { get; set; } = 40f;
    public float SelfIntegrationMean { get; set; } = 50f;
    public float ProjectionMean { get; set; } = 30f;
    public float CompensationMean { get; set; } = 40f;
    public float EnantiodromiaMean { get; set; } = 25f;
    public SocialClass SocialClass { get; set; } = SocialClass.Middle;
    public WealthTier WealthTier { get; set; } = WealthTier.Middle;
    public EducationTier EducationTier { get; set; } = EducationTier.College;
    public OccupationClass OccupationClass { get; set; } = OccupationClass.Service;
    public CultureOrientation CultureOrientation { get; set; } = CultureOrientation.Mixed;
    public List<WeightedOption<CognitiveFunction>> DominantFunctionWeights { get; } = new();
    public List<WeightedOption<PersonaArchetype>> PersonaWeights { get; } = new();
    public List<WeightedOption<WoundArchetype>> WoundWeights { get; } = new();
    public List<WeightedOption<CrisisArchetype>> CrisisWeights { get; } = new();
    public List<WeightedOption<AttachmentStyle>> AttachmentWeights { get; } = new();
    public List<WeightedOption<MoralOrientation>> MoralWeights { get; } = new();
    public Dictionary<HumanTrait, float> TraitMeans { get; } = new();
    public Dictionary<MotiveType, float> MotiveMeans { get; } = new();
    public Dictionary<DefenseMechanism, float> DefenseMeans { get; } = new();
    public Dictionary<string, float> StateMeans { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, float> SocioMeans { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<WeightedOption<LifeEventKind>> LifeEventWeights { get; } = new();
}
