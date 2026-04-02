namespace GameDev.NpcMind.Core.Models;

public sealed class MemoryLedger
{
    public List<MemoryRecord> Records { get; set; } = new();

    public void Add(MemoryRecord record) => Records.Add(record);

    public IEnumerable<MemoryRecord> GetMostSalient(int count = 5, Func<MemoryRecord, bool>? filter = null)
    {
        var query = Records.AsEnumerable();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        return query
            .OrderByDescending(record => record.EmotionalWeight + record.Rehearsal - record.Suppression - (record.Distortion * 0.25f))
            .Take(count);
    }

    public void Rehearse(string recordId, float amount)
    {
        var record = Records.FirstOrDefault(candidate => candidate.Id.Equals(recordId, StringComparison.OrdinalIgnoreCase));
        if (record is null)
        {
            return;
        }

        record.Rehearsal = Math.Clamp(record.Rehearsal + amount, 0f, 100f);
        record.Distortion = Math.Clamp(record.Distortion + (amount * 0.15f), 0f, 100f);
    }
}
