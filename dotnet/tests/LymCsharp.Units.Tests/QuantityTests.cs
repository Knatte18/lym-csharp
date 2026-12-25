using LymCsharp.Units;

namespace LymCsharp.Units.Tests;

[SetCulture("")]
public class QuantityTests
{
    [TestCase(1.0, 100.0)]
    [TestCase(2.5, 250.0)]
    [TestCase(0.0, 0.0)]
    public void BarToKilopascal(double bar, double expectedKpa)
    {
        var quantity = new Quantity(bar, UnitCatalog.Bar);

        Assert.Multiple(() =>
        {
            Assert.That(quantity.ConvertTo(UnitCatalog.Kilopascal).Value, Is.EqualTo(expectedKpa).Within(1e-9));
            Assert.That(quantity.ValueIn(UnitCatalog.Kilopascal), Is.EqualTo(expectedKpa).Within(1e-9));
        });
    }

    [Test]
    public void PsiToPascal()
    {
        var result = new Quantity(1.0, UnitCatalog.Psi).ConvertTo(UnitCatalog.Pascal);

        Assert.That(result.Value, Is.EqualTo(6894.757293168).Within(1e-6));
    }

    [Test]
    public void FootToMillimetre()
    {
        var result = new Quantity(1.0, UnitCatalog.Foot).ConvertTo(UnitCatalog.Millimetre);

        Assert.That(result.Value, Is.EqualTo(304.8).Within(1e-9));
    }

    [Test]
    public void InchToMetre()
    {
        var result = new Quantity(10.0, UnitCatalog.Inch).ConvertTo(UnitCatalog.Metre);

        Assert.That(result.Value, Is.EqualTo(0.254).Within(1e-12));
    }

    [TestCase(60.0, "l/min", 1.0)]
    [TestCase(36.0, "m3/h", 10.0)]
    public void FlowToLitrePerSecond(double value, string symbol, double expectedLitresPerSecond)
    {
        var result = new Quantity(value, UnitRegistry.Find(symbol)).ConvertTo(UnitCatalog.LitrePerSecond);

        Assert.That(result.Value, Is.EqualTo(expectedLitresPerSecond).Within(1e-9));
    }

    [Test]
    public void ConvertingAcrossDimensionsThrows()
    {
        var quantity = new Quantity(1.0, UnitCatalog.Bar);

        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => quantity.ConvertTo(UnitCatalog.Metre));
            Assert.Throws<InvalidOperationException>(() => quantity.ValueIn(UnitCatalog.Metre));
        });
    }

    [Test]
    public void RoundTripKeepsValue()
    {
        var start = new Quantity(3.7, UnitCatalog.Psi);

        var back = start.ConvertTo(UnitCatalog.Bar).ConvertTo(UnitCatalog.Psi);

        Assert.That(back.Value, Is.EqualTo(3.7).Within(1e-9));
    }

    [Test]
    public void ToStringShowsValueAndSymbol()
    {
        Assert.That(new Quantity(1.5, UnitCatalog.Bar).ToString(), Is.EqualTo("1.5 bar"));
    }

    [TestCase(0.0, true)]
    [TestCase(-0.0, true)]
    [TestCase(1.5, false)]
    [TestCase(-1e-12, false)]
    public void IsZeroHoldsOnlyForAZeroValue(double value, bool expected)
    {
        Assert.That(new Quantity(value, UnitCatalog.Bar).IsZero, Is.EqualTo(expected));
    }

    [TestCase(-1.5, true)]
    [TestCase(-1e-12, true)]
    [TestCase(0.0, false)]
    [TestCase(-0.0, false)]
    [TestCase(1.5, false)]
    public void IsNegativeHoldsOnlyForAValueBelowZero(double value, bool expected)
    {
        Assert.That(new Quantity(value, UnitCatalog.Psi).IsNegative, Is.EqualTo(expected));
    }

    private static IEnumerable<TestCaseData> ParseCases()
    {
        yield return new TestCaseData("1.5 bar", new Quantity(1.5, UnitCatalog.Bar));
        yield return new TestCaseData("7.2 l/min", new Quantity(7.2, UnitCatalog.LitrePerMinute));
    }

    [TestCaseSource(nameof(ParseCases))]
    public void ParseReadsValueAndUnit(string text, Quantity expected)
    {
        Assert.That(Quantity.Parse(text), Is.EqualTo(expected));
    }

    [Test]
    public void ParseReadsBackToStringOutput()
    {
        var quantity = new Quantity(3.25, UnitCatalog.Psi);

        Assert.That(Quantity.Parse(quantity.ToString()), Is.EqualTo(quantity));
    }

    [Test]
    public void ParsingUnknownSymbolThrows()
    {
        Assert.Throws<KeyNotFoundException>(() => Quantity.Parse("1.5 furlong"));
    }

    [TestCase("1.5bar")]
    [TestCase("abc bar")]
    [TestCase("1,5 bar")]
    public void ParsingTextThatCannotBeSplitOrReadThrows(string text)
    {
        Assert.Throws<FormatException>(() => Quantity.Parse(text));
    }

    // SetCulture changes process-global state for the test's duration.
    [Test]
    [SetCulture("de-DE")]
    public void ParseReadsTheCurrentCulturesDecimalSeparator()
    {
        var quantity = new Quantity(3.25, UnitCatalog.Psi);

        Assert.Multiple(() =>
        {
            Assert.That(Quantity.Parse(quantity.ToString()), Is.EqualTo(quantity));
            Assert.Throws<FormatException>(() => Quantity.Parse("1.5 bar"));
        });
    }

    [Test]
    public void LinearUnitConvertsToAndFromBase()
    {
        var unit = new LinearUnit("x", Dimension.Length, 4.0);

        Assert.Multiple(() =>
        {
            Assert.That(unit.ToBase(2.0), Is.EqualTo(8.0));
            Assert.That(unit.FromBase(8.0), Is.EqualTo(2.0));
        });
    }
}
