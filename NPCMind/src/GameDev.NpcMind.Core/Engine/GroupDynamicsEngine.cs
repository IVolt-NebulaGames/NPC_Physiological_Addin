using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class GroupDynamicsEngine
{
    public IReadOnlyList<string> Apply(NpcProfile npc, SceneContext scene)
    {
        var notes = new List<string>();
        var state = npc.State;

        var membershipPressure = npc.Groups.Count == 0
            ? 0f
            : npc.Groups.Average(group =>
                (group.Dependency * 0.25f) +
                (group.Conformity * 0.25f) +
                (group.IdentityFusion * 0.20f) +
                (group.Loyalty * 0.10f) +
                (group.Secrecy * 0.10f) +
                (group.NormRigidity * 0.10f));

        state.GroupPressure = Clamp((scene.GroupthinkPressure * 0.35f) + (scene.GroupTension * 0.20f) + (membershipPressure * 0.45f));
        state.CrowdContagion = Clamp((scene.CrowdFear * 0.35f) + (scene.CrowdAnger * 0.35f) + (scene.SocialDensity * 0.15f) + (membershipPressure * 0.15f));

        if (scene.IsPublic && scene.SocialDensity >= 60f)
        {
            state.MaskIntegrity = Clamp(state.MaskIntegrity + 6f);
            notes.Add("Public scene reinforces persona maintenance.");
        }

        if (scene.CrowdAnger >= 65f && npc.Traits[HumanTrait.Conformity] >= 60f)
        {
            npc.Psychology.ProjectionTendency = Clamp(npc.Psychology.ProjectionTendency + 5f);
            notes.Add("Angry crowd makes projection and scapegoating easier.");
        }

        if (membershipPressure >= 70f)
        {
            npc.State.SecrecyLoad = Clamp(npc.State.SecrecyLoad + 6f);
            notes.Add("Dense group loyalties increase concealment pressure.");
        }

        return notes;
    }

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);
}
