namespace GameDev.NpcMind.Core.Models;

public sealed class NpcProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Pronouns { get; set; } = "they/them";
    public string Culture { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public PsychologicalProfile Psychology { get; set; } = new();
    public SocioEconomicProfile SocioEconomics { get; set; } = new();
    public TraitVector Traits { get; set; } = TraitVector.CreateDefault();
    public DynamicState State { get; set; } = new();
    public MotiveProfile Motives { get; set; } = new();
    public List<GroupMembership> Groups { get; set; } = new();
    public List<LifeEvent> LifeHistory { get; set; } = new();
    public MemoryLedger MemoryLedger { get; set; } = new();
    public Dictionary<string, RelationshipEdge> Relationships { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public NpcSecrets Secrets { get; set; } = new();
    public List<string> SelfCorrectionStrategies { get; set; } = new();
    public List<string> ExtremeBehaviorModes { get; set; } = new();
    public string CrackCondition { get; set; } = string.Empty;
    public Dictionary<string, float> Tags { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public RelationshipEdge GetOrCreateRelationship(string targetNpcId)
    {
        if (!Relationships.TryGetValue(targetNpcId, out var relationship))
        {
            relationship = new RelationshipEdge { TargetNpcId = targetNpcId };
            Relationships[targetNpcId] = relationship;
        }

        return relationship;
    }
}
