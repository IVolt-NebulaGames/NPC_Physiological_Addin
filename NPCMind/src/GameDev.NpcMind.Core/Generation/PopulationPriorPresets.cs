using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Generation;

public static class PopulationPriorPresets
{
    public static PopulationPrior EstateHousekeeper()
    {
        var prior = Base("Estate Housekeeper", attitudeMean: 15, socialClass: SocialClass.WorkingClass, wealthTier: WealthTier.Working, educationTier: EducationTier.Skilled, occupationClass: OccupationClass.Domestic);
        AddFunctions(prior, (CognitiveFunction.Fe, 28), (CognitiveFunction.Si, 26), (CognitiveFunction.Te, 16), (CognitiveFunction.Fi, 12), (CognitiveFunction.Ni, 10), (CognitiveFunction.Ti, 8));
        AddArchetypes(prior, (PersonaArchetype.Caregiver, 30), (PersonaArchetype.Servant, 25), (PersonaArchetype.Judge, 12), (PersonaArchetype.Parent, 10), (PersonaArchetype.Scribe, 8));
        AddWounds(prior, (WoundArchetype.InvisibleServant, 30), (WoundArchetype.UnseenLaborer, 20), (WoundArchetype.BetrayedChild, 10));
        AddCrises(prior, (CrisisArchetype.Judge, 24), (CrisisArchetype.ResentfulServant, 22), (CrisisArchetype.Martyr, 14));
        ApplyCommonDomesticTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Duty] = 82;
        prior.TraitMeans[HumanTrait.MemoryFidelity] = 76;
        prior.TraitMeans[HumanTrait.Secrecy] = 64;
        prior.TraitMeans[HumanTrait.SocialMasking] = 78;
        prior.TraitMeans[HumanTrait.Conformity] = 71;
        prior.TraitMeans[HumanTrait.NeedForControl] = 74;
        prior.MotiveMeans[MotiveType.Protection] = 78;
        prior.MotiveMeans[MotiveType.Belonging] = 72;
        prior.MotiveMeans[MotiveType.Status] = 44;
        prior.StateMeans["DetailObservation"] = 82;
        prior.StateMeans["TimelineDiscipline"] = 84;
        prior.StateMeans["DeceptionSkill"] = 68;
        prior.StateMeans["RoutineStability"] = 85;
        prior.StateMeans["ControlNeed"] = 78;
        prior.StateMeans["HonestyUrge"] = 64;
        prior.StateMeans["CleanupCompetence"] = 73;
        prior.SocioMeans["ClassAnxiety"] = 58;
        prior.SocioMeans["AuthorityDeference"] = 61;
        prior.SocioMeans["ReputationDependence"] = 80;
        prior.SocioMeans["ClassSolidarity"] = 72;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.CaretakingBurden, 30),
            new WeightedOption<LifeEventKind>(LifeEventKind.Poverty, 20),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 10)
        });
        return prior;
    }

    public static PopulationPrior SecurityChief()
    {
        var prior = Base("Security Chief", attitudeMean: 35, socialClass: SocialClass.LowerMiddle, wealthTier: WealthTier.Middle, educationTier: EducationTier.Skilled, occupationClass: OccupationClass.Protective);
        AddFunctions(prior, (CognitiveFunction.Te, 28), (CognitiveFunction.Se, 24), (CognitiveFunction.Si, 18), (CognitiveFunction.Ti, 12), (CognitiveFunction.Fe, 8), (CognitiveFunction.Ni, 10));
        AddArchetypes(prior, (PersonaArchetype.Warrior, 32), (PersonaArchetype.Ruler, 22), (PersonaArchetype.Hero, 14));
        AddWounds(prior, (WoundArchetype.FailedGuardian, 28), (WoundArchetype.DisgracedProtector, 18));
        AddCrises(prior, (CrisisArchetype.Berserker, 22), (CrisisArchetype.Tyrant, 20), (CrisisArchetype.Executioner, 14));
        ApplyCommonOrderTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Dominance] = 76;
        prior.TraitMeans[HumanTrait.NeedForControl] = 82;
        prior.TraitMeans[HumanTrait.Aggression] = 62;
        prior.TraitMeans[HumanTrait.Discipline] = 84;
        prior.TraitMeans[HumanTrait.ViolenceInhibition] = 52;
        prior.MotiveMeans[MotiveType.Security] = 85;
        prior.MotiveMeans[MotiveType.Control] = 78;
        prior.MotiveMeans[MotiveType.Protection] = 72;
        prior.StateMeans["DetailObservation"] = 74;
        prior.StateMeans["CleanupCompetence"] = 77;
        prior.StateMeans["ControlNeed"] = 86;
        prior.StateMeans["HarmThreshold"] = 42;
        prior.StateMeans["ImpulseControl"] = 66;
        prior.SocioMeans["AuthorityDeference"] = 75;
        prior.SocioMeans["InstitutionalTrust"] = 70;
        prior.SocioMeans["ClassSolidarity"] = 58;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.WartimeService, 26),
            new WeightedOption<LifeEventKind>(LifeEventKind.Promotion, 18),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 12)
        });
        return prior;
    }

    public static PopulationPrior OldMoneyMatriarch()
    {
        var prior = Base("Old Money Matriarch", attitudeMean: 22, socialClass: SocialClass.Upper, wealthTier: WealthTier.Elite, educationTier: EducationTier.Advanced, occupationClass: OccupationClass.LeisureGentry);
        AddFunctions(prior, (CognitiveFunction.Fe, 24), (CognitiveFunction.Ni, 20), (CognitiveFunction.Te, 16), (CognitiveFunction.Si, 12), (CognitiveFunction.Fi, 12), (CognitiveFunction.Ti, 8));
        AddArchetypes(prior, (PersonaArchetype.Parent, 26), (PersonaArchetype.Ruler, 24), (PersonaArchetype.Caregiver, 18), (PersonaArchetype.Lover, 10));
        AddWounds(prior, (WoundArchetype.BetrayedChild, 16), (WoundArchetype.ForsakenLover, 16), (WoundArchetype.FalseChosen, 12));
        AddCrises(prior, (CrisisArchetype.ShadowQueen, 24), (CrisisArchetype.Martyr, 18), (CrisisArchetype.ColdStrategist, 12));
        ApplyCommonEliteTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Charisma] = 74;
        prior.TraitMeans[HumanTrait.SocialMasking] = 86;
        prior.TraitMeans[HumanTrait.Manipulativeness] = 70;
        prior.TraitMeans[HumanTrait.StatusSensitivity] = 88;
        prior.TraitMeans[HumanTrait.Warmth] = 56;
        prior.MotiveMeans[MotiveType.Status] = 86;
        prior.MotiveMeans[MotiveType.Belonging] = 72;
        prior.MotiveMeans[MotiveType.Control] = 74;
        prior.MotiveMeans[MotiveType.Protection] = 68;
        prior.StateMeans["DeceptionSkill"] = 82;
        prior.StateMeans["HonestyUrge"] = 48;
        prior.StateMeans["ControlNeed"] = 80;
        prior.StateMeans["MaskIntegrity"] = 88;
        prior.SocioMeans["Elitism"] = 74;
        prior.SocioMeans["AuthorityDeference"] = 58;
        prior.SocioMeans["OutGroupSuspicion"] = 44;
        prior.SocioMeans["ReputationDependence"] = 90;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.InheritanceConflict, 22),
            new WeightedOption<LifeEventKind>(LifeEventKind.RomanticWound, 16),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 12)
        });
        return prior;
    }

    public static PopulationPrior PhysicianScholar()
    {
        var prior = Base("Physician Scholar", attitudeMean: -18, socialClass: SocialClass.UpperMiddle, wealthTier: WealthTier.Wealthy, educationTier: EducationTier.EliteAcademic, occupationClass: OccupationClass.Medical);
        AddFunctions(prior, (CognitiveFunction.Ni, 24), (CognitiveFunction.Te, 22), (CognitiveFunction.Ti, 18), (CognitiveFunction.Si, 12), (CognitiveFunction.Fe, 10));
        AddArchetypes(prior, (PersonaArchetype.Sage, 34), (PersonaArchetype.Healer, 18), (PersonaArchetype.Oracle, 10));
        AddWounds(prior, (WoundArchetype.DetachedChild, 26), (WoundArchetype.FalseChosen, 14));
        AddCrises(prior, (CrisisArchetype.GodComplex, 26), (CrisisArchetype.ColdStrategist, 20), (CrisisArchetype.OracleOfDoom, 12));
        ApplyCommonAnalystTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Rationality] = 88;
        prior.TraitMeans[HumanTrait.Empathy] = 42;
        prior.TraitMeans[HumanTrait.Manipulativeness] = 58;
        prior.TraitMeans[HumanTrait.Patience] = 74;
        prior.MotiveMeans[MotiveType.Truth] = 76;
        prior.MotiveMeans[MotiveType.Control] = 70;
        prior.MotiveMeans[MotiveType.Meaning] = 72;
        prior.StateMeans["PatternBias"] = 80;
        prior.StateMeans["MemoryIntegrity"] = 74;
        prior.StateMeans["DeceptionSkill"] = 64;
        prior.StateMeans["InsightCapacity"] = 78;
        prior.SocioMeans["Cosmopolitanism"] = 72;
        prior.SocioMeans["Elitism"] = 48;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.Success, 30),
            new WeightedOption<LifeEventKind>(LifeEventKind.Illness, 10),
            new WeightedOption<LifeEventKind>(LifeEventKind.MoralInjury, 14)
        });
        return prior;
    }

    public static PopulationPrior HeirBonVivant()
    {
        var prior = Base("Heir Bon Vivant", attitudeMean: 42, socialClass: SocialClass.Upper, wealthTier: WealthTier.Elite, educationTier: EducationTier.Advanced, occupationClass: OccupationClass.LeisureGentry);
        AddFunctions(prior, (CognitiveFunction.Ne, 24), (CognitiveFunction.Fi, 18), (CognitiveFunction.Se, 16), (CognitiveFunction.Fe, 12), (CognitiveFunction.Ti, 12), (CognitiveFunction.Ni, 8));
        AddArchetypes(prior, (PersonaArchetype.Lover, 18), (PersonaArchetype.Trickster, 18), (PersonaArchetype.Explorer, 18), (PersonaArchetype.Hero, 10));
        AddWounds(prior, (WoundArchetype.UnworthyHeir, 32), (WoundArchetype.NeglectedChild, 18));
        AddCrises(prior, (CrisisArchetype.Trickster, 30), (CrisisArchetype.Saboteur, 14), (CrisisArchetype.Martyr, 10));
        ApplyCommonEliteTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Charisma] = 82;
        prior.TraitMeans[HumanTrait.Impulsivity] = 72;
        prior.TraitMeans[HumanTrait.Discipline] = 26;
        prior.TraitMeans[HumanTrait.Manipulativeness] = 72;
        prior.TraitMeans[HumanTrait.Creativity] = 74;
        prior.MotiveMeans[MotiveType.Freedom] = 84;
        prior.MotiveMeans[MotiveType.Recognition] = 76;
        prior.MotiveMeans[MotiveType.Status] = 72;
        prior.MotiveMeans[MotiveType.Love] = 68;
        prior.StateMeans["DeceptionSkill"] = 76;
        prior.StateMeans["ImpulseControl"] = 32;
        prior.StateMeans["ContradictionTolerance"] = 78;
        prior.SocioMeans["Elitism"] = 60;
        prior.SocioMeans["ReputationDependence"] = 70;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 22),
            new WeightedOption<LifeEventKind>(LifeEventKind.Windfall, 26),
            new WeightedOption<LifeEventKind>(LifeEventKind.RomanticWound, 18)
        });
        return prior;
    }

    public static PopulationPrior GroundskeeperProtector()
    {
        var prior = Base("Groundskeeper Protector", attitudeMean: -26, socialClass: SocialClass.WorkingClass, wealthTier: WealthTier.Working, educationTier: EducationTier.Basic, occupationClass: OccupationClass.Labor);
        AddFunctions(prior, (CognitiveFunction.Fi, 20), (CognitiveFunction.Se, 22), (CognitiveFunction.Si, 16), (CognitiveFunction.Te, 12), (CognitiveFunction.Ni, 8));
        AddArchetypes(prior, (PersonaArchetype.Outsider, 20), (PersonaArchetype.Warrior, 18), (PersonaArchetype.Caregiver, 12));
        AddWounds(prior, (WoundArchetype.Orphan, 30), (WoundArchetype.UnseenLaborer, 18));
        AddCrises(prior, (CrisisArchetype.Avenger, 32), (CrisisArchetype.Berserker, 14));
        ApplyCommonWorkingTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Loyalty] = 84;
        prior.TraitMeans[HumanTrait.Warmth] = 44;
        prior.TraitMeans[HumanTrait.Aggression] = 58;
        prior.TraitMeans[HumanTrait.ViolenceInhibition] = 38;
        prior.MotiveMeans[MotiveType.Protection] = 88;
        prior.MotiveMeans[MotiveType.Survival] = 76;
        prior.MotiveMeans[MotiveType.Love] = 62;
        prior.StateMeans["DetailObservation"] = 74;
        prior.StateMeans["CleanupCompetence"] = 58;
        prior.StateMeans["HarmThreshold"] = 36;
        prior.StateMeans["HonestyUrge"] = 72;
        prior.SocioMeans["ClassSolidarity"] = 82;
        prior.SocioMeans["ScarcityMindset"] = 58;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.Poverty, 28),
            new WeightedOption<LifeEventKind>(LifeEventKind.Loss, 18),
            new WeightedOption<LifeEventKind>(LifeEventKind.Rescue, 10)
        });
        return prior;
    }

    public static PopulationPrior ArchivistButler()
    {
        var prior = Base("Archivist Butler", attitudeMean: -30, socialClass: SocialClass.WorkingClass, wealthTier: WealthTier.Middle, educationTier: EducationTier.Skilled, occupationClass: OccupationClass.Domestic);
        AddFunctions(prior, (CognitiveFunction.Si, 30), (CognitiveFunction.Ti, 18), (CognitiveFunction.Fe, 14), (CognitiveFunction.Te, 12), (CognitiveFunction.Ni, 10));
        AddArchetypes(prior, (PersonaArchetype.Scribe, 32), (PersonaArchetype.Servant, 20), (PersonaArchetype.Judge, 12));
        AddWounds(prior, (WoundArchetype.InvisibleServant, 26), (WoundArchetype.UnseenLaborer, 20));
        AddCrises(prior, (CrisisArchetype.ResentfulServant, 28), (CrisisArchetype.Judge, 14), (CrisisArchetype.ColdStrategist, 10));
        ApplyCommonDomesticTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Discipline] = 90;
        prior.TraitMeans[HumanTrait.MemoryFidelity] = 88;
        prior.TraitMeans[HumanTrait.Patience] = 82;
        prior.TraitMeans[HumanTrait.Warmth] = 32;
        prior.MotiveMeans[MotiveType.Security] = 72;
        prior.MotiveMeans[MotiveType.Truth] = 62;
        prior.MotiveMeans[MotiveType.Status] = 40;
        prior.StateMeans["TimelineDiscipline"] = 92;
        prior.StateMeans["DeceptionSkill"] = 60;
        prior.StateMeans["HonestyUrge"] = 68;
        prior.StateMeans["CleanupCompetence"] = 74;
        prior.SocioMeans["ReputationDependence"] = 72;
        prior.SocioMeans["ClassSolidarity"] = 68;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.CaretakingBurden, 22),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 12),
            new WeightedOption<LifeEventKind>(LifeEventKind.Success, 16)
        });
        return prior;
    }

    public static PopulationPrior JournalistOutsider()
    {
        var prior = Base("Journalist Outsider", attitudeMean: 28, socialClass: SocialClass.Middle, wealthTier: WealthTier.Middle, educationTier: EducationTier.College, occupationClass: OccupationClass.Creative);
        AddFunctions(prior, (CognitiveFunction.Ne, 28), (CognitiveFunction.Ti, 18), (CognitiveFunction.Fe, 16), (CognitiveFunction.Ni, 12), (CognitiveFunction.Se, 10));
        AddArchetypes(prior, (PersonaArchetype.Explorer, 22), (PersonaArchetype.Trickster, 20), (PersonaArchetype.Sage, 12));
        AddWounds(prior, (WoundArchetype.UnbelievedObserver, 32), (WoundArchetype.Exile, 16));
        AddCrises(prior, (CrisisArchetype.Voyeur, 24), (CrisisArchetype.Trickster, 22), (CrisisArchetype.ColdStrategist, 10));
        ApplyCommonCuriousTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Curiosity] = 92;
        prior.TraitMeans[HumanTrait.Charisma] = 68;
        prior.TraitMeans[HumanTrait.Suspicion] = 72;
        prior.TraitMeans[HumanTrait.Manipulativeness] = 60;
        prior.MotiveMeans[MotiveType.Truth] = 88;
        prior.MotiveMeans[MotiveType.Recognition] = 66;
        prior.MotiveMeans[MotiveType.Curiosity] = 92;
        prior.StateMeans["PatternBias"] = 74;
        prior.StateMeans["RumorSusceptibility"] = 42;
        prior.StateMeans["DeceptionSkill"] = 66;
        prior.StateMeans["DetailObservation"] = 70;
        prior.SocioMeans["Cosmopolitanism"] = 78;
        prior.SocioMeans["AuthorityDeference"] = 24;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.Exile, 18),
            new WeightedOption<LifeEventKind>(LifeEventKind.Success, 20),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 18)
        });
        return prior;
    }

    public static PopulationPrior ChaplainCounselor()
    {
        var prior = Base("Chaplain Counselor", attitudeMean: -22, socialClass: SocialClass.Middle, wealthTier: WealthTier.Middle, educationTier: EducationTier.Advanced, occupationClass: OccupationClass.Clergy);
        AddFunctions(prior, (CognitiveFunction.Fi, 18), (CognitiveFunction.Ni, 20), (CognitiveFunction.Fe, 16), (CognitiveFunction.Si, 12), (CognitiveFunction.Ti, 10));
        AddArchetypes(prior, (PersonaArchetype.Priest, 32), (PersonaArchetype.Healer, 16), (PersonaArchetype.Sage, 12));
        AddWounds(prior, (WoundArchetype.FailedShepherd, 28), (WoundArchetype.BetrayedChild, 12));
        AddCrises(prior, (CrisisArchetype.MartyrJudge, 26), (CrisisArchetype.Martyr, 22), (CrisisArchetype.Judge, 10));
        ApplyCommonCareTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Compassion] = 86;
        prior.TraitMeans[HumanTrait.Traditionalism] = 72;
        prior.TraitMeans[HumanTrait.Aggression] = 18;
        prior.MotiveMeans[MotiveType.Meaning] = 90;
        prior.MotiveMeans[MotiveType.Protection] = 70;
        prior.MotiveMeans[MotiveType.Justice] = 64;
        prior.StateMeans["InsightCapacity"] = 82;
        prior.StateMeans["HonestyUrge"] = 78;
        prior.StateMeans["ConfessionThreshold"] = 48;
        prior.StateMeans["HarmThreshold"] = 90;
        prior.SocioMeans["MoralTraditionalism"] = 82;
        prior.SocioMeans["CommunityEmbeddedness"] = 70;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.SpiritualCalling, 28),
            new WeightedOption<LifeEventKind>(LifeEventKind.Loss, 20),
            new WeightedOption<LifeEventKind>(LifeEventKind.MoralInjury, 14)
        });
        return prior;
    }

    public static PopulationPrior ArtistDaughter()
    {
        var prior = Base("Artist Daughter", attitudeMean: -10, socialClass: SocialClass.Upper, wealthTier: WealthTier.Wealthy, educationTier: EducationTier.Advanced, occupationClass: OccupationClass.Creative);
        AddFunctions(prior, (CognitiveFunction.Se, 22), (CognitiveFunction.Fi, 20), (CognitiveFunction.Ne, 16), (CognitiveFunction.Ni, 12), (CognitiveFunction.Fe, 10));
        AddArchetypes(prior, (PersonaArchetype.Artist, 34), (PersonaArchetype.Lover, 16), (PersonaArchetype.Outsider, 12));
        AddWounds(prior, (WoundArchetype.NeglectedChild, 30), (WoundArchetype.ForsakenLover, 18));
        AddCrises(prior, (CrisisArchetype.Saboteur, 26), (CrisisArchetype.Avenger, 18), (CrisisArchetype.Trickster, 12));
        ApplyCommonCreativeTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Creativity] = 92;
        prior.TraitMeans[HumanTrait.Impulsivity] = 74;
        prior.TraitMeans[HumanTrait.Warmth] = 58;
        prior.TraitMeans[HumanTrait.Jealousy] = 56;
        prior.MotiveMeans[MotiveType.Love] = 82;
        prior.MotiveMeans[MotiveType.Freedom] = 76;
        prior.MotiveMeans[MotiveType.Meaning] = 70;
        prior.StateMeans["DetailObservation"] = 86;
        prior.StateMeans["ImpulseControl"] = 34;
        prior.StateMeans["PatternBias"] = 60;
        prior.SocioMeans["ReputationDependence"] = 62;
        prior.SocioMeans["Elitism"] = 42;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.RomanticWound, 26),
            new WeightedOption<LifeEventKind>(LifeEventKind.Isolation, 18),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 14)
        });
        return prior;
    }

    public static PopulationPrior EstateAttorney()
    {
        var prior = Base("Estate Attorney", attitudeMean: 20, socialClass: SocialClass.UpperMiddle, wealthTier: WealthTier.Wealthy, educationTier: EducationTier.EliteAcademic, occupationClass: OccupationClass.Legal);
        AddFunctions(prior, (CognitiveFunction.Te, 24), (CognitiveFunction.Si, 20), (CognitiveFunction.Ti, 14), (CognitiveFunction.Ni, 12), (CognitiveFunction.Fe, 8));
        AddArchetypes(prior, (PersonaArchetype.Ruler, 26), (PersonaArchetype.Judge, 20), (PersonaArchetype.Scribe, 14));
        AddWounds(prior, (WoundArchetype.HumiliatedCompetitor, 30), (WoundArchetype.FalseChosen, 10));
        AddCrises(prior, (CrisisArchetype.Executioner, 28), (CrisisArchetype.ColdStrategist, 18), (CrisisArchetype.Tyrant, 12));
        ApplyCommonOrderTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Rationality] = 82;
        prior.TraitMeans[HumanTrait.NeedForControl] = 88;
        prior.TraitMeans[HumanTrait.StatusSensitivity] = 78;
        prior.TraitMeans[HumanTrait.Empathy] = 34;
        prior.MotiveMeans[MotiveType.Status] = 82;
        prior.MotiveMeans[MotiveType.Control] = 84;
        prior.MotiveMeans[MotiveType.Security] = 72;
        prior.StateMeans["DeceptionSkill"] = 76;
        prior.StateMeans["TimelineDiscipline"] = 72;
        prior.StateMeans["CleanupCompetence"] = 70;
        prior.StateMeans["HonestyUrge"] = 40;
        prior.SocioMeans["Elitism"] = 62;
        prior.SocioMeans["AuthorityDeference"] = 68;
        prior.SocioMeans["ReputationDependence"] = 84;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.Success, 26),
            new WeightedOption<LifeEventKind>(LifeEventKind.LegalThreat, 16),
            new WeightedOption<LifeEventKind>(LifeEventKind.PublicHumiliation, 18)
        });
        return prior;
    }

    public static PopulationPrior OccultScholar()
    {
        var prior = Base("Occult Scholar", attitudeMean: -5, socialClass: SocialClass.UpperMiddle, wealthTier: WealthTier.Wealthy, educationTier: EducationTier.EliteAcademic, occupationClass: OccupationClass.Academic);
        AddFunctions(prior, (CognitiveFunction.Ni, 26), (CognitiveFunction.Fe, 18), (CognitiveFunction.Ne, 14), (CognitiveFunction.Ti, 12), (CognitiveFunction.Fi, 10));
        AddArchetypes(prior, (PersonaArchetype.Oracle, 28), (PersonaArchetype.Artist, 16), (PersonaArchetype.Sage, 14));
        AddWounds(prior, (WoundArchetype.UnbelievedVisionary, 32), (WoundArchetype.Exile, 16));
        AddCrises(prior, (CrisisArchetype.TricksterMystic, 28), (CrisisArchetype.OracleOfDoom, 18), (CrisisArchetype.Trickster, 12));
        ApplyCommonCuriousTraitMeans(prior);
        prior.TraitMeans[HumanTrait.Superstition] = 84;
        prior.TraitMeans[HumanTrait.Charisma] = 70;
        prior.TraitMeans[HumanTrait.Creativity] = 76;
        prior.TraitMeans[HumanTrait.Manipulativeness] = 58;
        prior.MotiveMeans[MotiveType.Meaning] = 88;
        prior.MotiveMeans[MotiveType.Curiosity] = 76;
        prior.MotiveMeans[MotiveType.Status] = 54;
        prior.StateMeans["PatternBias"] = 92;
        prior.StateMeans["Suggestibility"] = 36;
        prior.StateMeans["DeceptionSkill"] = 62;
        prior.SocioMeans["Cosmopolitanism"] = 66;
        prior.SocioMeans["MoralTraditionalism"] = 48;
        prior.LifeEventWeights.AddRange(new[]
        {
            new WeightedOption<LifeEventKind>(LifeEventKind.Exile, 16),
            new WeightedOption<LifeEventKind>(LifeEventKind.Success, 18),
            new WeightedOption<LifeEventKind>(LifeEventKind.SpiritualCalling, 24)
        });
        return prior;
    }

    private static PopulationPrior Base(string name, int attitudeMean, SocialClass socialClass, WealthTier wealthTier, EducationTier educationTier, OccupationClass occupationClass)
    {
        var prior = new PopulationPrior
        {
            Name = name,
            AttitudeMean = attitudeMean,
            SocialClass = socialClass,
            WealthTier = wealthTier,
            EducationTier = educationTier,
            OccupationClass = occupationClass
        };

        AddAttachments(prior, (AttachmentStyle.Secure, 30), (AttachmentStyle.Avoidant, 20), (AttachmentStyle.Anxious, 20), (AttachmentStyle.Disorganized, 10));
        AddMorals(prior, (MoralOrientation.Duty, 20), (MoralOrientation.Care, 18), (MoralOrientation.Justice, 14), (MoralOrientation.Loyalty, 14), (MoralOrientation.Pragmatism, 12), (MoralOrientation.Liberty, 8), (MoralOrientation.Purity, 8));
        SeedCommonTraitMeans(prior);
        SeedCommonMotiveMeans(prior);
        SeedCommonDefenseMeans(prior);
        SeedCommonStateMeans(prior);
        SeedCommonSocioMeans(prior);
        return prior;
    }

    private static void SeedCommonTraitMeans(PopulationPrior prior)
    {
        foreach (var trait in Enum.GetValues<HumanTrait>())
        {
            prior.TraitMeans[trait] = 50f;
        }
    }

    private static void SeedCommonMotiveMeans(PopulationPrior prior)
    {
        foreach (var motive in Enum.GetValues<MotiveType>())
        {
            prior.MotiveMeans[motive] = 40f;
        }
    }

    private static void SeedCommonDefenseMeans(PopulationPrior prior)
    {
        foreach (var defense in Enum.GetValues<DefenseMechanism>())
        {
            prior.DefenseMeans[defense] = 25f;
        }
    }

    private static void SeedCommonStateMeans(PopulationPrior prior)
    {
        prior.StateMeans["RecoveryRate"] = 52;
        prior.StateMeans["TraumaActivation"] = 18;
        prior.StateMeans["ShameSensitivity"] = 48;
        prior.StateMeans["GuiltSensitivity"] = 50;
        prior.StateMeans["FearThreshold"] = 55;
        prior.StateMeans["AngerThreshold"] = 48;
        prior.StateMeans["ControlNeed"] = 50;
        prior.StateMeans["AttachmentSecurity"] = 52;
        prior.StateMeans["ObsessionRisk"] = 32;
        prior.StateMeans["DissociationRisk"] = 22;
        prior.StateMeans["ImpulseControl"] = 54;
        prior.StateMeans["SocialSupportAccess"] = 52;
        prior.StateMeans["RoutineStability"] = 50;
        prior.StateMeans["InsightCapacity"] = 50;
        prior.StateMeans["DetailObservation"] = 52;
        prior.StateMeans["PatternBias"] = 50;
        prior.StateMeans["MemoryIntegrity"] = 52;
        prior.StateMeans["TimelineDiscipline"] = 52;
        prior.StateMeans["HonestyUrge"] = 56;
        prior.StateMeans["DeceptionSkill"] = 42;
        prior.StateMeans["SecrecyLoad"] = 18;
        prior.StateMeans["EvidencePanic"] = 18;
        prior.StateMeans["RumorSusceptibility"] = 28;
        prior.StateMeans["Suggestibility"] = 26;
        prior.StateMeans["ConfessionThreshold"] = 58;
        prior.StateMeans["HarmThreshold"] = 70;
        prior.StateMeans["CleanupCompetence"] = 46;
        prior.StateMeans["AlibiStability"] = 52;
        prior.StateMeans["ContradictionTolerance"] = 40;
        prior.StateMeans["MaskIntegrity"] = 68;
    }

    private static void SeedCommonSocioMeans(PopulationPrior prior)
    {
        prior.SocioMeans["SocialCapital"] = 50;
        prior.SocioMeans["CulturalCapital"] = 50;
        prior.SocioMeans["ResourceSecurity"] = 50;
        prior.SocioMeans["UpwardMobilityBelief"] = 50;
        prior.SocioMeans["ClassAnxiety"] = 38;
        prior.SocioMeans["StatusThreatSensitivity"] = 48;
        prior.SocioMeans["InstitutionalTrust"] = 50;
        prior.SocioMeans["AuthorityDeference"] = 48;
        prior.SocioMeans["ScarcityMindset"] = 30;
        prior.SocioMeans["ReputationDependence"] = 52;
        prior.SocioMeans["CommunityEmbeddedness"] = 50;
        prior.SocioMeans["OutGroupSuspicion"] = 26;
        prior.SocioMeans["InGroupPreference"] = 54;
        prior.SocioMeans["ClassSolidarity"] = 52;
        prior.SocioMeans["Elitism"] = 24;
        prior.SocioMeans["MoralTraditionalism"] = 50;
        prior.SocioMeans["Cosmopolitanism"] = 50;
    }

    private static void ApplyCommonDomesticTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Duty] = 72;
        prior.TraitMeans[HumanTrait.Discipline] = 76;
        prior.TraitMeans[HumanTrait.Loyalty] = 68;
        prior.TraitMeans[HumanTrait.Conformity] = 64;
        prior.TraitMeans[HumanTrait.Independence] = 38;
        prior.TraitMeans[HumanTrait.Honesty] = 60;
    }

    private static void ApplyCommonOrderTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Discipline] = 80;
        prior.TraitMeans[HumanTrait.NeedForControl] = 80;
        prior.TraitMeans[HumanTrait.Rationality] = 72;
        prior.TraitMeans[HumanTrait.Conformity] = 62;
        prior.TraitMeans[HumanTrait.Dominance] = 70;
        prior.DefenseMeans[DefenseMechanism.Coercion] = 54;
        prior.DefenseMeans[DefenseMechanism.Rationalization] = 52;
    }

    private static void ApplyCommonEliteTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.StatusSensitivity] = 72;
        prior.TraitMeans[HumanTrait.SocialMasking] = 70;
        prior.TraitMeans[HumanTrait.Materialism] = 58;
        prior.TraitMeans[HumanTrait.Charisma] = 62;
    }

    private static void ApplyCommonAnalystTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Rationality] = 80;
        prior.TraitMeans[HumanTrait.Curiosity] = 72;
        prior.TraitMeans[HumanTrait.Patience] = 72;
        prior.DefenseMeans[DefenseMechanism.Intellectualization] = 70;
        prior.DefenseMeans[DefenseMechanism.Rationalization] = 52;
    }

    private static void ApplyCommonWorkingTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Resilience] = 76;
        prior.TraitMeans[HumanTrait.Duty] = 64;
        prior.TraitMeans[HumanTrait.Materialism] = 44;
        prior.TraitMeans[HumanTrait.StatusSensitivity] = 56;
        prior.TraitMeans[HumanTrait.Independence] = 62;
    }

    private static void ApplyCommonCuriousTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Curiosity] = 82;
        prior.TraitMeans[HumanTrait.Flexibility] = 68;
        prior.TraitMeans[HumanTrait.Independence] = 64;
        prior.TraitMeans[HumanTrait.Conformity] = 32;
    }

    private static void ApplyCommonCareTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Empathy] = 78;
        prior.TraitMeans[HumanTrait.Compassion] = 82;
        prior.TraitMeans[HumanTrait.Warmth] = 72;
        prior.DefenseMeans[DefenseMechanism.Appeasement] = 52;
        prior.DefenseMeans[DefenseMechanism.Confession] = 34;
    }

    private static void ApplyCommonCreativeTraitMeans(PopulationPrior prior)
    {
        prior.TraitMeans[HumanTrait.Creativity] = 84;
        prior.TraitMeans[HumanTrait.Flexibility] = 74;
        prior.TraitMeans[HumanTrait.Traditionalism] = 24;
        prior.TraitMeans[HumanTrait.Curiosity] = 70;
    }

    private static void AddFunctions(PopulationPrior prior, params (CognitiveFunction value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.DominantFunctionWeights.Add(new WeightedOption<CognitiveFunction>(value, weight));
        }
    }

    private static void AddArchetypes(PopulationPrior prior, params (PersonaArchetype value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.PersonaWeights.Add(new WeightedOption<PersonaArchetype>(value, weight));
        }
    }

    private static void AddWounds(PopulationPrior prior, params (WoundArchetype value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.WoundWeights.Add(new WeightedOption<WoundArchetype>(value, weight));
        }
    }

    private static void AddCrises(PopulationPrior prior, params (CrisisArchetype value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.CrisisWeights.Add(new WeightedOption<CrisisArchetype>(value, weight));
        }
    }

    private static void AddAttachments(PopulationPrior prior, params (AttachmentStyle value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.AttachmentWeights.Add(new WeightedOption<AttachmentStyle>(value, weight));
        }
    }

    private static void AddMorals(PopulationPrior prior, params (MoralOrientation value, float weight)[] weights)
    {
        foreach (var (value, weight) in weights)
        {
            prior.MoralWeights.Add(new WeightedOption<MoralOrientation>(value, weight));
        }
    }
}
