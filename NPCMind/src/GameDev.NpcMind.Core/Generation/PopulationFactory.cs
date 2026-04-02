using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Generation;

public sealed class PopulationFactory
{
    private readonly Random _random;

    public PopulationFactory(Random? random = null)
    {
        _random = random ?? new Random();
    }

    public NpcProfile Generate(string name, string role, int age, PopulationPrior prior, Action<NpcProfile>? customize = null)
    {
        var dominant = Sample(prior.DominantFunctionWeights, CognitiveFunction.Si);
        var auxiliary = PickAuxiliary(dominant);
        var tertiary = OpposePair(auxiliary);
        var inferior = OpposePair(dominant);

        var npc = new NpcProfile
        {
            Name = name,
            Role = role,
            Age = age,
            Psychology = new PsychologicalProfile
            {
                AttitudeIndex = (int)Math.Round(Normal(prior.AttitudeMean, prior.AttitudeDeviation)),
                FunctionStack = new FunctionStack
                {
                    Dominant = dominant,
                    Auxiliary = auxiliary,
                    Tertiary = tertiary,
                    Inferior = inferior
                },
                DominantStrength = Clamp(Normal(78f, 10f)),
                AuxiliaryStrength = Clamp(Normal(62f, 8f)),
                TertiaryStrength = Clamp(Normal(44f, 10f)),
                InferiorStrength = Clamp(Normal(28f, 8f)),
                PersonaStrength = Clamp(Normal(prior.PersonaMean, 9f)),
                ShadowPressure = Clamp(Normal(prior.ShadowMean, 12f)),
                SelfIntegration = Clamp(Normal(prior.SelfIntegrationMean, 10f)),
                ProjectionTendency = Clamp(Normal(prior.ProjectionMean, 10f)),
                CompensationDrive = Clamp(Normal(prior.CompensationMean, 10f)),
                EnantiodromiaRisk = Clamp(Normal(prior.EnantiodromiaMean, 12f)),
                AttachmentStyle = Sample(prior.AttachmentWeights, AttachmentStyle.Secure),
                MoralOrientation = Sample(prior.MoralWeights, MoralOrientation.Duty),
                Archetypes = new ArchetypalProfile
                {
                    Persona = Sample(prior.PersonaWeights, PersonaArchetype.Caregiver),
                    Wound = Sample(prior.WoundWeights, WoundArchetype.Orphan),
                    Crisis = Sample(prior.CrisisWeights, CrisisArchetype.Judge)
                },
                DefensePreferences = BuildDefensePreferences(prior)
            },
            SocioEconomics = BuildSocioEconomics(prior),
            Traits = BuildTraits(prior, dominant),
            State = BuildState(prior),
            Motives = BuildMotives(prior),
            LifeHistory = BuildLifeEvents(prior, age),
            Culture = prior.CultureOrientation.ToString()
        };

        ApplyFunctionFlavor(npc);
        ApplyLifeEvents(npc);
        customize?.Invoke(npc);
        return npc;
    }

