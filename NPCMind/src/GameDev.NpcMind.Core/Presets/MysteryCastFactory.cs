using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Generation;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Presets;

public static class MysteryCastFactory
{
    public static IReadOnlyList<NpcProfile> CreateClosedCircleEstateCast(Random? random = null)
    {
        var factory = new PopulationFactory(random);
        var cast = new List<NpcProfile>
        {
            CreateElspeth(factory),
            CreateRourke(factory),
            CreateHelena(factory),
            CreateAdrian(factory),
            CreateJulian(factory),
            CreateTomas(factory),
            CreateSimon(factory),
            CreateLena(factory),
            CreateRowan(factory),
            CreateIris(factory),
            CreateMarcus(factory),
            CreateCeleste(factory)
        };

        ConfigureRelationships(cast);
        ConfigureMemories(cast);
        return cast;
    }

    private static NpcProfile CreateElspeth(PopulationFactory factory)
        => factory.Generate("Elspeth Vane", "Housekeeper", 58, PopulationPriorPresets.EstateHousekeeper(), npc =>
        {
            npc.Pronouns = "she/her";
            npc.Culture = "Old estate household";
            SetStack(npc, CognitiveFunction.Fe, CognitiveFunction.Si, CognitiveFunction.Ti, CognitiveFunction.Ne, attitude: 42);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Caregiver;
            npc.Psychology.Archetypes.Wound = WoundArchetype.InvisibleServant;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Judge;
            npc.Psychology.PersonaStrength = 88;
            npc.Psychology.ShadowPressure = 46;
            npc.Psychology.SelfIntegration = 61;
            npc.Psychology.ProjectionTendency = 38;
            npc.Psychology.EnantiodromiaRisk = 58;
            npc.State.ControlNeed = 79;
            npc.State.DeceptionSkill = 72;
            npc.State.GuiltSensitivity = 81;
            npc.State.DetailObservation = 88;
            npc.State.TimelineDiscipline = 86;
            npc.State.HarmThreshold = 84;
            npc.Traits[HumanTrait.Duty] = 90;
            npc.Traits[HumanTrait.Loyalty] = 82;
            npc.Traits[HumanTrait.Manipulativeness] = 58;
            npc.Motives[MotiveType.Protection] = 84;
            npc.Motives[MotiveType.Belonging] = 76;
            npc.Motives[MotiveType.Status] = 51;
            npc.Motives[MotiveType.Truth] = 49;
            npc.Secrets.NonMurderSecret = "Altered the household logbook to hide a guest being out of bed during the crucial window.";
            npc.Secrets.CrimeAdjacentSecret = "Knows which corridor servant keys went missing and who likely used them.";
            npc.Secrets.SecretShame = 54;
            npc.Secrets.SecretExposureRisk = 72;
            npc.CrackCondition = "A timeline contradiction that proves her silence is harming an innocent person.";
            npc.Notes = "Graceful and indispensable. Experiences disorder as moral failure.";
            npc.Groups.AddRange(new[]
            {
                Group("Vale Estate Staff", GroupType.EstateHousehold, "Senior Housekeeper", status: 92, dependency: 78, conformity: 72, loyalty: 88, secrecy: 64, normRigidity: 84),
                Group("Servants Hall", GroupType.ServantsHall, "Informal matriarch", status: 86, dependency: 72, conformity: 68, loyalty: 80, secrecy: 58, normRigidity: 76)
            });
        });

    private static NpcProfile CreateRourke(PopulationFactory factory)
        => factory.Generate("Rourke Devlin", "Security Chief", 44, PopulationPriorPresets.SecurityChief(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Professional security";
            SetStack(npc, CognitiveFunction.Te, CognitiveFunction.Se, CognitiveFunction.Ni, CognitiveFunction.Fi, attitude: 58);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Warrior;
            npc.Psychology.Archetypes.Wound = WoundArchetype.FailedGuardian;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Berserker;
            npc.Psychology.PersonaStrength = 74;
            npc.Psychology.ShadowPressure = 63;
            npc.Psychology.SelfIntegration = 42;
            npc.State.ControlNeed = 88;
            npc.State.DeceptionSkill = 58;
            npc.State.DetailObservation = 71;
            npc.State.CleanupCompetence = 84;
            npc.State.HarmThreshold = 41;
            npc.Traits[HumanTrait.Dominance] = 84;
            npc.Traits[HumanTrait.Discipline] = 88;
            npc.Traits[HumanTrait.Aggression] = 64;
            npc.Traits[HumanTrait.Empathy] = 36;
            npc.Motives[MotiveType.Security] = 90;
            npc.Motives[MotiveType.Control] = 82;
            npc.Motives[MotiveType.Protection] = 70;
            npc.Secrets.NonMurderSecret = "Deleted a camera segment showing him meeting a staff member he had been blackmailing.";
            npc.Secrets.CrimeAdjacentSecret = "Knows the estate blind spots well enough to reconstruct a hidden route.";
            npc.Secrets.SecretShame = 39;
            npc.Secrets.SecretExposureRisk = 78;
            npc.CrackCondition = "Chain-of-custody proof that his containment behavior enabled the crime.";
            npc.Notes = "Trusts systems more than people and becomes coercive when control slips.";
            npc.Groups.AddRange(new[]
            {
                Group("Estate Security", GroupType.SecurityDetail, "Chief", status: 90, dependency: 70, conformity: 84, loyalty: 76, secrecy: 72, normRigidity: 86),
                Group("Former Unit", GroupType.Profession, "Veteran", status: 56, dependency: 38, conformity: 68, loyalty: 64, secrecy: 26, normRigidity: 72)
            });
        });

