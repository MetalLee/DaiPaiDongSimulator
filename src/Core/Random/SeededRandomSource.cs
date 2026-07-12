namespace NightHongKong.Core.Randomness;

public sealed class SeededRandomSource : IRandomSource
{
    private const double UnitDoubleScale = 1.0 / (1UL << 53);
    private readonly object _gate = new();
    private ulong _state;

    public SeededRandomSource(long seed)
    {
        Seed = seed;
        _state = unchecked((ulong)seed);
    }

    public long Seed { get; }

    public int NextInt(int minimumInclusive, int maximumExclusive)
    {
        if (minimumInclusive >= maximumExclusive)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumExclusive),
                maximumExclusive,
                "Maximum must be greater than minimum.");
        }

        lock (_gate)
        {
            var range = (ulong)((long)maximumExclusive - minimumInclusive);
            var rejectionThreshold = unchecked(0UL - range) % range;
            ulong value;
            do
            {
                value = NextUInt64();
            }
            while (value < rejectionThreshold);

            var result = (long)minimumInclusive + (long)(value % range);
            return checked((int)result);
        }
    }

    public double NextUnitDouble()
    {
        lock (_gate)
        {
            return (NextUInt64() >> 11) * UnitDoubleScale;
        }
    }

    private ulong NextUInt64()
    {
        _state += 0x9E3779B97F4A7C15UL;
        var value = _state;
        value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
        value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
        return value ^ (value >> 31);
    }
}