    private SocioEconomicProfile BuildSocioEconomics(PopulationPrior prior)
        => new()
        {
            SocialClass = prior.SocialClass,
            WealthTier = prior.WealthTier,
            EducationTier = prior.EducationTier,
            OccupationClass = prior.OccupationClass,
            CultureOrientation = prior.CultureOrientation,
            SocialCapital = FromMean(prior.SocioMeans, "SocialCapital", 50f),
            CulturalCapital = FromMean(prior.SocioMeans, "CulturalCapital", 50f),
            ResourceSecurity = FromMean(prior.SocioMeans, "ResourceSecurity", 50f),
            UpwardMobilityBelief = FromMean(prior.SocioMeans, "UpwardMobilityBelief", 50f),
            ClassAnxiety = FromMean(prior.SocioMeans, "ClassAnxiety", 40f),
            StatusThreatSensitivity = FromMean(prior.SocioMeans, "StatusThreatSensitivity", 50f),
            InstitutionalTrust = FromMean(prior.SocioMeans, "InstitutionalTrust", 50f),
            AuthorityDeference = FromMean(prior.SocioMeans, "AuthorityDeference", 50f),
            ScarcityMindset = FromMean(prior.SocioMeans, "ScarcityMindset", 30f),
            ReputationDependence = FromMean(prior.SocioMeans, "ReputationDependence", 50f),
            CommunityEmbeddedness = FromMean(prior.SocioMeans, "CommunityEmbeddedness", 50f),
            OutGroupSuspicion = FromMean(prior.SocioMeans, "OutGroupSuspicion", 25f),
            InGroupPreference = FromMean(prior.SocioMeans, "InGroupPreference", 55f),
            ClassSolidarity = FromMean(prior.SocioMeans, "ClassSolidarity", 55f),
            Elitism = FromMean(prior.SocioMeans, "Elitism", 20f),
            MoralTraditionalism = FromMean(prior.SocioMeans, "MoralTraditionalism", 50f),
            Cosmopolitanism = FromMean(prior.SocioMeans, "Cosmopolitanism", 50f)
        };

    private TraitVector BuildTraits(PopulationPrior prior, CognitiveFunction dominant)
    {
        var traits = TraitVector.CreateDefault();
        foreach (var pair in prior.TraitMeans)
        {
            traits[pair.Key] = Clamp(Normal(pair.Value, 8f));
        }

        switch (dominant)
        {
            case CognitiveFunction.Se:
                traits[HumanTrait.Impulsivity] = Clamp(traits[HumanTrait.Impulsivity] + 12f);
                traits[HumanTrait.RiskTolerance] = Clamp(traits[HumanTrait.RiskTolerance] + 14f);
                traits[HumanTrait.MemoryFidelity] = Clamp(traits[HumanTrait.MemoryFidelity] + 8f);
                break;
            case CognitiveFunction.Si:
                traits[HumanTrait.Duty] = Clamp(traits[HumanTrait.Duty] + 12f);
                traits[HumanTrait.Discipline] = Clamp(traits[HumanTrait.Discipline] + 12f);
                traits[HumanTrait.Flexibility] = Clamp(traits[HumanTrait.Flexibility] - 8f);
                traits[HumanTrait.MemoryFidelity] = Clamp(traits[HumanTrait.MemoryFidelity] + 14f);
                break;
            case CognitiveFunction.Ne:
                traits[HumanTrait.Curiosity] = Clamp(traits[HumanTrait.Curiosity] + 16f);
                traits[HumanTrait.Flexibility] = Clamp(traits[HumanTrait.Flexibility] + 16f);
                traits[HumanTrait.Conformity] = Clamp(traits[HumanTrait.Conformity] - 10f);
                break;
            case CognitiveFunction.Ni:
                traits[HumanTrait.Rationality] = Clamp(traits[HumanTrait.Rationality] + 10f);
                traits[HumanTrait.Superstition] = Clamp(traits[HumanTrait.Superstition] + 6f);
                traits[HumanTrait.Curiosity] = Clamp(traits[HumanTrait.Curiosity] + 10f);
                break;
            case CognitiveFunction.Te:
                traits[HumanTrait.NeedForControl] = Clamp(traits[HumanTrait.NeedForControl] + 16f);
                traits[HumanTrait.Dominance] = Clamp(traits[HumanTrait.Dominance] + 12f);
                traits[HumanTrait.Empathy] = Clamp(traits[HumanTrait.Empathy] - 8f);
                break;
            case CognitiveFunction.Ti:
                traits[HumanTrait.Rationality] = Clamp(traits[HumanTrait.Rationality] + 14f);
                traits[HumanTrait.Warmth] = Clamp(traits[HumanTrait.Warmth] - 10f);
                traits[HumanTrait.Patience] = Clamp(traits[HumanTrait.Patience] + 10f);
                break;
            case CognitiveFunction.Fe:
                traits[HumanTrait.Empathy] = Clamp(traits[HumanTrait.Empathy] + 14f);
                traits[HumanTrait.Warmth] = Clamp(traits[HumanTrait.Warmth] + 16f);
                traits[HumanTrait.SocialMasking] = Clamp(traits[HumanTrait.SocialMasking] + 10f);
                break;
            case CognitiveFunction.Fi:
                traits[HumanTrait.Loyalty] = Clamp(traits[HumanTrait.Loyalty] + 14f);
                traits[HumanTrait.Independence] = Clamp(traits[HumanTrait.Independence] + 10f);
                traits[HumanTrait.ShameProneness] = Clamp(traits[HumanTrait.ShameProneness] + 10f);
                break;
        }

        return traits;
    }

