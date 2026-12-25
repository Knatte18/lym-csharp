// UnitRegistryTests.cs holds the unit conversion tests that are too slow for the everyday test run.

using LymCsharp.Units;

namespace LymCsharp.Units.SlowTests;

public class UnitRegistryTests
{
    [Test]
    [Category("Slow")]
    public void EveryUnitRoundTripsAcrossManyValues()
    {
        foreach (var unit in UnitCatalog.All)
        {
            for (var i = 1; i <= 200_000; i++)
            {
                var value = i * 0.37;
                var back = unit.FromBase(unit.ToBase(value));
                Assert.That(back, Is.EqualTo(value).Within(1e-6));
            }
        }
    }
}
