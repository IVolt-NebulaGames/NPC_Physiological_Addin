using GameDev.NpcMind.Core.Domain;
using GameDev.NpcMind.Core.Engine;
using GameDev.NpcMind.Core.Models;
using GameDev.NpcMind.Core.Presets;
using GameDev.NpcMind.Core.Serialization;

var cast = MysteryCastFactory.CreateClosedCircleEstateCast();
var scene = new SceneContext
{
    SceneId = "grand-dinner-accusation",
    SceneType = SceneType.Accusation,
    IsPublic = true,
    SocialDensity = 86f,
    EvidencePressure = 72f,
    AuthorityPresence = 64f,
    ViolenceOpportunity = 18f,
    EconomicScarcityCue = 24f,
    StatusCompetition = 78f,
    SymbolicIntensity = 58f,
    Safety = 36f,
    GroupTension = 84f,
    CrowdFear = 62f,
    CrowdAnger = 56f,
    GroupthinkPressure = 60f,
    GossipVolume = 74f,
    MoralJudgmentClimate = 82f,
    PhysicalConfinement = 68f,
    LightingOppression = 44f,
    WeatherStress = 30f,
    PresentNpcIds = cast.Select(npc => npc.Id).ToList()
};

var investigator = new SocialSignalProfile
{
    DisplayName = "Player Investigator",
    Role = "Independent detective",
    WarmthSignal = 58f,
    CompetenceSignal = 82f,
    AuthoritySignal = 68f,
    ApparentStatus = 56f,
    WealthDisplay = 42f,
    VulnerabilitySignal = 18f,
    ThreatSignal = 64f,
    FamiliaritySignal = 20f,
    IntimacySignal = 10f,
    InGroupSimilarity = 34f,
    MoralCredibility = 80f,
    UnpredictabilitySignal = 36f,
    SuspicionSignal = 70f,
    HelpfulnessSignal = 62f,
    ReputationSignal = 74f
};

var engine = new NpcSimulationEngine();
var results = cast.Select(npc => engine.Step(npc, scene, investigator)).ToList();

Console.WriteLine("=== Jungian NPC Mystery Cast ===");
Console.WriteLine($"Cast size: {cast.Count}");
Console.WriteLine();
Console.WriteLine("Name                 State            Intention          Reaction             Instability  SelfCorrect  HarmRisk");
Console.WriteLine(new string('-', 110));

foreach (var result in results)
{
    Console.WriteLine($"{result.NpcName,-20} {result.Evaluation.StateBand,-16} {result.SelectedIntention.Intent,-18} {result.Reaction.PrimaryReaction,-20} {result.Evaluation.Instability,10:F1} {result.Evaluation.SelfCorrectionPotential,12:F1} {result.Evaluation.HarmRisk,9:F1}");
}

Console.WriteLine();
Console.WriteLine("=== Detailed Top 3 Intentions per NPC ===");
foreach (var result in results)
{
    Console.WriteLine();
    Console.WriteLine($"[{result.NpcName}] {result.ExtremeState}");
    Console.WriteLine($"  Self-correction: {result.SelfCorrectionMode} {(result.SelfCorrectionBlocked ? "(blocked)" : "")}");
    Console.WriteLine($"  Flags: {(result.Evaluation.Flags.Count == 0 ? "none" : string.Join(", ", result.Evaluation.Flags))}");
    foreach (var candidate in result.TopIntentions.Take(3))
    {
        Console.WriteLine($"    - {candidate.Intent,-16} score {candidate.Score,6:F1} | tone {candidate.Tone,-11} | {candidate.Rationale}");
    }
}

var outputRoot = Path.Combine(AppContext.BaseDirectory, "sample-output");
JsonPresetWriter.WriteCast(Path.Combine(outputRoot, "closed-circle-cast.json"), cast);
JsonPresetWriter.WriteSimulationResults(Path.Combine(outputRoot, "grand-dinner-accusation.json"), results);

Console.WriteLine();
Console.WriteLine($"JSON exports written to: {outputRoot}");
Console.WriteLine("Use the core library directly inside your game loop to call NpcSimulationEngine.Step(...) per scene or interaction.");