    private DynamicState BuildState(PopulationPrior prior)
        => new()
        {
            RecoveryRate = FromMean(prior.StateMeans, "RecoveryRate", 50f),
            TraumaActivation = FromMean(prior.StateMeans, "TraumaActivation", 15f),
            ShameSensitivity = FromMean(prior.StateMeans, "ShameSensitivity", 48f),
            GuiltSensitivity = FromMean(prior.StateMeans, "GuiltSensitivity", 50f),
            FearThreshold = FromMean(prior.StateMeans, "FearThreshold", 50f),
            AngerThreshold = FromMean(prior.StateMeans, "AngerThreshold", 50f),
            ControlNeed = FromMean(prior.StateMeans, "ControlNeed", 50f),
            AttachmentSecurity = FromMean(prior.StateMeans, "AttachmentSecurity", 52f),
            ObsessionRisk = FromMean(prior.StateMeans, "ObsessionRisk", 30f),
            DissociationRisk = FromMean(prior.StateMeans, "DissociationRisk", 20f),
            ImpulseControl = FromMean(prior.StateMeans, "ImpulseControl", 52f),
            SocialSupportAccess = FromMean(prior.StateMeans, "SocialSupportAccess", 52f),
            RoutineStability = FromMean(prior.StateMeans, "RoutineStability", 50f),
            InsightCapacity = FromMean(prior.StateMeans, "InsightCapacity", 50f),
            DetailObservation = FromMean(prior.StateMeans, "DetailObservation", 52f),
            PatternBias = FromMean(prior.StateMeans, "PatternBias", 50f),
            MemoryIntegrity = FromMean(prior.StateMeans, "MemoryIntegrity", 52f),
            TimelineDiscipline = FromMean(prior.StateMeans, "TimelineDiscipline", 52f),
            HonestyUrge = FromMean(prior.StateMeans, "HonestyUrge", 56f),
            DeceptionSkill = FromMean(prior.StateMeans, "DeceptionSkill", 42f),
            SecrecyLoad = FromMean(prior.StateMeans, "SecrecyLoad", 18f),
            EvidencePanic = FromMean(prior.StateMeans, "EvidencePanic", 18f),
            RumorSusceptibility = FromMean(prior.StateMeans, "RumorSusceptibility", 28f),
            Suggestibility = FromMean(prior.StateMeans, "Suggestibility", 26f),
            ConfessionThreshold = FromMean(prior.StateMeans, "ConfessionThreshold", 58f),
            HarmThreshold = FromMean(prior.StateMeans, "HarmThreshold", 70f),
            CleanupCompetence = FromMean(prior.StateMeans, "CleanupCompetence", 46f),
            AlibiStability = FromMean(prior.StateMeans, "AlibiStability", 52f),
            ContradictionTolerance = FromMean(prior.StateMeans, "ContradictionTolerance", 40f),
            MaskIntegrity = FromMean(prior.StateMeans, "MaskIntegrity", 68f)
        };

