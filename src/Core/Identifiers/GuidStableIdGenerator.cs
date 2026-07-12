namespace NightHongKong.Core.Identifiers;

public sealed class GuidStableIdGenerator : IStableIdGenerator
{
    public StableId Next() => new(Guid.NewGuid());
}
