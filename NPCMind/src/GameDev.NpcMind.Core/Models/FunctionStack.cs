using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class FunctionStack
{
    public CognitiveFunction Dominant { get; set; } = CognitiveFunction.Si;
    public CognitiveFunction Auxiliary { get; set; } = CognitiveFunction.Fe;
    public CognitiveFunction Tertiary { get; set; } = CognitiveFunction.Ti;
    public CognitiveFunction Inferior { get; set; } = CognitiveFunction.Ne;

    public override string ToString() => $"{Dominant}-{Auxiliary}-{Tertiary}-{Inferior}";
}