    private static NpcProfile CreateHelena(PopulationFactory factory)
        => factory.Generate("Helena Vale", "Widow", 54, PopulationPriorPresets.OldMoneyMatriarch(), npc =>
        {
            npc.Pronouns = "she/her";
            npc.Culture = "Old-money family politics";
            SetStack(npc, CognitiveFunction.Fe, CognitiveFunction.Ni, CognitiveFunction.Te, CognitiveFunction.Si, attitude: 48);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Parent;
            npc.Psychology.Archetypes.Wound = WoundArchetype.BetrayedChild;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.ShadowQueen;
            npc.Psychology.PersonaStrength = 92;
            npc.Psychology.ShadowPressure = 57;
            npc.Psychology.SelfIntegration = 54;
            npc.Psychology.ProjectionTendency = 42;
            npc.State.ControlNeed = 82;
            npc.State.DeceptionSkill = 84;
            npc.State.GuiltSensitivity = 66;
            npc.State.HarmThreshold = 76;
            npc.Traits[HumanTrait.Charisma] = 86;
            npc.Traits[HumanTrait.StatusSensitivity] = 92;
            npc.Traits[HumanTrait.Manipulativeness] = 82;
            npc.Motives[MotiveType.Status] = 88;
            npc.Motives[MotiveType.Belonging] = 74;
            npc.Motives[MotiveType.Control] = 82;
            npc.Motives[MotiveType.Protection] = 70;
            npc.Secrets.NonMurderSecret = "Has been steering inheritance alliances and suppressing scandal for years.";
            npc.Secrets.CrimeAdjacentSecret = "Knows more about the victim's enemies and debts than she admits.";
            npc.Secrets.SecretShame = 66;
            npc.Secrets.SecretExposureRisk = 80;
            npc.CrackCondition = "Proof that the family image she protects is already irretrievable.";
            npc.Notes = "Does not think of herself as manipulative; she thinks she preserves the myth that keeps the house alive.";
            npc.Groups.AddRange(new[]
            {
                Group("Vale Family", GroupType.Family, "Matriarch", status: 95, dependency: 74, conformity: 82, loyalty: 86, secrecy: 78, normRigidity: 84),
                Group("County Society", GroupType.Class, "Patron", status: 88, dependency: 58, conformity: 72, loyalty: 52, secrecy: 34, normRigidity: 66)
            });
        });

    private static NpcProfile CreateAdrian(PopulationFactory factory)
        => factory.Generate("Dr. Adrian Quill", "Family Physician", 49, PopulationPriorPresets.PhysicianScholar(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Professional medicine and private academia";
            SetStack(npc, CognitiveFunction.Ni, CognitiveFunction.Te, CognitiveFunction.Fi, CognitiveFunction.Se, attitude: -18);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Sage;
            npc.Psychology.Archetypes.Wound = WoundArchetype.DetachedChild;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.GodComplex;
            npc.Psychology.PersonaStrength = 71;
            npc.Psychology.ShadowPressure = 68;
            npc.Psychology.SelfIntegration = 47;
            npc.State.ControlNeed = 73;
            npc.State.DeceptionSkill = 69;
            npc.State.DetailObservation = 74;
            npc.State.PatternBias = 82;
            npc.State.HarmThreshold = 52;
            npc.Traits[HumanTrait.Rationality] = 92;
            npc.Traits[HumanTrait.Empathy] = 34;
            npc.Traits[HumanTrait.Manipulativeness] = 62;
            npc.Motives[MotiveType.Truth] = 74;
            npc.Motives[MotiveType.Control] = 74;
            npc.Motives[MotiveType.Meaning] = 72;
            npc.Secrets.NonMurderSecret = "Altered prescription records to hide the victim's true cognitive decline.";
            npc.Secrets.CrimeAdjacentSecret = "Understands which substances or routines would have made the victim especially vulnerable.";
            npc.Secrets.SecretShame = 31;
            npc.Secrets.SecretExposureRisk = 84;
            npc.CrackCondition = "A precise discrepancy in dosage, charting, or timing that he cannot analytically reframe.";
            npc.Notes = "Brilliant, calm, and always half a step outside ordinary morality.";
            npc.Groups.AddRange(new[]
            {
                Group("Medical Board", GroupType.Profession, "Consultant", status: 82, dependency: 48, conformity: 66, loyalty: 40, secrecy: 20, normRigidity: 72),
                Group("Vale Inner Circle", GroupType.Family, "Trusted physician", status: 76, dependency: 52, conformity: 48, loyalty: 44, secrecy: 70, normRigidity: 54)
            });
        });

