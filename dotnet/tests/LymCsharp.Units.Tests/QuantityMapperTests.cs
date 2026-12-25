// QuantityMapperTests.cs tests the generated mapping from quantities to flat records.

using LymCsharp.Units;

namespace LymCsharp.Units.Tests;

public class QuantityMapperTests
{
    private static IEnumerable<TestCaseData> QuantitiesOfDifferentUnits()
    {
        yield return new TestCaseData(new Quantity(1.5, UnitCatalog.Bar), 1.5, "bar");
        yield return new TestCaseData(new Quantity(-20.0, UnitCatalog.Millimetre), -20.0, "mm");
        yield return new TestCaseData(new Quantity(7.2, UnitCatalog.LitrePerMinute), 7.2, "l/min");
    }

    [TestCaseSource(nameof(QuantitiesOfDifferentUnits))]
    public void ToRecordKeepsTheValueAndTheUnitsSymbol(Quantity quantity, double expectedValue, string expectedSymbol)
    {
        var record = quantity.ToRecord();

        Assert.Multiple(() =>
        {
            Assert.That(record.Value, Is.EqualTo(expectedValue));
            Assert.That(record.UnitSymbol, Is.EqualTo(expectedSymbol));
        });
    }
}
