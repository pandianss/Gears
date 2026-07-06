using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Outcome of applying a single impact to a sector. Value type; carries the
/// updated sector plus the discrete changes a caller may turn into events.
/// </summary>
public readonly struct SectorDamageResult
{
    /// <summary>The sector after damage was applied.</summary>
    public readonly Sector Sector;

    /// <summary>Integrity removed by this impact (>= 0).</summary>
    public readonly double IntegrityLost;

    /// <summary>Number of teeth stripped by this impact.</summary>
    public readonly int TeethLost;

    /// <summary>True if this impact newly exposed the sector core.</summary>
    public readonly bool NewlyExposed;

    /// <summary>True if this impact destroyed the sector (integrity reached 0).</summary>
    public readonly bool NewlyDestroyed;

    /// <summary>Constructs a damage result.</summary>
    public SectorDamageResult(
        Sector sector,
        double integrityLost,
        int teethLost,
        bool newlyExposed,
        bool newlyDestroyed)
    {
        Sector = sector;
        IntegrityLost = integrityLost;
        TeethLost = teethLost;
        NewlyExposed = newlyExposed;
        NewlyDestroyed = newlyDestroyed;
    }
}

/// <summary>
/// Pure, order-stable impact damage model. Impact damage is derived from
/// effective impulse/energy, attack angle, and current sector condition, then
/// applied as integrity loss, tooth loss, and exposure at authored thresholds.
/// <para>Deterministic and allocation-free: no LINQ, no RNG, no wall-clock.
/// Given the same inputs it always yields the same result.</para>
/// </summary>
public static class SectorDamageSystem
{
    /// <summary>Integrity at or below which the core becomes exposed.</summary>
    public const double ExposureIntegrityThreshold = 0.25;

    /// <summary>Integrity below <c>Healthy</c>: worn tier boundary.</summary>
    public const double WornIntegrityThreshold = 0.75;

    /// <summary>Integrity below <c>Worn</c>: critical tier boundary.</summary>
    public const double CriticalIntegrityThreshold = 0.40;

    /// <summary>
    /// Computes the effective impact energy transferred to a sector.
    /// <para>Effective energy = ½·impulse·relativeSpeed·cos²(attackAngle). The
    /// impulse·speed product approximates transferred energy; the cos² angle
    /// factor makes head-on hits (angle 0) transfer full energy and glancing
    /// hits (angle → π/2) transfer little. Guarded (defended) impacts multiply
    /// by <paramref name="guardFactor"/> in [0,1].</para>
    /// </summary>
    /// <param name="impact">The impact descriptor (impulse, speed, angle in radians).</param>
    /// <param name="guardFactor">
    /// Damage multiplier from an active guard; 1.0 = no guard, e.g. 0.4 = 60% reduction.
    /// </param>
    public static double EffectiveEnergy(in ImpactCommand impact, double guardFactor)
    {
        double cos = System.Math.Cos(impact.AttackAngle);
        double angleFactor = cos * cos; // cos^2, always in [0,1] and non-negative.
        double gf = guardFactor < 0.0 ? 0.0 : (guardFactor > 1.0 ? 1.0 : guardFactor);
        double energy = 0.5 * impact.Impulse * impact.RelativeSpeed * angleFactor * gf;
        return energy < 0.0 ? 0.0 : energy;
    }

    /// <summary>
    /// Applies an impact to a sector deterministically, returning the updated
    /// sector and the discrete changes (integrity/teeth/exposure/destruction).
    /// </summary>
    /// <param name="sector">The sector being struck.</param>
    /// <param name="impact">The impact descriptor.</param>
    /// <param name="material">Authored material curve (thresholds/toughness).</param>
    /// <param name="guardFactor">Guard damage multiplier in [0,1]; 1.0 if not guarding.</param>
    public static SectorDamageResult Apply(
        in Sector sector,
        in ImpactCommand impact,
        in MaterialProfile material,
        double guardFactor)
    {
        if (sector.IsDestroyed)
        {
            // Already destroyed: no further change (order-stable, idempotent).
            return new SectorDamageResult(sector, 0.0, 0, false, false);
        }

        double energy = EffectiveEnergy(in impact, guardFactor);

        // Integrity loss scales with energy relative to the authored toughness.
        double toughness = material.IntegrityEnergyToDestroy;
        double integrityLoss = toughness > 0.0 ? energy / toughness : 1.0;

        double oldIntegrity = sector.Integrity;
        double newIntegrity = oldIntegrity - integrityLoss;
        if (newIntegrity < 0.0)
        {
            newIntegrity = 0.0;
        }

        double actualIntegrityLost = oldIntegrity - newIntegrity;

        // Tooth loss: one tooth per whole multiple of the authored energy threshold.
        int teethLost = 0;
        byte newTeeth = sector.TeethRemaining;
        if (sector.TeethRemaining > 0 && material.ToothLossEnergyThreshold > 0.0)
        {
            int lost = (int)(energy / material.ToothLossEnergyThreshold);
            if (lost > sector.TeethRemaining)
            {
                lost = sector.TeethRemaining;
            }

            teethLost = lost;
            newTeeth = (byte)(sector.TeethRemaining - lost);
        }

        // Exposure: at/below the exposure integrity threshold, or destroyed.
        bool wasExposed = sector.Exposed;
        bool nowExposed = wasExposed
            || newIntegrity <= ExposureIntegrityThreshold
            || newIntegrity <= 0.0;
        bool newlyExposed = nowExposed && !wasExposed;

        bool newlyDestroyed = newIntegrity <= 0.0 && oldIntegrity > 0.0;

        Sector updated = new Sector(
            newIntegrity,
            sector.Temperature,
            sector.Angle,
            sector.Mass,
            sector.Radius,
            newTeeth,
            sector.TeethMax,
            nowExposed);

        return new SectorDamageResult(updated, actualIntegrityLost, teethLost, newlyExposed, newlyDestroyed);
    }

    /// <summary>Maps a sector's integrity to a discrete condition tier.</summary>
    public static SectorConditionTier TierOf(in Sector sector)
    {
        if (sector.Integrity <= 0.0)
        {
            return SectorConditionTier.Destroyed;
        }

        if (sector.Integrity < CriticalIntegrityThreshold)
        {
            return SectorConditionTier.Critical;
        }

        if (sector.Integrity < WornIntegrityThreshold)
        {
            return SectorConditionTier.Worn;
        }

        return SectorConditionTier.Healthy;
    }
}