    private static NpcProfile CreateJulian(PopulationFactory factory)
        => factory.Generate("Julian Vale", "Heir", 29, PopulationPriorPresets.HeirBonVivant(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Wealth without discipline";
            SetStack(npc, CognitiveFunction.Ne, CognitiveFunction.Fi, CognitiveFunction.Te, CognitiveFunction.Si, attitude: 62);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Trickster;
            npc.Psychology.Archetypes.Wound = WoundArchetype.UnworthyHeir;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Trickster;
            npc.Psychology.PersonaStrength = 76;
            npc.Psychology.ShadowPressure = 61;
            npc.Psychology.SelfIntegration = 38;
            npc.State.ControlNeed = 34;
            npc.State.DeceptionSkill = 81;
            npc.State.GuiltSensitivity = 58;
            npc.State.HarmThreshold = 64;
            npc.Traits[HumanTrait.Charisma] = 90;
            npc.Traits[HumanTrait.Impulsivity] = 78;
            npc.Traits[HumanTrait.Discipline] = 22;
            npc.Traits[HumanTrait.Manipulativeness] = 78;
            npc.Motives[MotiveType.Freedom] = 88;
            npc.Motives[MotiveType.Recognition] = 82;
            npc.Motives[MotiveType.Status] = 74;
            npc.Motives[MotiveType.Love] = 66;
            npc.Secrets.NonMurderSecret = "Forged a signature and is buried in debt tied to speculative losses.";
            npc.Secrets.CrimeAdjacentSecret = "Lied about where he was during the key hour because he was meeting someone he feared the family would expose.";
            npc.Secrets.SecretShame = 58;
            npc.Secrets.SecretExposureRisk = 82;
            npc.CrackCondition = "Collapse of all remaining escape routes or loss of his final loyal confidant.";
            npc.Notes = "Emotionally sincere in the moment, but not stable across moments.";
            npc.Groups.AddRange(new[]
            {
                Group("Vale Family", GroupType.Family, "Heir apparent", status: 94, dependency: 90, conformity: 42, loyalty: 56, secrecy: 58, normRigidity: 30),
                Group("Night Set", GroupType.Friendship, "Bon vivant", status: 72, dependency: 44, conformity: 26, loyalty: 40, secrecy: 34, normRigidity: 18)
            });
        });

    private static NpcProfile CreateTomas(PopulationFactory factory)
        => factory.Generate("Tomas Reed", "Groundskeeper", 37, PopulationPriorPresets.GroundskeeperProtector(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Working land, private loyalties";
            SetStack(npc, CognitiveFunction.Fi, CognitiveFunction.Se, CognitiveFunction.Ni, CognitiveFunction.Te, attitude: -34);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Outsider;
            npc.Psychology.Archetypes.Wound = WoundArchetype.Orphan;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Avenger;
            npc.Psychology.PersonaStrength = 43;
            npc.Psychology.ShadowPressure = 71;
            npc.Psychology.SelfIntegration = 52;
            npc.State.ControlNeed = 41;
            npc.State.DeceptionSkill = 28;
            npc.State.GuiltSensitivity = 88;
            npc.State.DetailObservation = 82;
            npc.State.HarmThreshold = 38;
            npc.Traits[HumanTrait.Loyalty] = 92;
            npc.Traits[HumanTrait.Empathy] = 52;
            npc.Traits[HumanTrait.Aggression] = 68;
            npc.Traits[HumanTrait.Warmth] = 38;
            npc.Motives[MotiveType.Protection] = 90;
            npc.Motives[MotiveType.Survival] = 76;
            npc.Motives[MotiveType.Love] = 64;
            npc.Secrets.NonMurderSecret = "Found and hid an object near the lake because it implicated someone he protects.";
            npc.Secrets.CrimeAdjacentSecret = "Saw movement on the grounds earlier than he admitted and assumed it was ordered by the household.";
            npc.Secrets.SecretShame = 46;
            npc.Secrets.SecretExposureRisk = 70;
            npc.CrackCondition = "Credible protection offered to the innocent person he is shielding.";
            npc.Notes = "Private, sensory-grounded, and far more dangerous when protecting someone than when threatened himself.";
            npc.Groups.AddRange(new[]
            {
                Group("Ground Staff", GroupType.Staff, "Lead groundskeeper", status: 66, dependency: 62, conformity: 54, loyalty: 82, secrecy: 42, normRigidity: 58),
                Group("Village Kin Network", GroupType.Neighborhood, "Distant cousin web", status: 40, dependency: 50, conformity: 52, loyalty: 74, secrecy: 20, normRigidity: 44)
            });
        });

