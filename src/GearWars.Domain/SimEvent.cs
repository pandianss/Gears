namespace GearWars.Domain;

/// <summary>
/// A discrete, immutable event produced by the simulation during a tick.
/// Events are emitted in a deterministic order so presentation, networking, and
/// telemetry layers can react without inspecting simulation internals.
/// </summary>
public readonly struct SimEvent
{
    /// <summary>What happened.</summary>
    public readonly SimEventKind Kind;

    /// <summary>The gear the event concerns.</summary>
    public readonly GearId Gear;

    /// <summary>The sector the event concerns (meaningful for sector events).</summary>
    public readonly SectorId Sector;

    /// <summary>
    /// Auxiliary numeric payload whose meaning depends on <see cref="Kind"/>:
    /// for <see cref="SimEventKind.ToothLost"/> the count lost; for
    /// <see cref="SimEventKind.SectorTierChanged"/> the new
    /// <see cref="SectorConditionTier"/> as a number; otherwise 0.
    /// </summary>
    public readonly double Value;

    /// <summary>Constructs a simulation event.</summary>
    public SimEvent(SimEventKind kind, GearId gear, SectorId sector, double value)
    {
        Kind = kind;
        Gear = gear;
        Sector = sector;
        Value = value;
    }

    /// <inheritdoc/>
    public override string ToString() => $"{Kind} {Gear} {Sector} v={Value:0.###}";
}
