using LymCsharp.Units;

namespace LymCsharp.Hydraulics;

/// <summary>A circular pipe section.</summary>
public sealed record Pipe(double DiameterMetres, double LengthMetres, double RoughnessMetres)
{
    public double AreaSquareMetres => Math.PI * DiameterMetres * DiameterMetres / 4.0;

    /// <summary>Creates a pipe from its diameter, length and wall roughness, each in any unit of length.</summary>
    public static Pipe From(Quantity diameter, Quantity length, Quantity roughness)
    {
        return new Pipe(
            diameter.ValueIn(UnitCatalog.Metre),
            length.ValueIn(UnitCatalog.Metre),
            roughness.ValueIn(UnitCatalog.Metre));
    }
}