    private static NpcProfile CreateSimon(PopulationFactory factory)
        => factory.Generate("Simon Crest", "Butler-Archivist", 61, PopulationPriorPresets.ArchivistButler(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Ceremony, record-keeping, and discreet service";
            SetStack(npc, CognitiveFunction.Si, CognitiveFunction.Ti, CognitiveFunction.Fe, CognitiveFunction.Ne, attitude: -48);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Scribe;
            npc.Psychology.Archetypes.Wound = WoundArchetype.InvisibleServant;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.ResentfulServant;
            npc.Psychology.PersonaStrength = 83;
            npc.Psychology.ShadowPressure = 49;
            npc.Psychology.SelfIntegration = 58;
            npc.State.ControlNeed = 87;
            npc.State.DeceptionSkill = 63;
            npc.State.GuiltSensitivity = 72;
            npc.State.DetailObservation = 86;
            npc.State.TimelineDiscipline = 94;
            npc.State.HarmThreshold = 82;
            npc.Traits[HumanTrait.Discipline] = 94;
            npc.Traits[HumanTrait.MemoryFidelity] = 92;
            npc.Traits[HumanTrait.Warmth] = 28;
            npc.Traits[HumanTrait.Manipulativeness] = 44;
            npc.Motives[MotiveType.Security] = 74;
            npc.Motives[MotiveType.Truth] = 62;
            npc.Motives[MotiveType.Status] = 40;
            npc.Secrets.NonMurderSecret = "Destroyed an old letter that would have reframed the family history.";
            npc.Secrets.CrimeAdjacentSecret = "Can account for more of the house's movement than he publicly admits.";
            npc.Secrets.SecretShame = 72;
            npc.Secrets.SecretExposureRisk = 64;
            npc.CrackCondition = "A contradiction between two records he personally maintained.";
            npc.Notes = "Knows every bottle, letter, and seating plan, and resents chaos because chaos erases labor.";
            npc.Groups.AddRange(new[]
            {
                Group("Vale Estate Staff", GroupType.EstateHousehold, "Butler", status: 94, dependency: 82, conformity: 86, loyalty: 84, secrecy: 76, normRigidity: 92),
                Group("House Archives", GroupType.Academic, "Informal archivist", status: 72, dependency: 34, conformity: 64, loyalty: 54, secrecy: 42, normRigidity: 88)
            });
        });

    private static NpcProfile CreateLena(PopulationFactory factory)
        => factory.Generate("Lena Moreau", "Investigative Journalist", 33, PopulationPriorPresets.JournalistOutsider(), npc =>
        {
            npc.Pronouns = "she/her";
            npc.Culture = "Urban press and outsider suspicion";
            SetStack(npc, CognitiveFunction.Ne, CognitiveFunction.Ti, CognitiveFunction.Fe, CognitiveFunction.Si, attitude: 54);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Explorer;
            npc.Psychology.Archetypes.Wound = WoundArchetype.UnbelievedObserver;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Voyeur;
            npc.Psychology.PersonaStrength = 68;
            npc.Psychology.ShadowPressure = 55;
            npc.Psychology.SelfIntegration = 45;
            npc.State.ControlNeed = 36;
            npc.State.DeceptionSkill = 74;
            npc.State.GuiltSensitivity = 44;
            npc.State.DetailObservation = 78;
            npc.State.PatternBias = 76;
            npc.State.HarmThreshold = 79;
            npc.Traits[HumanTrait.Curiosity] = 94;
            npc.Traits[HumanTrait.Suspicion] = 80;
            npc.Traits[HumanTrait.Charisma] = 72;
            npc.Traits[HumanTrait.Manipulativeness] = 58;
            npc.Motives[MotiveType.Truth] = 90;
            npc.Motives[MotiveType.Recognition] = 68;
            npc.Motives[MotiveType.Curiosity] = 96;
            npc.Secrets.NonMurderSecret = "Arrived before she was formally invited and hid recordings on the estate grounds.";
            npc.Secrets.CrimeAdjacentSecret = "Has a recording that implicates one suspect, but context may invert its meaning.";
            npc.Secrets.SecretShame = 42;
            npc.Secrets.SecretExposureRisk = 78;
            npc.CrackCondition = "Clear proof that her pursuit of truth endangered someone innocent.";
            npc.Notes = "Hates official stories and will provoke reactions to watch what breaks.";
            npc.Groups.AddRange(new[]
            {
                Group("Press Guild", GroupType.Profession, "Reporter", status: 66, dependency: 42, conformity: 24, loyalty: 36, secrecy: 18, normRigidity: 20),
                Group("Outsider Guests", GroupType.Friendship, "Uninvited intelligence source", status: 34, dependency: 22, conformity: 18, loyalty: 20, secrecy: 52, normRigidity: 14)
            });
        });

