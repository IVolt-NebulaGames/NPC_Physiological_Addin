using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class GroupMembership
{
    public string GroupName { get; set; } = string.Empty;
    public GroupType GroupType { get; set; } = GroupType.Friendship;
    public string Role { get; set; } = string.Empty;
    public float Status { get; set; } = 50f;
    public float Dependency { get; set; } = 50f;
    public float Conformity { get; set; } = 50f;
    public float IdentityFusion { get; set; } = 45f;
    public float Loyalty { get; set; } = 55f;
    public float Secrecy { get; set; } = 20f;
    public float Grievance { get; set; } = 0f;
    public float ResourceDependence { get; set; } = 40f;
    public float NormRigidity { get; set; } = 45f;
}
