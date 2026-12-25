// PipeFlowSolutionStoreTests.cs tests the store of pipe flow results against a real in-memory SQLite database.

using LymCsharp.Hydraulics;
using LymCsharp.Reporting;

namespace LymCsharp.Hydraulics.Tests;

public class PipeFlowSolutionStoreTests
{
    [Test]
    public void FindReturnsTheSolutionLastSavedUnderTheName()
    {
        var first = new PipeFlowSolution(1.0 / 3.0, 123_456.789, FlowRegime.Turbulent, 0.0185, 98_765.4321);
        var second = new PipeFlowSolution(0.05, 3000.0, FlowRegime.Transitional, 0.04, 12.5);
        var other = new PipeFlowSolution(0.0127, 22.1, FlowRegime.Laminar, 2.9, 101.8);
        using var store = new PipeFlowSolutionStore("Data Source=:memory:");

        store.Save("main", first);
        store.Save("branch", other);
        Assert.That(store.Find("main"), Is.EqualTo(first));

        store.Save("main", second);
        Assert.Multiple(() =>
        {
            Assert.That(store.Find("main"), Is.EqualTo(second));
            Assert.That(store.Find("branch"), Is.EqualTo(other));
            Assert.That(store.Find("unknown"), Is.Null);
        });
    }
}
