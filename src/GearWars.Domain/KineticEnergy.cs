namespace GearWars.Domain;

/// <summary>
/// A rapidly regenerating tactical resource shared by steering, boost, brake,
/// and guard. Immutable value type: operations return a new instance rather than
/// mutating, keeping the simulation deterministic and allocation-free (struct).
/// <para><see cref="Current"/> and <see cref="Max"/> are in abstract "kinetic
/// energy units" (KE). <see cref="RegenRate"/> is KE per second.</para>
/// </summary>
public readonly struct KineticEnergy
{
    /// <summary>Maximum storable kinetic energy (KE).</summary>
    public readonly double Max;

    /// <summary>Current available kinetic energy (KE), always in [0, Max].</summary>
    public readonly double Current;

    /// <summary>Base regeneration rate (KE per second) under nominal conditions.</summary>
    public readonly double RegenRate;

    /// <summary>Constructs a kinetic-energy pool, clamping current into [0, max].</summary>
    public KineticEnergy(double max, double current, double regenRate)
    {
        Max = max < 0.0 ? 0.0 : max;
        RegenRate = regenRate < 0.0 ? 0.0 : regenRate;
        Current = current < 0.0 ? 0.0 : (current > Max ? Max : current);
    }

    /// <summary>Creates a full pool.</summary>
    public static KineticEnergy Full(double max, double regenRate) =>
        new KineticEnergy(max, max, regenRate);

    /// <summary>True when the pool is empty (no reserve for actions).</summary>
    public bool IsEmpty => Current <= 0.0;

    /// <summary>Fractional fill level in [0, 1] (0 when Max is 0).</summary>
    public double Fraction => Max <= 0.0 ? 0.0 : Current / Max;

    /// <summary>
    /// Attempts to consume <paramref name="amount"/> KE. If sufficient energy is
    /// available, returns <c>true</c> and outputs the reduced pool; otherwise
    /// returns <c>false</c> and leaves the pool unchanged (all-or-nothing).
    /// </summary>
    public bool TryConsume(double amount, out KineticEnergy result)
    {
        if (amount <= 0.0)
        {
            result = this;
            return true;
        }

        if (amount > Current)
        {
            result = this;
            return false;
        }

        result = new KineticEnergy(Max, Current - amount, RegenRate);
        return true;
    }

    /// <summary>
    /// Consumes up to <paramref name="amount"/> KE, draining to zero if the pool
    /// is short. Returns the reduced pool. Useful for partial/chip costs.
    /// </summary>
    public KineticEnergy ConsumeClamped(double amount)
    {
        if (amount <= 0.0)
        {
            return this;
        }

        double next = Current - amount;
        if (next < 0.0)
        {
            next = 0.0;
        }

        return new KineticEnergy(Max, next, RegenRate);
    }

    /// <summary>
    /// Regenerates over a fixed step of <paramref name="deltaSeconds"/>. The
    /// effective rate is scaled by <paramref name="regenScale"/> (in [0,1]),
    /// which callers reduce while overheated or grinding to SLOW regeneration.
    /// </summary>
    /// <param name="deltaSeconds">Fixed tick length in seconds.</param>
    /// <param name="regenScale">
    /// Multiplier on <see cref="RegenRate"/>; 1.0 = full regen, 0.0 = no regen.
    /// </param>
    public KineticEnergy Regen(double deltaSeconds, double regenScale)
    {
        if (deltaSeconds <= 0.0 || regenScale <= 0.0 || Current >= Max)
        {
            return this;
        }

        double scale = regenScale > 1.0 ? 1.0 : regenScale;
        double next = Current + (RegenRate * scale * deltaSeconds);
        if (next > Max)
        {
            next = Max;
        }

        return new KineticEnergy(Max, next, RegenRate);
    }
}
