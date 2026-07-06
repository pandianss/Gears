namespace GearWars.Domain;

/// <summary>
/// A tactical command a player can issue on a given simulation tick.
/// All commands consume <see cref="KineticEnergy"/> except <see cref="None"/>.
/// </summary>
public enum CommandKind : byte
{
    /// <summary>No action this tick.</summary>
    None = 0,

    /// <summary>Steer the gear; magnitude in the command is a signed turn intent.</summary>
    Steer = 1,

    /// <summary>Forward acceleration burst.</summary>
    Boost = 2,

    /// <summary>Deceleration.</summary>
    Brake = 3,

    /// <summary>Defensive posture that reduces incoming damage while active.</summary>
    Guard = 4,
}

/// <summary>
/// Categorizes how much a sector has degraded. Derived from integrity; used for
/// event reporting and readability. Ordered by severity.
/// </summary>
public enum SectorConditionTier : byte
{
    /// <summary>Integrity above the healthy threshold.</summary>
    Healthy = 0,

    /// <summary>Integrity reduced but structurally sound.</summary>
    Worn = 1,

    /// <summary>Integrity low; near failure.</summary>
    Critical = 2,

    /// <summary>Integrity depleted; sector destroyed and core exposed.</summary>
    Destroyed = 3,
}

/// <summary>
/// Kinds of simulation events emitted by a step. Consumers (presentation,
/// networking, telemetry) subscribe without reaching into simulation internals.
/// </summary>
public enum SimEventKind : byte
{
    /// <summary>A sector crossed a tooth-loss threshold.</summary>
    ToothLost = 1,

    /// <summary>A sector crossed a condition tier (e.g. Healthy to Worn).</summary>
    SectorTierChanged = 2,

    /// <summary>A sector became exposed (core vulnerable).</summary>
    SectorExposed = 3,

    /// <summary>A sector's integrity reached zero (destroyed).</summary>
    SectorDestroyed = 4,

    /// <summary>A gear entered the overheated state.</summary>
    Overheated = 5,

    /// <summary>A gear left the overheated state.</summary>
    OverheatCleared = 6,

    /// <summary>Mass distribution was recomputed at a boundary.</summary>
    MassRecomputed = 7,
}
