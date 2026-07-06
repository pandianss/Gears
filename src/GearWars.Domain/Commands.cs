namespace GearWars.Domain;

/// <summary>
/// A single player command applied on one simulation tick. Immutable value type
/// so command streams can be recorded, replayed, and hashed deterministically.
/// </summary>
public readonly struct GearCommand
{
    /// <summary>Which action this command represents.</summary>
    public readonly CommandKind Kind;

    /// <summary>
    /// Signed intensity/direction of the command in [-1, 1]. For
    /// <see cref="CommandKind.Steer"/> the sign selects turn direction; for
    /// boost/brake/guard only the magnitude is used.
    /// </summary>
    public readonly double Magnitude;

    /// <summary>Constructs a command, clamping magnitude into [-1, 1].</summary>
    public GearCommand(CommandKind kind, double magnitude)
    {
        Kind = kind;
        Magnitude = magnitude < -1.0 ? -1.0 : (magnitude > 1.0 ? 1.0 : magnitude);
    }

    /// <summary>A no-op command.</summary>
    public static GearCommand None => new GearCommand(CommandKind.None, 0.0);

    /// <summary>Creates a steer command with signed intensity.</summary>
    public static GearCommand Steer(double magnitude) => new GearCommand(CommandKind.Steer, magnitude);

    /// <summary>Creates a boost command.</summary>
    public static GearCommand Boost(double magnitude = 1.0) => new GearCommand(CommandKind.Boost, magnitude);

    /// <summary>Creates a brake command.</summary>
    public static GearCommand Brake(double magnitude = 1.0) => new GearCommand(CommandKind.Brake, magnitude);

    /// <summary>Creates a guard command.</summary>
    public static GearCommand Guard(double magnitude = 1.0) => new GearCommand(CommandKind.Guard, magnitude);
}

/// <summary>
/// An external impact applied to a gear on a given tick (e.g. a resolved
/// collision from the engine layer). The simulation core is engine-agnostic:
/// the host translates physics contacts into these deterministic descriptors.
/// </summary>
/// <remarks>
/// Units: <see cref="Impulse"/> is in kg·m/s; <see cref="RelativeSpeed"/> in m/s;
/// <see cref="AttackAngle"/> in radians (0 = perfectly normal/head-on impact,
/// pi/2 = a fully glancing tangential blow).
/// </remarks>
public readonly struct ImpactCommand
{
    /// <summary>Target sector receiving the impact.</summary>
    public readonly SectorId Sector;

    /// <summary>Magnitude of the collision impulse (kg·m/s).</summary>
    public readonly double Impulse;

    /// <summary>Relative closing speed at contact (m/s).</summary>
    public readonly double RelativeSpeed;

    /// <summary>
    /// Attack angle in radians. 0 is a normal (head-on) hit that transfers the
    /// most energy; pi/2 is a glancing hit that transfers little.
    /// </summary>
    public readonly double AttackAngle;

    /// <summary>Constructs an impact descriptor.</summary>
    public ImpactCommand(SectorId sector, double impulse, double relativeSpeed, double attackAngle)
    {
        Sector = sector;
        Impulse = impulse < 0.0 ? 0.0 : impulse;
        RelativeSpeed = relativeSpeed < 0.0 ? 0.0 : relativeSpeed;
        AttackAngle = attackAngle;
    }
}
