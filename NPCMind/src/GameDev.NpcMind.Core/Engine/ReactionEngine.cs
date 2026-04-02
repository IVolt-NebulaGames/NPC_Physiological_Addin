using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Engine;

public sealed class ReactionEngine
{
    public ReactionResult Resolve(NpcProfile npc, IntentionCandidate intention, NpcEvaluation evaluation, SceneContext scene, SocialSignalProfile actor, ExtremeBehaviorResult extreme)
    {
        var notes = new List<string>();
        var primary = ReactionType.GuardedCooperation;
        var disclosure = 20f;
        var aggression = 10f;
        var cooperation = 30f;
        var trustDelta = 0f;
        var suspicionDelta = 0f;
        var invokesGroup = false;
        var altersEvidence = false;
        var tone = intention.Tone;

        switch (intention.Intent)
        {
            case IntentType.Observe:
                primary = ReactionType.ColdAssessment;
                disclosure = 8f;
                cooperation = 20f;
                notes.Add("Keeps speaking minimal while reading the room.");
                break;

            case IntentType.Investigate:
                primary = evaluation.TrustTowardActor >= 55f ? ReactionType.GuardedCooperation : ReactionType.ColdAssessment;
                disclosure = 28f;
                cooperation = 42f;
                trustDelta += 2f;
                notes.Add("Offers questions or analytical fragments rather than comfort.");
                break;

            case IntentType.Comfort:
                primary = ReactionType.OpenWarmth;
                disclosure = 35f;
                cooperation = 60f;
                trustDelta += 6f;
                aggression = 2f;
                notes.Add("Prioritizes emotional stabilization over factual precision.");
                break;

            case IntentType.Deescalate:
                primary = ReactionType.SocialAppeal;
                disclosure = 24f;
                cooperation = 58f;
                trustDelta += 4f;
                notes.Add("Frames behavior around keeping the house, team, or family intact.");
                break;

            case IntentType.Accuse:
                primary = ReactionType.CounterAccuse;
                disclosure = 14f;
                cooperation = 10f;
                aggression = 48f + extreme.AggressionModifier;
                suspicionDelta += 14f;
                notes.Add("Turns threat outward to gain psychological control.");
                break;

            case IntentType.HideEvidence:
                primary = ReactionType.Deflect;
                disclosure = 6f;
                cooperation = 8f;
                aggression = 18f;
                suspicionDelta += 10f;
                altersEvidence = true;
                notes.Add("Edits the scene, timeline, or narrative before admitting vulnerability.");
                break;

            case IntentType.ControlNarrative:
                primary = ReactionType.ManipulativeCharm;
                disclosure = 18f;
                cooperation = 34f;
                trustDelta += 2f;
                suspicionDelta += 6f;
                notes.Add("Curates impressions to decide what becomes socially real.");
                break;

            case IntentType.ProtectTarget:
                primary = ReactionType.ProtectiveShielding;
                disclosure = 12f;
                cooperation = 25f;
                trustDelta -= 2f;
                suspicionDelta += 4f;
                notes.Add("Shields a person, even if that means partial falsehoods.");
                break;

            case IntentType.Manipulate:
                primary = ReactionType.ManipulativeCharm;
                disclosure = 10f;
                cooperation = 30f;
                trustDelta += 1f;
                suspicionDelta += 8f;
                notes.Add("Tests leverage through ambiguity, seduction, or reframing.");
                break;

            case IntentType.Confess:
                primary = ReactionType.VulnerableDisclosure;
                disclosure = 72f;
                cooperation = 74f;
                trustDelta += 8f;
                suspicionDelta -= 12f;
                aggression = 2f;
                notes.Add("Releases information from guilt, moral strain, or desire for absolution.");
                break;

            case IntentType.Flee:
                primary = ReactionType.Flight;
                disclosure = 4f;
                cooperation = 0f;
                aggression = 22f + extreme.AggressionModifier;
                suspicionDelta += 12f;
                notes.Add("Breaks contact rather than endure exposure.");
                break;

            case IntentType.Bargain:
                primary = ReactionType.Bargaining;
                disclosure = 22f;
                cooperation = 48f;
                trustDelta += 2f;
                notes.Add("Information is offered conditionally, never freely.");
                break;

            case IntentType.TestLoyalty:
                primary = ReactionType.SocialAppeal;
                disclosure = 18f;
                cooperation = 30f;
                invokesGroup = true;
                notes.Add("Frames the choice as proof of belonging.");
                break;

            case IntentType.Sabotage:
                primary = ReactionType.Deflect;
                disclosure = 2f;
                cooperation = 4f;
                aggression = 34f + extreme.AggressionModifier;
                suspicionDelta += 16f;
                altersEvidence = true;
                notes.Add("Indirect damage is preferred over openly owned aggression.");
                break;

            case IntentType.SeekAlliance:
                primary = ReactionType.GuardedCooperation;
                disclosure = 38f;
                cooperation = 62f;
                trustDelta += 6f;
                notes.Add("Approaches with conditional openness in search of coalition.");
                break;

            case IntentType.Confront:
                primary = evaluation.ComplianceTowardActor >= 55f ? ReactionType.DominantControl : ReactionType.Threat;
                disclosure = 16f;
                cooperation = 14f;
                aggression = 42f + extreme.AggressionModifier;
                suspicionDelta += 8f;
                notes.Add("Pushes for direct submission or explicit answer.");
                break;

            case IntentType.Gossip:
                primary = ReactionType.SocialAppeal;
                disclosure = 30f;
                cooperation = 36f;
                invokesGroup = true;
                suspicionDelta += 4f;
                notes.Add("Trades fragments of truth for social position.");
                break;

            case IntentType.Submit:
                primary = ReactionType.StrategicCompliance;
                disclosure = 20f;
                cooperation = 54f;
                aggression = 2f;
                trustDelta += 1f;
                notes.Add("Compliance is tactical, not necessarily sincere.");
                break;

            case IntentType.Command:
                primary = ReactionType.DominantControl;
                disclosure = 16f;
                cooperation = 18f;
                aggression = 28f;
                invokesGroup = true;
                notes.Add("Attempts to set procedure, seating, movement, or speaking rights.");
                break;

            case IntentType.Withdraw:
                primary = ReactionType.SilentWithdrawal;
                disclosure = 6f;
                cooperation = 10f;
                aggression = 4f;
                suspicionDelta += 2f;
                notes.Add("Silence becomes the last stable boundary.");
                break;

            case IntentType.Scapegoat:
                primary = ReactionType.CollectiveRally;
                disclosure = 14f;
                cooperation = 18f;
                aggression = 34f;
                suspicionDelta += 18f;
                invokesGroup = true;
                notes.Add("Redirects collective fear toward a plausible target.");
                break;

            case IntentType.Misdirect:
                primary = ReactionType.Deflect;
                disclosure = 12f;
                cooperation = 18f;
                suspicionDelta += 10f;
                notes.Add("Creates alternative story paths with enough truth to hold.");
                break;

            case IntentType.EnforceOrder:
                primary = ReactionType.RitualizedOrder;
                disclosure = 18f;
                cooperation = 34f;
                aggression = 12f;
                invokesGroup = true;
                notes.Add("Procedure and role boundaries are used as emotional stabilizers.");
                break;

            case IntentType.AppealToGroup:
                primary = ReactionType.CollectiveRally;
                disclosure = 26f;
                cooperation = 40f;
                invokesGroup = true;
                notes.Add("Seeks legitimacy from shared norms or identity instead of evidence.");
                break;
        }

        if (scene.IsPublic && intention.Intent is IntentType.Confess or IntentType.Comfort)
        {
            disclosure = Math.Max(0f, disclosure - 10f);
            notes.Add("Public visibility suppresses vulnerable disclosure.");
        }

        if (evaluation.StateBand >= StateBand.Disintegrating)
        {
            aggression = Math.Clamp(aggression + 6f + extreme.AggressionModifier, 0f, 100f);
            disclosure = Math.Clamp(disclosure - 4f, 0f, 100f);
            notes.Add("Disintegration reduces consistency and increases volatility.");
        }

        if (evaluation.TrustTowardActor >= 65f && intention.Intent is not IntentType.Accuse and not IntentType.Scapegoat)
        {
            cooperation = Math.Clamp(cooperation + 8f, 0f, 100f);
            disclosure = Math.Clamp(disclosure + 6f, 0f, 100f);
            notes.Add("Existing trust softens the defensive response.");
        }

        return new ReactionResult
        {
            Intention = intention.Intent,
            PrimaryReaction = primary,
            Tone = tone,
            TrustDelta = Math.Clamp(trustDelta, -100f, 100f),
            SuspicionDelta = Math.Clamp(suspicionDelta, -100f, 100f),
            Disclosure = Math.Clamp(disclosure, 0f, 100f),
            Aggression = Math.Clamp(aggression, 0f, 100f),
            Cooperation = Math.Clamp(cooperation, 0f, 100f),
            InvokesGroup = invokesGroup,
            AltersEvidence = altersEvidence,
            Notes = notes
        };
    }
}