    private static NpcProfile CreateRowan(PopulationFactory factory)
        => factory.Generate("Father Rowan Ash", "Chaplain and Counselor", 46, PopulationPriorPresets.ChaplainCounselor(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Pastoral moral seriousness";
            SetStack(npc, CognitiveFunction.Fi, CognitiveFunction.Ni, CognitiveFunction.Te, CognitiveFunction.Se, attitude: -26);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Priest;
            npc.Psychology.Archetypes.Wound = WoundArchetype.FailedShepherd;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.MartyrJudge;
            npc.Psychology.PersonaStrength = 79;
            npc.Psychology.ShadowPressure = 52;
            npc.Psychology.SelfIntegration = 69;
            npc.State.ControlNeed = 47;
            npc.State.DeceptionSkill = 41;
            npc.State.GuiltSensitivity = 91;
            npc.State.HarmThreshold = 89;
            npc.Traits[HumanTrait.Compassion] = 92;
            npc.Traits[HumanTrait.Warmth] = 80;
            npc.Traits[HumanTrait.Traditionalism] = 74;
            npc.Traits[HumanTrait.Aggression] = 14;
            npc.Motives[MotiveType.Meaning] = 94;
            npc.Motives[MotiveType.Protection] = 76;
            npc.Motives[MotiveType.Justice] = 68;
            npc.Secrets.NonMurderSecret = "Knows a confession connected to the victim and believes revealing it may destroy a life.";
            npc.Secrets.CrimeAdjacentSecret = "Has considered making a false confession to end the moral corrosion spreading through the house.";
            npc.Secrets.SecretShame = 78;
            npc.Secrets.SecretExposureRisk = 66;
            npc.CrackCondition = "Proof that silence now serves evil rather than mercy.";
            npc.Notes = "Compassionate, deeply serious, and capable of moral cruelty when he believes he protects souls.";
            npc.Groups.AddRange(new[]
            {
                Group("Parish Network", GroupType.Faith, "Chaplain", status: 78, dependency: 46, conformity: 70, loyalty: 72, secrecy: 24, normRigidity: 66),
                Group("Vale Circle", GroupType.Family, "Trusted counselor", status: 62, dependency: 36, conformity: 44, loyalty: 58, secrecy: 62, normRigidity: 46)
            });
        });

    private static NpcProfile CreateIris(PopulationFactory factory)
        => factory.Generate("Iris Vale", "Painter", 26, PopulationPriorPresets.ArtistDaughter(), npc =>
        {
            npc.Pronouns = "she/her";
            npc.Culture = "Privileged but emotionally starved artistry";
            SetStack(npc, CognitiveFunction.Se, CognitiveFunction.Fi, CognitiveFunction.Te, CognitiveFunction.Ni, attitude: -8);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Artist;
            npc.Psychology.Archetypes.Wound = WoundArchetype.NeglectedChild;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Saboteur;
            npc.Psychology.PersonaStrength = 57;
            npc.Psychology.ShadowPressure = 66;
            npc.Psychology.SelfIntegration = 44;
            npc.State.ControlNeed = 29;
            npc.State.DeceptionSkill = 51;
            npc.State.GuiltSensitivity = 73;
            npc.State.DetailObservation = 90;
            npc.State.HarmThreshold = 46;
            npc.Traits[HumanTrait.Creativity] = 96;
            npc.Traits[HumanTrait.Impulsivity] = 80;
            npc.Traits[HumanTrait.Jealousy] = 60;
            npc.Traits[HumanTrait.Warmth] = 56;
            npc.Motives[MotiveType.Love] = 84;
            npc.Motives[MotiveType.Freedom] = 78;
            npc.Motives[MotiveType.Meaning] = 72;
            npc.Secrets.NonMurderSecret = "Saw the body earlier than she admits and hid a blood-marked cloth to protect a lover.";
            npc.Secrets.CrimeAdjacentSecret = "Believes her father emotionally murdered parts of the family long before anyone died.";
            npc.Secrets.SecretShame = 64;
            npc.Secrets.SecretExposureRisk = 74;
            npc.CrackCondition = "Authentic empathy that does not shame her for what she feels.";
            npc.Notes = "Reads bodies, gestures, light, and tension better than arguments.";
            npc.Groups.AddRange(new[]
            {
                Group("Vale Family", GroupType.Family, "Daughter", status: 82, dependency: 74, conformity: 28, loyalty: 58, secrecy: 50, normRigidity: 26),
                Group("Artists Circle", GroupType.Creative, "Painter", status: 54, dependency: 28, conformity: 18, loyalty: 30, secrecy: 22, normRigidity: 12)
            });
        });

