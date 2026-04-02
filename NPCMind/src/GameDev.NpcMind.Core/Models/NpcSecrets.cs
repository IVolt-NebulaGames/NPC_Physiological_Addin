namespace GameDev.NpcMind.Core.Models;

public sealed class NpcSecrets
{
    public string NonMurderSecret { get; set; } = string.Empty;
    public string CrimeAdjacentSecret { get; set; } = string.Empty;
    public float SecretShame { get; set; } = 30f;
    public float SecretExposureRisk { get; set; } = 20f;
}
