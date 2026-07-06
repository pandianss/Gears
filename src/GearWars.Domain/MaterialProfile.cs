namespace GearWars.Domain;

/// <summary>
/// Authored, data-driven material curve for a gear's structural material.
/// ALL thermal and damage behavior is tunable through these fields; no
/// real-world physical constants are baked into the simulation code. Immutable.
/// <para>Temperatures are in an abstract, authored unit (call it "thermal units",
/// TU) rather than kelvin/celsius so designers can tune freely. The simulation
/// never assumes a specific real-world scale.</para>
/// </summary>
public readonly struct MaterialProfile
{
    /// <summary>
    /// Ambient / environmental temperature (TU) toward which a sector relaxes
    /// via environmental exchange when no friction is applied.
    /// </summary>
    public readonly double AmbientTemperature;

    /// <summary>
    /// Hard lower bound on sector temperature (TU). Temperature is clamped so it
    /// never falls below this authored floor.
    /// </summary>
    public readonly double MinTemperature;

    /// <summary>
    /// Hard upper bound on sector temperature (TU). The bounded material curve:
    /// temperature is clamped so it never exceeds this authored ceiling.
    /// </summary>
    public readonly double MaxTemperature;

    /// <summary>
    /// Temperature (TU) at or above which the gear is considered overheated,
    /// which slows kinetic-energy regeneration and grinding behavior.
    /// </summary>
    public readonly double OverheatThreshold;

    /// <summary>
    /// Heat-generation efficiency factor (η, dimensionless). Scales friction heat
    /// ΔQ = η·μ·Fn·|vt|·Δt into temperature units. Fully authored/tunable.
    /// </summary>
    public readonly double HeatEfficiency;

    /// <summary>
    /// Coefficient of friction (μ, dimensionless) used in the friction-heat term.
    /// </summary>
    public readonly double FrictionCoefficient;

    /// <summary>
    /// Continuous self-dissipation rate (per second). Fraction of the
    /// above-ambient temperature shed each second by the material itself.
    /// </summary>
    public readonly double DissipationRate;

    /// <summary>
    /// Environmental exchange rate (per second) with the arena ambient. Fraction
    /// of the gap to <see cref="AmbientTemperature"/> closed each second.
    /// </summary>
    public readonly double EnvironmentalExchangeRate;

    /// <summary>
    /// Impact energy (in the abstract damage-energy unit) that removes one full
    /// unit of integrity at a perfectly normal (head-on) impact. Larger = tougher.
    /// </summary>
    public readonly double IntegrityEnergyToDestroy;

    /// <summary>
    /// Effective-energy threshold above which a single impact strips one tooth.
    /// Every whole multiple of this value strips one additional tooth.
    /// </summary>
    public readonly double ToothLossEnergyThreshold;

    /// <summary>Constructs an immutable material profile.</summary>
    public MaterialProfile(
        double ambientTemperature,
        double minTemperature,
        double maxTemperature,
        double overheatThreshold,
        double heatEfficiency,
        double frictionCoefficient,
        double dissipationRate,
        double environmentalExchangeRate,
        double integrityEnergyToDestroy,
        double toothLossEnergyThreshold)
    {
        AmbientTemperature = ambientTemperature;
        MinTemperature = minTemperature;
        MaxTemperature = maxTemperature;
        OverheatThreshold = overheatThreshold;
        HeatEfficiency = heatEfficiency;
        FrictionCoefficient = frictionCoefficient;
        DissipationRate = dissipationRate;
        EnvironmentalExchangeRate = environmentalExchangeRate;
        IntegrityEnergyToDestroy = integrityEnergyToDestroy;
        ToothLossEnergyThreshold = toothLossEnergyThreshold;
    }

    /// <summary>
    /// A reasonable default steel-like profile for tests and examples. These are
    /// authored tuning values, not physical constants.
    /// </summary>
    public static MaterialProfile DefaultSteel => new MaterialProfile(
        ambientTemperature: 20.0,
        minTemperature: 20.0,
        maxTemperature: 1000.0,
        overheatThreshold: 700.0,
        heatEfficiency: 0.5,
        frictionCoefficient: 0.4,
        dissipationRate: 0.30,
        environmentalExchangeRate: 0.10,
        integrityEnergyToDestroy: 1000.0,
        toothLossEnergyThreshold: 150.0);
}