    private static NpcProfile CreateMarcus(PopulationFactory factory)
        => factory.Generate("Marcus Flint", "Estate Attorney", 51, PopulationPriorPresets.EstateAttorney(), npc =>
        {
            npc.Pronouns = "he/him";
            npc.Culture = "Law, hierarchy, and sanctioned leverage";
            SetStack(npc, CognitiveFunction.Te, CognitiveFunction.Si, CognitiveFunction.Ne, CognitiveFunction.Fi, attitude: 36);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Ruler;
            npc.Psychology.Archetypes.Wound = WoundArchetype.HumiliatedCompetitor;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.Executioner;
            npc.Psychology.PersonaStrength = 86;
            npc.Psychology.ShadowPressure = 60;
            npc.Psychology.SelfIntegration = 46;
            npc.State.ControlNeed = 93;
            npc.State.DeceptionSkill = 77;
            npc.State.GuiltSensitivity = 35;
            npc.State.TimelineDiscipline = 74;
            npc.State.HarmThreshold = 70;
            npc.Traits[HumanTrait.Rationality] = 84;
            npc.Traits[HumanTrait.NeedForControl] = 92;
            npc.Traits[HumanTrait.StatusSensitivity] = 82;
            npc.Traits[HumanTrait.Empathy] = 28;
            npc.Motives[MotiveType.Status] = 84;
            npc.Motives[MotiveType.Control] = 86;
            npc.Motives[MotiveType.Security] = 74;
            npc.Secrets.NonMurderSecret = "Concealed a codicil to the will and destroyed a financial memo.";
            npc.Secrets.CrimeAdjacentSecret = "Could legally steer the aftermath to incriminate almost anyone with enough paper.";
            npc.Secrets.SecretShame = 34;
            npc.Secrets.SecretExposureRisk = 86;
            npc.CrackCondition = "A documentary breach that he cannot proceduralize away.";
            npc.Notes = "Believes order exists to be weaponized by the competent.";
            npc.Groups.AddRange(new[]
            {
                Group("Legal Firm", GroupType.Profession, "Partner", status: 88, dependency: 48, conformity: 68, loyalty: 42, secrecy: 34, normRigidity: 74),
                Group("Vale Estate Advisors", GroupType.Class, "Attorney", status: 84, dependency: 62, conformity: 72, loyalty: 50, secrecy: 72, normRigidity: 70)
            });
        });

    private static NpcProfile CreateCeleste(PopulationFactory factory)
        => factory.Generate("Celeste Morren", "Occult Scholar", 41, PopulationPriorPresets.OccultScholar(), npc =>
        {
            npc.Pronouns = "she/her";
            npc.Culture = "Esoteric scholarship and salon mysticism";
            SetStack(npc, CognitiveFunction.Ni, CognitiveFunction.Fe, CognitiveFunction.Ti, CognitiveFunction.Se, attitude: -2);
            npc.Psychology.Archetypes.Persona = PersonaArchetype.Oracle;
            npc.Psychology.Archetypes.Wound = WoundArchetype.UnbelievedVisionary;
            npc.Psychology.Archetypes.Crisis = CrisisArchetype.TricksterMystic;
            npc.Psychology.PersonaStrength = 73;
            npc.Psychology.ShadowPressure = 54;
            npc.Psychology.SelfIntegration = 50;
            npc.State.ControlNeed = 40;
            npc.State.DeceptionSkill = 68;
            npc.State.GuiltSensitivity = 57;
            npc.State.PatternBias = 94;
            npc.State.HarmThreshold = 78;
            npc.Traits[HumanTrait.Superstition] = 90;
            npc.Traits[HumanTrait.Charisma] = 74;
            npc.Traits[HumanTrait.Manipulativeness] = 60;
            npc.Traits[HumanTrait.Creativity] = 82;
            npc.Motives[MotiveType.Meaning] = 92;
            npc.Motives[MotiveType.Curiosity] = 78;
            npc.Motives[MotiveType.Status] = 58;
            npc.Secrets.NonMurderSecret = "Staged one supernatural sign to keep people from discovering a mundane clue too early.";
            npc.Secrets.CrimeAdjacentSecret = "Realized before others that multiple people in the house were already staging reality.";
            npc.Secrets.SecretShame = 48;
            npc.Secrets.SecretExposureRisk = 62;
            npc.CrackCondition = "Material timeline evidence that strips away her interpretive frame.";
            npc.Notes = "Sees meaning quickly and sometimes mistakes meaning for causality.";
            npc.Groups.AddRange(new[]
            {
                Group("Occult Salon", GroupType.Academic, "Guest lecturer", status: 68, dependency: 34, conformity: 20, loyalty: 26, secrecy: 40, normRigidity: 18),
                Group("Vale Guests", GroupType.Friendship, "Family friend", status: 56, dependency: 20, conformity: 24, loyalty: 36, secrecy: 30, normRigidity: 22)
            });
        });

