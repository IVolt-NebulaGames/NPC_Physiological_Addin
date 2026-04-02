using GameDev.NpcMind.Core.Domain;

namespace GameDev.NpcMind.Core.Models;

public sealed class MotiveProfile
{
    private readonly Dictionary<MotiveType, float> _values;

    public MotiveProfile(float baseline = 35f)
    {
        _values = Enum.GetValues<MotiveType>().ToDictionary(motive => motive, _ => Math.Clamp(baseline, 0f, 100f));
    }

    public float this[MotiveType motive]
    {
        get => _values.TryGetValue(motive, out var value) ? value : 0f;
        set => _values[motive] = Math.Clamp(value, 0f, 100f);
    }

    public IReadOnlyDictionary<MotiveType, float> Values => _values;

    public MotiveProfile Clone()
    {
        var clone = new MotiveProfile();
        foreach (var pair in _values)
        {
            clone[pair.Key] = pair.Value;
        }

        return clone;
    }
}