    private MotiveProfile BuildMotives(PopulationPrior prior)
    {
        var motives = new MotiveProfile();
        foreach (var pair in prior.MotiveMeans)
        {
            motives[pair.Key] = Clamp(Normal(pair.Value, 8f));
        }

        return motives;
    }

    private List<LifeEvent> BuildLifeEvents(PopulationPrior prior, int age)
    {
        var count = _random.Next(2, 5);
        var result = new List<LifeEvent>(count);
        for (var index = 0; index < count; index++)
        {
            var kind = Sample(prior.LifeEventWeights, LifeEventKind.Success);
            result.Add(new LifeEvent
            {
                Kind = kind,
                AgeOccurred = Math.Clamp(_random.Next(8, Math.Max(age - 2, 10)), 1, age),
                EmotionalImpact = Clamp(Normal(42f, 18f)),
                StatusImpact = ClampSigned(Normal(0f, 35f)),
                SecurityImpact = ClampSigned(Normal(0f, 35f)),
                MeaningImpact = ClampSigned(Normal(0f, 35f)),
                Summary = kind.ToString()
            });
        }

        return result;
    }

    private Dictionary<DefenseMechanism, float> BuildDefensePreferences(PopulationPrior prior)
    {
        var values = PsychologicalProfile.CreateDefaultDefensePreferences();
        foreach (var pair in prior.DefenseMeans)
        {
            values[pair.Key] = Clamp(Normal(pair.Value, 7f));
        }

        return values;
    }

    private void ApplyFunctionFlavor(NpcProfile npc)
    {
        var dominant = npc.Psychology.FunctionStack.Dominant;
        switch (dominant)
        {
            case CognitiveFunction.Se:
                npc.SelfCorrectionStrategies.AddRange(new[] { "action", "movement", "sensory grounding" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "impulsive confrontation", "thrill-seeking", "physical acting out" });
                npc.State.DetailObservation = Math.Clamp(npc.State.DetailObservation + 10f, 0f, 100f);
                break;
            case CognitiveFunction.Si:
                npc.SelfCorrectionStrategies.AddRange(new[] { "routine", "records", "ritual order" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "compulsive order", "nostalgic denial", "concealment through habit" });
                npc.State.TimelineDiscipline = Math.Clamp(npc.State.TimelineDiscipline + 12f, 0f, 100f);
                break;
            case CognitiveFunction.Ne:
                npc.SelfCorrectionStrategies.AddRange(new[] { "reframing", "humor", "new options" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "lie sprawl", "distracting speculation", "novelty escape" });
                npc.State.PatternBias = Math.Clamp(npc.State.PatternBias + 10f, 0f, 100f);
                break;
            case CognitiveFunction.Ni:
                npc.SelfCorrectionStrategies.AddRange(new[] { "solitude", "meaning making", "symbolic synthesis" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "obsession", "fatalism", "pattern paranoia" });
                npc.State.PatternBias = Math.Clamp(npc.State.PatternBias + 16f, 0f, 100f);
                break;
            case CognitiveFunction.Te:
                npc.SelfCorrectionStrategies.AddRange(new[] { "planning", "delegation", "enforcing systems" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "coercion", "scapegoating", "authoritarian control" });
                npc.State.ControlNeed = Math.Clamp(npc.State.ControlNeed + 12f, 0f, 100f);
                break;
            case CognitiveFunction.Ti:
                npc.SelfCorrectionStrategies.AddRange(new[] { "analysis", "distance", "clarifying principles" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "cold denial", "rationalized cruelty", "detached contradiction hunting" });
                npc.State.InsightCapacity = Math.Clamp(npc.State.InsightCapacity + 10f, 0f, 100f);
                break;
            case CognitiveFunction.Fe:
                npc.SelfCorrectionStrategies.AddRange(new[] { "social repair", "hosting", "tone management" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "martyrdom", "manipulative warmth", "emotional hostage taking" });
                npc.State.HonestyUrge = Math.Clamp(npc.State.HonestyUrge + 4f, 0f, 100f);
                break;
            case CognitiveFunction.Fi:
                npc.SelfCorrectionStrategies.AddRange(new[] { "values reflection", "private truth", "protective loyalty" });
                npc.ExtremeBehaviorModes.AddRange(new[] { "silent withdrawal", "moral absolutism", "personal vendetta" });
                npc.State.GuiltSensitivity = Math.Clamp(npc.State.GuiltSensitivity + 8f, 0f, 100f);
                break;
        }
    }

