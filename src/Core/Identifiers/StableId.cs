namespace NightHongKong.Core.Identifiers;

public readonly record struct StableId
{
    public StableId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Stable ID cannot be empty.", nameof(value));
        }

        Value = value;
    }

    public Guid Value { get; }

    public bool IsEmpty => Value == Guid.Empty;

    public static StableId Parse(string text)
    {
        if (!TryParse(text, out var id))
        {
            throw new FormatException("Stable ID must be a non-empty GUID.");
        }

        return id;
    }

    public static bool TryParse(string? text, out StableId id)
    {
        if (Guid.TryParse(text, out var value) && value != Guid.Empty)
        {
            id = new StableId(value);
            return true;
        }

        id = default;
        return false;
    }

    public override string ToString() => Value.ToString("N");
}
