namespace GearWars.Domain;

/// <summary>
/// One authoritative structural sector of a gear. A gear has 8..16 of these.
/// Compact immutable struct laid out to minimize size in the per-tick hot path.
/// Individual teeth are visual-only elsewhere; here only a count is tracked.
/// </summary>
/// <remarks>
/// <para>Field units:</para>
/// <list type="bullet">
/// <item><see cref="Integrity"/>: dimensionless, 0..1.</item>
/// <item><see cref="Temperature"/>: authored thermal units (TU); see
/// <see cref="MaterialProfile"/>.</item>
/// <item><see cref="TeethRemaining"/>: whole teeth count (byte, max 255).</item>
/// <item><see cref="Angle"/>: radians, the sector's mounting angle around the
/// gear hub measured counter-clockwise from local +X.</item>
/// </list>
/// </remarks>
public readonly struct Sector
{
    /// <summary>Structural integrity in [0, 1]. Zero means destroyed.</summary>
    public readonly double Integrity;

    /// <summary>Current temperature in authored thermal units (TU).</summary>
    public readonly double Temperature;

    /// <summary>Mounting angle of the sector center around the hub, in radians.</summary>
    public readonly double Angle;

    /// <summary>Mass contributed by this sector (kg) when intact.</summary>
    public readonly double Mass;

    /// <summary>Radial distance of the sector's mass center from the hub (m).</summary>
    public readonly double Radius;

    /// <summary>Remaining (visual) teeth on this sector.</summary>
    public readonly byte TeethRemaining;

    /// <summary>Original tooth count, used to derive tooth-loss events.</summary>
    public readonly byte TeethMax;

    /// <summary>True when the sector's core is exposed to direct damage.</summary>
    public readonly bool Exposed;

    /// <summary>Constructs a sector. Integrity is clamped into [0, 1].</summary>
    public Sector(
        double integrity,
        double temperature,
        double angle,
        double mass,
        double radius,
        byte teethRemaining,
        byte teethMax,
        bool exposed)
    {
        Integrity = integrity < 0.0 ? 0.0 : (integrity > 1.0 ? 1.0 : integrity);
        Temperature = temperature;
        Angle = angle;
        Mass = mass;
        Radius = radius;
        TeethRemaining = teethRemaining;
        TeethMax = teethMax;
        Exposed = exposed;
    }

    /// <summary>True once integrity has reached zero.</summary>
    public bool IsDestroyed => Integrity <= 0.0;

    /// <summary>Returns a copy with a new integrity value (clamped to [0,1]).</summary>
    public Sector WithIntegrity(double integrity) =>
        new Sector(integrity, Temperature, Angle, Mass, Radius, TeethRemaining, TeethMax, Exposed);

    /// <summary>Returns a copy with a new temperature value.</summary>
    public Sector WithTemperature(double temperature) =>
        new Sector(Integrity, temperature, Angle, Mass, Radius, TeethRemaining, TeethMax, Exposed);

    /// <summary>Returns a copy with a new remaining-teeth count.</summary>
    public Sector WithTeeth(byte teethRemaining) =>
        new Sector(Integrity, Temperature, Angle, Mass, Radius, teethRemaining, TeethMax, Exposed);

    /// <summary>Returns a copy with the exposure flag set.</summary>
    public Sector WithExposed(bool exposed) =>
        new Sector(Integrity, Temperature, Angle, Mass, Radius, TeethRemaining, TeethMax, exposed);
}