    private void ApplyLifeEvents(NpcProfile npc)
    {
        foreach (var lifeEvent in npc.LifeHistory)
        {
            switch (lifeEvent.Kind)
            {
                case LifeEventKind.Loss:
                    npc.Psychology.ShadowPressure = Clamp(npc.Psychology.ShadowPressure + 6f);
                    npc.State.TraumaActivation = Clamp(npc.State.TraumaActivation + 8f);
                    npc.Motives[MotiveType.Love] = Clamp(npc.Motives[MotiveType.Love] + 6f);
                    break;
                case LifeEventKind.Betrayal:
                    npc.Psychology.ProjectionTendency = Clamp(npc.Psychology.ProjectionTendency + 8f);
                    npc.Traits[HumanTrait.Trust] = Clamp(npc.Traits[HumanTrait.Trust] - 10f);
                    npc.Motives[MotiveType.Revenge] = Clamp(npc.Motives[MotiveType.Revenge] + 10f);
                    break;
                case LifeEventKind.Success:
                    npc.Psychology.PersonaStrength = Clamp(npc.Psychology.PersonaStrength + 4f);
                    npc.SocioEconomics.SocialCapital = Clamp(npc.SocioEconomics.SocialCapital + 6f);
                    break;
                case LifeEventKind.Isolation:
                    npc.Traits[HumanTrait.Independence] = Clamp(npc.Traits[HumanTrait.Independence] + 8f);
                    npc.State.SocialSupportAccess = Clamp(npc.State.SocialSupportAccess - 8f);
                    break;
                case LifeEventKind.PowerGain:
                    npc.Traits[HumanTrait.Dominance] = Clamp(npc.Traits[HumanTrait.Dominance] + 8f);
                    npc.Motives[MotiveType.Power] = Clamp(npc.Motives[MotiveType.Power] + 8f);
                    break;
                case LifeEventKind.MoralInjury:
                    npc.State.GuiltSensitivity = Clamp(npc.State.GuiltSensitivity + 10f);
                    npc.Psychology.SelfIntegration = Clamp(npc.Psychology.SelfIntegration - 4f);
                    break;
                case LifeEventKind.Poverty:
                    npc.SocioEconomics.ScarcityMindset = Clamp(npc.SocioEconomics.ScarcityMindset + 12f);
                    npc.State.EconomicThreat = Clamp(npc.State.EconomicThreat + 8f);
                    break;
                case LifeEventKind.Windfall:
                    npc.SocioEconomics.ResourceSecurity = Clamp(npc.SocioEconomics.ResourceSecurity + 12f);
                    npc.Motives[MotiveType.Status] = Clamp(npc.Motives[MotiveType.Status] + 6f);
                    break;
                case LifeEventKind.PublicHumiliation:
                    npc.State.ShameSensitivity = Clamp(npc.State.ShameSensitivity + 12f);
                    npc.SocioEconomics.StatusThreatSensitivity = Clamp(npc.SocioEconomics.StatusThreatSensitivity + 10f);
                    break;
                case LifeEventKind.CaretakingBurden:
                    npc.Motives[MotiveType.Protection] = Clamp(npc.Motives[MotiveType.Protection] + 10f);
                    npc.Traits[HumanTrait.Duty] = Clamp(npc.Traits[HumanTrait.Duty] + 8f);
                    break;
                case LifeEventKind.RomanticWound:
                    npc.State.AttachmentThreat = Clamp(npc.State.AttachmentThreat + 8f);
                    npc.Traits[HumanTrait.Jealousy] = Clamp(npc.Traits[HumanTrait.Jealousy] + 8f);
                    break;
                case LifeEventKind.SpiritualCalling:
                    npc.Motives[MotiveType.Meaning] = Clamp(npc.Motives[MotiveType.Meaning] + 12f);
                    npc.Psychology.SelfIntegration = Clamp(npc.Psychology.SelfIntegration + 4f);
                    break;
                case LifeEventKind.WartimeService:
                    npc.Traits[HumanTrait.Resilience] = Clamp(npc.Traits[HumanTrait.Resilience] + 10f);
                    npc.State.TraumaActivation = Clamp(npc.State.TraumaActivation + 10f);
                    break;
            }
        }
    }

