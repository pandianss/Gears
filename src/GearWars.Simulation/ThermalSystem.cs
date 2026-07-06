using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Pure, stateless thermal model. Computes the next temperature of a sector for
/// a fixed step, combining friction heat, continuous self-dissipation, and
/// environmental exchange, then clamping to the authored material curve.
/// <para>All coefficients come from the <see cref="MaterialProfile"/>; no
/// real-world physical constants are baked in.</para>
/// </summary>
public static class ThermalSystem
{
    /// <summary>
    /// Advances a sector's temperature by one step.
    /// <para>Friction heat term (per the spec):</para>
    /// <code>ΔQ = η · μ · Fn · |vt| · Δt</code>
    /// where η = <see cref="MaterialProfile.HeatEfficiency"/>,
    /// μ = <see cref="MaterialProfile.FrictionCoefficient"/>,
    /// Fn = normal force (N), |vt| = tangential slip speed (m/s),
    /// Δt = <paramref name="deltaSeconds"/>.
    /// <para>Then continuous self-dissipation sheds a fraction of the
    /// above-ambient temperature, and environmental exchange relaxes toward
    /// ambient. The result is clamped to
    /// [<see cref="MaterialProfile.MinTemperature"/>,
    /// <see cref="MaterialProfile.MaxTemperature"/>].</para>
    /// </summary>
    /// <param name="currentTemperature">Current sector temperature (TU).</param>
    /// <param name="normalForce">Contact normal force Fn (N). Non-negative.</param>
    /// <param name="tangentialSpeed">Tangential slip speed |vt| (m/s). Non-negative.</param>
    /// <param name="material">Authored material curve.</param>
    /// <param name="deltaSeconds">Fixed step length Δt (s).</param>
    /// <returns>The bounded next temperature (TU).</returns>
    public static double Step(
        double currentTemperature,
        double normalForce,
        double tangentialSpeed,
        in MaterialProfile material,
        double deltaSeconds)
    {
        double fn = normalForce < 0.0 ? 0.0 : normalForce;
        double vt = tangentialSpeed < 0.0 ? 0.0 : tangentialSpeed;

        // Friction heat input (ΔQ), scaled by efficiency into thermal units.
        double deltaQ = material.HeatEfficiency
            * material.FrictionCoefficient
            * fn
            * vt
            * deltaSeconds;

        double temp = currentTemperature + deltaQ;

        // Continuous self-dissipation: shed a fraction of the above-ambient heat.
        double aboveAmbient = temp - material.AmbientTemperature;
        if (aboveAmbient > 0.0)
        {
            double dissipated = aboveAmbient * material.DissipationRate * deltaSeconds;
            temp -= dissipated;
        }

        // Environmental exchange: relax toward ambient (both directions).
        double gap = material.AmbientTemperature - temp;
        temp += gap * material.EnvironmentalExchangeRate * deltaSeconds;

        // Bound to the authored material curve.
        if (temp < material.MinTemperature)
        {
            temp = material.MinTemperature;
        }
        else if (temp > material.MaxTemperature)
        {
            temp = material.MaxTemperature;
        }

        return temp;
    }

    /// <summary>
    /// Returns true when a temperature is at or above the material's overheat
    /// threshold.
    /// </summary>
    public static bool IsOverheated(double temperature, in MaterialProfile material) =>
        temperature >= material.OverheatThreshold;

    /// <summary>
    /// Kinetic-energy regeneration scale in [0,1] given thermal + grinding state.
    /// Regen slows (scale &lt; 1) while overheated or grinding. Fully authored
    /// via the <paramref name="overheatedScale"/> and <paramref name="grindingScale"/>
    /// multipliers, which combine multiplicatively.
    /// </summary>
    /// <param name="overheated">Whether the gear is overheated this tick.</param>
    /// <param name="grinding">Whether the gear is grinding (sustained contact) this tick.</param>
    /// <param name="overheatedScale">Regen multiplier applied when overheated (e.g. 0.3).</param>
    /// <param name="grindingScale">Regen multiplier applied when grinding (e.g. 0.6).</param>
    public static double RegenScale(
        bool overheated,
        bool grinding,
        double overheatedScale,
        double grindingScale)
    {
        double scale = 1.0;
        if (overheated)
        {
            scale *= overheatedScale;
        }

        if (grinding)
        {
            scale *= grindingScale;
        }

        if (scale < 0.0)
        {
            scale = 0.0;
        }
        else if (scale > 1.0)
        {
            scale = 1.0;
        }

        return scale;
    }
}
