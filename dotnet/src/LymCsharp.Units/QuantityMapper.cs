// QuantityMapper.cs maps quantities to their flat records.

using Riok.Mapperly.Abstractions;

namespace LymCsharp.Units;

/// <summary>Maps quantities to flat records, with method bodies generated at build time.</summary>
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class QuantityMapper
{
    /// <summary>Returns the quantity's value, in the unit it already has, with that unit's symbol.</summary>
    public static partial QuantityRecord ToRecord(this Quantity quantity);
}
