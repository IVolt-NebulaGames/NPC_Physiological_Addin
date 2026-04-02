using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class PsychologicalProfile
{
    public int AttitudeIndex { get; set; }
    public FunctionStack FunctionStack { get; set; } = new();
    public float DominantStrength { get; set; } = 78f;
    public float AuxiliaryStrength { get; set; } = 64f;
    public float TertiaryStrength { get; set; } = 46f;
    public float InferiorStrength { get; set; } = 28f;
    public float PersonaStrength { get; set; } = 60f;
    public float ShadowPressure { get; set; } = 35f;
    public float SelfIntegration { get; set; } = 50f;
    public float ProjectionTendency { get; set; } = 35f;
    public float CompensationDrive { get; set; } = 45f;
    public float EnantiodromiaRisk { get; set; } = 30f;
    public AttachmentStyle AttachmentStyle { get; set; } = AttachmentStyle.Secure;
    public MoralOrientation MoralOrientation { get; set; } = MoralOrientation.Duty;
    public ArchetypalProfile Archetypes { get; set; } = new();
    public Dictionary<DefenseMechanism, float> DefensePreferences { get; set; } = CreateDefaultDefensePreferences();

    public float GetDefenseWeight(DefenseMechanism mechanism)
        => DefensePreferences.TryGetValue(mechanism, out var value) ? value : 0f;

    public static Dictionary<DefenseMechanism, float> CreateDefaultDefensePreferences(float baseline = 25f)
    {
        var values = new Dictionary<DefenseMechanism, float>();
        foreach (var mechanism in Enum.GetValues<DefenseMechanism>())
        {
            values[mechanism] = baseline;
        }

        return values;
    }
}
