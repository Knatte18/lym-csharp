// QuantityRecord.cs defines the flat, serialisable form of a quantity.

namespace LymCsharp.Units;

/// <summary>A quantity as plain data: its value and the symbol of the unit the value is in.</summary>
public sealed record QuantityRecord(double Value, string UnitSymbol);
