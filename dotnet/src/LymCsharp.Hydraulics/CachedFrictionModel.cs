using Microsoft.Extensions.Caching.Memory;

namespace LymCsharp.Hydraulics;

/// <summary>
/// Remembers an inner friction model's factor for each exact Reynolds number and relative roughness at 2300 and above,
/// so a repeated flow skips the turbulent formula and returns the same value the inner model gave.
/// Below 2300 every call goes to the inner model, since the laminar factor costs less than a lookup.
/// The Reynolds number must be above zero.
/// Safe to share across threads.
/// Holds at most 4096 factors, so after more distinct flows than that a repeated flow may reach the inner model again.
/// </summary>
public sealed class CachedFrictionModel(IFrictionModel inner) : IFrictionModel
{
    private const double LaminarLimit = 2300;

    private const int MaximumFactorCount = 4096;

    private readonly MemoryCache factors = new(new MemoryCacheOptions { SizeLimit = MaximumFactorCount });

    /// <inheritdoc/>
    public double FrictionFactor(double reynolds, double relativeRoughness)
    {
        if (reynolds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reynolds), "Reynolds number must be positive.");
        }

        if (reynolds < LaminarLimit)
        {
            return inner.FrictionFactor(reynolds, relativeRoughness);
        }

        object key = (reynolds, relativeRoughness);
        if (factors.TryGetValue(key, out double cachedFactor))
        {
            return cachedFactor;
        }

        var factor = inner.FrictionFactor(reynolds, relativeRoughness);
        factors.Set(key, factor, new MemoryCacheEntryOptions { Size = 1 });
        return factor;
    }
}
