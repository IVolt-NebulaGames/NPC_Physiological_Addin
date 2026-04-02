namespace GameDev.NpcMind.Core.Models;

public sealed class DynamicState
{
    public float StressLoad { get; set; } = 20f;
    public float RecoveryRate { get; set; } = 50f;
    public float TraumaActivation { get; set; } = 10f;
    public float ShameSensitivity { get; set; } = 50f;
    public float GuiltSensitivity { get; set; } = 50f;
    public float FearThreshold { get; set; } = 50f;
    public float AngerThreshold { get; set; } = 50f;
    public float ControlNeed { get; set; } = 50f;
    public float AttachmentSecurity { get; set; } = 50f;
    public float ObsessionRisk { get; set; } = 30f;
    public float DissociationRisk { get; set; } = 20f;
    public float ImpulseControl { get; set; } = 50f;
    public float SocialSupportAccess { get; set; } = 50f;
    public float RoutineStability { get; set; } = 50f;
    public float InsightCapacity { get; set; } = 50f;
    public float DetailObservation { get; set; } = 50f;
    public float PatternBias { get; set; } = 50f;
    public float MemoryIntegrity { get; set; } = 50f;
    public float TimelineDiscipline { get; set; } = 50f;
    public float HonestyUrge { get; set; } = 50f;
    public float DeceptionSkill { get; set; } = 50f;
    public float SecrecyLoad { get; set; } = 20f;
    public float EvidencePanic { get; set; } = 20f;
    public float RumorSusceptibility { get; set; } = 30f;
    public float Suggestibility { get; set; } = 25f;
    public float ConfessionThreshold { get; set; } = 60f;
    public float HarmThreshold { get; set; } = 70f;
    public float CleanupCompetence { get; set; } = 50f;
    public float AlibiStability { get; set; } = 50f;
    public float ContradictionTolerance { get; set; } = 40f;
    public float MaskIntegrity { get; set; } = 70f;
    public float ShadowLeakage { get; set; } = 15f;
    public float EvidencePressure { get; set; } = 10f;
    public float ThreatPerception { get; set; } = 20f;
    public float AttachmentThreat { get; set; } = 0f;
    public float Fatigue { get; set; } = 20f;
    public float GroupPressure { get; set; } = 20f;
    public float CrowdContagion { get; set; } = 20f;
    public float CorneredState { get; set; } = 10f;
    public float EconomicThreat { get; set; } = 10f;
    public float StatusThreat { get; set; } = 10f;
    public float ScarcityPressure { get; set; } = 10f;
    public float PublicExposure { get; set; } = 10f;
    public float OpportunityForHarm { get; set; } = 10f;
}