    private float FromMean(IReadOnlyDictionary<string, float> means, string key, float fallback)
        => Clamp(Normal(means.TryGetValue(key, out var value) ? value : fallback, 8f));

    private CognitiveFunction PickAuxiliary(CognitiveFunction dominant) => dominant switch
    {
        CognitiveFunction.Se => Choose(CognitiveFunction.Ti, CognitiveFunction.Fi),
        CognitiveFunction.Si => Choose(CognitiveFunction.Te, CognitiveFunction.Fe),
        CognitiveFunction.Ne => Choose(CognitiveFunction.Ti, CognitiveFunction.Fi),
        CognitiveFunction.Ni => Choose(CognitiveFunction.Te, CognitiveFunction.Fe),
        CognitiveFunction.Te => Choose(CognitiveFunction.Si, CognitiveFunction.Ni),
        CognitiveFunction.Ti => Choose(CognitiveFunction.Se, CognitiveFunction.Ne),
        CognitiveFunction.Fe => Choose(CognitiveFunction.Si, CognitiveFunction.Ni),
        CognitiveFunction.Fi => Choose(CognitiveFunction.Se, CognitiveFunction.Ne),
        _ => CognitiveFunction.Fe
    };

    private CognitiveFunction Choose(CognitiveFunction left, CognitiveFunction right)
        => _random.NextDouble() < 0.5 ? left : right;

    private static CognitiveFunction OpposePair(CognitiveFunction function) => function switch
    {
        CognitiveFunction.Se => CognitiveFunction.Ni,
        CognitiveFunction.Si => CognitiveFunction.Ne,
        CognitiveFunction.Ne => CognitiveFunction.Si,
        CognitiveFunction.Ni => CognitiveFunction.Se,
        CognitiveFunction.Te => CognitiveFunction.Fi,
        CognitiveFunction.Ti => CognitiveFunction.Fe,
        CognitiveFunction.Fe => CognitiveFunction.Ti,
        CognitiveFunction.Fi => CognitiveFunction.Te,
        _ => CognitiveFunction.Ne
    };

    private T Sample<T>(IReadOnlyList<WeightedOption<T>> values, T fallback)
    {
        if (values.Count == 0)
        {
            return fallback;
        }

        var total = values.Sum(option => Math.Max(option.Weight, 0.0001f));
        var roll = _random.NextDouble() * total;
        var cumulative = 0d;
        foreach (var option in values)
        {
            cumulative += option.Weight;
            if (roll <= cumulative)
            {
                return option.Value;
            }
        }

        return values[^1].Value;
    }

    private float Normal(float mean, float deviation)
    {
        var u1 = 1.0 - _random.NextDouble();
        var u2 = 1.0 - _random.NextDouble();
        var randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return (float)(mean + (deviation * randStdNormal));
    }

    private static float Clamp(float value) => Math.Clamp(value, 0f, 100f);

    private static float ClampSigned(float value) => Math.Clamp(value, -100f, 100f);
}
