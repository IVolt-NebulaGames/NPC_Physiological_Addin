using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class TraitVector
{
    private readonly Dictionary<HumanTrait, float> _values;

    public TraitVector(float baseline = 50f)
    {
        _values = Enum.GetValues<HumanTrait>().ToDictionary(trait => trait, _ => Math.Clamp(baseline, 0f, 100f));
    }

    public float this[HumanTrait trait]
    {
        get => _values.TryGetValue(trait, out var value) ? value : 50f;
        set => _values[trait] = Math.Clamp(value, 0f, 100f);
    }

    public IReadOnlyDictionary<HumanTrait, float> Values => _values;

    public void Apply(HumanTrait trait, float delta)
        => this[trait] = this[trait] + delta;

    public TraitVector Clone()
    {
        var clone = new TraitVector();
        foreach (var pair in _values)
        {
            clone[pair.Key] = pair.Value;
        }

        return clone;
    }

    public static TraitVector CreateDefault(float baseline = 50f) => new(baseline);
}