    private static void ConfigureRelationships(List<NpcProfile> cast)
    {
        Link(cast, "Elspeth Vane", "Helena Vale", trust: 86, respect: 84, loyalty: 88, attachment: 58, resentment: 12, sharedSecrets: 44);
        Link(cast, "Helena Vale", "Elspeth Vane", trust: 78, respect: 76, loyalty: 70, attachment: 42, resentment: 8, sharedSecrets: 44);

        Link(cast, "Rourke Devlin", "Julian Vale", trust: 18, respect: 32, loyalty: 10, attachment: 0, resentment: 48, leverage: 78, fear: 18, suspicion: 56);
        Link(cast, "Julian Vale", "Rourke Devlin", trust: 8, respect: 24, loyalty: 2, attachment: 0, resentment: 58, leverage: 16, fear: 72, suspicion: 68);

        Link(cast, "Marcus Flint", "Dr. Adrian Quill", trust: 46, respect: 74, loyalty: 28, attachment: 0, resentment: 10, sharedSecrets: 66, leverage: 42);
        Link(cast, "Dr. Adrian Quill", "Marcus Flint", trust: 40, respect: 68, loyalty: 18, attachment: 0, resentment: 18, sharedSecrets: 66, leverage: 36);

        Link(cast, "Father Rowan Ash", "Iris Vale", trust: 72, respect: 66, loyalty: 58, attachment: 34, resentment: 0, sharedSecrets: 58);
        Link(cast, "Iris Vale", "Father Rowan Ash", trust: 76, respect: 64, loyalty: 44, attachment: 32, resentment: 4, sharedSecrets: 58);

        Link(cast, "Lena Moreau", "Celeste Morren", trust: 22, respect: 36, loyalty: 0, attachment: 0, resentment: 18, suspicion: 68);
        Link(cast, "Celeste Morren", "Lena Moreau", trust: 18, respect: 32, loyalty: 0, attachment: 0, resentment: 14, suspicion: 72);

        Link(cast, "Simon Crest", "Helena Vale", trust: 64, respect: 80, loyalty: 70, attachment: 26, resentment: 16, sharedSecrets: 40);
        Link(cast, "Helena Vale", "Simon Crest", trust: 70, respect: 82, loyalty: 56, attachment: 16, resentment: 6, sharedSecrets: 40);

        Link(cast, "Tomas Reed", "Rourke Devlin", trust: 14, respect: 28, loyalty: 0, attachment: 0, resentment: 34, suspicion: 74);
        Link(cast, "Rourke Devlin", "Tomas Reed", trust: 24, respect: 36, loyalty: 6, attachment: 0, resentment: 20, suspicion: 48);

        Link(cast, "Helena Vale", "Julian Vale", trust: 42, respect: 48, loyalty: 74, attachment: 56, resentment: 26, suspicion: 58);
        Link(cast, "Julian Vale", "Helena Vale", trust: 34, respect: 38, loyalty: 44, attachment: 36, resentment: 42, suspicion: 40);

        Link(cast, "Iris Vale", "Julian Vale", trust: 48, respect: 22, loyalty: 42, attachment: 28, resentment: 26, suspicion: 18);
        Link(cast, "Julian Vale", "Iris Vale", trust: 44, respect: 26, loyalty: 36, attachment: 24, resentment: 18, suspicion: 16);
    }

