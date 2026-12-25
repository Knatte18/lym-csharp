// PipeFlowSolutionStore.cs keeps pipe flow results in an SQLite database, each under a name.

using LymCsharp.Hydraulics;
using Microsoft.Data.Sqlite;

namespace LymCsharp.Reporting;

/// <summary>
/// A set of named pipe flow results in an SQLite database, with at most one result per name.
/// Names are case-sensitive.
/// The store holds one open connection until it is disposed, so an in-memory database lives as long as its store.
/// </summary>
public sealed class PipeFlowSolutionStore : IDisposable
{
    private readonly SqliteConnection connection;

    /// <summary>
    /// Opens the database the SQLite connection string names and creates the table for the results when it is missing.
    /// </summary>
    public PipeFlowSolutionStore(string connectionString)
    {
        connection = new SqliteConnection(connectionString);
        try
        {
            connection.Open();
            CreateTableWhenMissing();
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Saves a result under a name, in place of any result already saved under it.
    /// No number in the result may be NaN.
    /// </summary>
    public void Save(string name, PipeFlowSolution solution)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT OR REPLACE INTO pipe_flow_solution
                (name, velocity_metres_per_second, reynolds, regime, friction_factor, pressure_drop_pascals)
            VALUES ($name, $velocity, $reynolds, $regime, $frictionFactor, $pressureDrop)
            """;
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$velocity", solution.VelocityMetresPerSecond);
        command.Parameters.AddWithValue("$reynolds", solution.Reynolds);
        command.Parameters.AddWithValue("$regime", solution.Regime.ToString());
        command.Parameters.AddWithValue("$frictionFactor", solution.FrictionFactor);
        command.Parameters.AddWithValue("$pressureDrop", solution.PressureDropPascals);
        command.ExecuteNonQuery();
    }

    /// <summary>Returns the result saved under a name, or null when there is none.</summary>
    public PipeFlowSolution? Find(string name)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT velocity_metres_per_second, reynolds, regime, friction_factor, pressure_drop_pascals
            FROM pipe_flow_solution
            WHERE name = $name
            """;
        command.Parameters.AddWithValue("$name", name);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new PipeFlowSolution(
            VelocityMetresPerSecond: reader.GetDouble(0),
            Reynolds: reader.GetDouble(1),
            Regime: Enum.Parse<FlowRegime>(reader.GetString(2)),
            FrictionFactor: reader.GetDouble(3),
            PressureDropPascals: reader.GetDouble(4));
    }

    /// <inheritdoc/>
    public void Dispose() => connection.Dispose();

    /// <summary>Creates the table for the results when the database does not hold it.</summary>
    private void CreateTableWhenMissing()
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS pipe_flow_solution (
                name TEXT NOT NULL PRIMARY KEY,
                velocity_metres_per_second REAL NOT NULL,
                reynolds REAL NOT NULL,
                regime TEXT NOT NULL,
                friction_factor REAL NOT NULL,
                pressure_drop_pascals REAL NOT NULL
            )
            """;
        command.ExecuteNonQuery();
    }
}