    private static void ConfigureMemories(List<NpcProfile> cast)
    {
        AddMemory(cast, "Elspeth Vane", "Saw Helena steady herself after an argument in the south corridor.", "The lady of the house is carrying more than grief.", "I only heard raised voices and then silence.", 68, 18, 76, "Helena Vale", "corridor", "argument");
        AddMemory(cast, "Rourke Devlin", "Found a blind camera angle near the conservatory weeks before the death.", "Every house has a weakness and every weakness invites betrayal.", "There are gaps in the coverage that concern me.", 58, 10, 82, "camera", "security");
        AddMemory(cast, "Helena Vale", "Watched Julian leave dinner early and return smelling of lake water once before.", "My son only becomes furtive when shame has him by the throat.", "Julian has been unwell and erratic lately.", 72, 22, 66, "Julian Vale", "lake", "shame");
        AddMemory(cast, "Dr. Adrian Quill", "Noted the victim's medication interactions days before the murder.", "The body often announces its collapse long before the mind accepts it.", "The victim's health was complicated, though not yet catastrophic.", 64, 14, 88, "medicine", "victim");
        AddMemory(cast, "Julian Vale", "Signed his father's name on a debt document after midnight.", "I crossed a line because there was no other way to breathe.", "I have made poor financial choices, nothing criminal beyond embarrassment.", 84, 26, 58, "debt", "forgery");
        AddMemory(cast, "Tomas Reed", "Saw Rourke near the lake path on a night he should not have been there.", "Authority always says it has a reason, and often the reason is power.", "I thought I saw movement by the water, maybe a trick of the light.", 80, 20, 72, "Rourke Devlin", "lake", "grounds");
        AddMemory(cast, "Simon Crest", "Burned one family letter after reading its implications.", "Some truths do not cleanse a house; they poison it.", "Certain papers were too damaged to preserve.", 86, 24, 70, "letter", "archive", "family");
        AddMemory(cast, "Lena Moreau", "Recorded Celeste rehearsing a ritual gesture near the chapel.", "Anyone staging mystery is either hiding truth or trying to force it out.", "Celeste was doing something theatrical where no one should have been.", 76, 30, 64, "Celeste Morren", "ritual", "recording");
        AddMemory(cast, "Father Rowan Ash", "Received a confession that touched the victim but not the killing itself.", "Mercy without truth can become its own cruelty.", "Someone close to the victim asked for absolution without full honesty.", 88, 18, 74, "confession", "victim", "mercy");
        AddMemory(cast, "Iris Vale", "Saw blood on cloth before anyone announced the body.", "Everyone in this house paints over what they cannot bear.", "I only noticed a stain later, after the shouting began.", 82, 34, 60, "blood", "cloth", "body");
        AddMemory(cast, "Marcus Flint", "Reviewed a codicil that would upend succession expectations.", "Law is the art of making conflict look orderly.", "Estate papers are under review; nothing final has changed.", 74, 16, 84, "will", "inheritance", "codicil");
        AddMemory(cast, "Celeste Morren", "Noticed multiple family members staging posture and grief for one another.", "This house curates itself before it speaks.", "The atmosphere felt rehearsed even before the death was public.", 70, 28, 62, "performance", "grief", "family");
    }

    private static void SetStack(NpcProfile npc, CognitiveFunction dominant, CognitiveFunction auxiliary, CognitiveFunction tertiary, CognitiveFunction inferior, int attitude)
    {
        npc.Psychology.AttitudeIndex = attitude;
        npc.Psychology.FunctionStack.Dominant = dominant;
        npc.Psychology.FunctionStack.Auxiliary = auxiliary;
        npc.Psychology.FunctionStack.Tertiary = tertiary;
        npc.Psychology.FunctionStack.Inferior = inferior;
    }

    private static GroupMembership Group(string name, GroupType type, string role, float status, float dependency, float conformity, float loyalty, float secrecy, float normRigidity)
        => new()
        {
            GroupName = name,
            GroupType = type,
            Role = role,
            Status = status,
            Dependency = dependency,
            Conformity = conformity,
            Loyalty = loyalty,
            Secrecy = secrecy,
            NormRigidity = normRigidity,
            IdentityFusion = (loyalty + dependency) / 2f,
            ResourceDependence = dependency,
            Grievance = 0f
        };

    private static void Link(List<NpcProfile> cast, string sourceName, string targetName, float trust, float respect, float loyalty, float attachment, float resentment = 0f, float sharedSecrets = 0f, float leverage = 0f, float fear = 0f, float suspicion = 0f)
    {
        var source = cast.Single(npc => npc.Name == sourceName);
        var target = cast.Single(npc => npc.Name == targetName);
        source.Relationships[target.Id] = new RelationshipEdge
        {
            TargetNpcId = target.Id,
            Trust = trust,
            Respect = respect,
            Loyalty = loyalty,
            Attachment = attachment,
            Resentment = resentment,
            SharedSecrets = sharedSecrets,
            Leverage = leverage,
            Fear = fear,
            Suspicion = suspicion,
            Empathy = Math.Clamp((trust + attachment + loyalty) / 3f, 0f, 100f)
        };
    }

    private static void AddMemory(List<NpcProfile> cast, string name, string fact, string meaning, string narrative, float emotionalWeight, float distortion, float confidence, params string[] tags)
    {
        var npc = cast.Single(candidate => candidate.Name == name);
        npc.MemoryLedger.Add(new MemoryRecord
        {
            Fact = fact,
            Meaning = meaning,
            Narrative = narrative,
            EmotionalWeight = emotionalWeight,
            Distortion = distortion,
            Confidence = confidence,
            Tags = tags.ToList()
        });
    }
}
