using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Authored tuning for one simulation step. Immutable. Groups the tunables the
/// deterministic step needs so no magic numbers live inside the step itself.
/// </summary>
public readonly struct SimStepConfig
{
    /// <summary>Fixed tick length Δt in seconds (60 Hz ⇒ 1/60).</summary>
    public readonly double DeltaSeconds;

    /// <summary>Angular acceleration applied per unit steer magnitude (rad/s²).</summary>
    public readonly double SteerAngularAccel;

    /// <summary>Linear acceleration applied per unit boost magnitude (m/s²).</summary>
    public readonly double BoostAccel;

    /// <summary>Linear deceleration applied per unit brake magnitude (m/s²).</summary>
    public readonly double BrakeAccel;

    /// <summary>Damage multiplier applied to incoming impacts while guarding (0..1).</summary>
    public readonly double GuardDamageFactor;

    /// <summary>KE cost per second of holding steer at full magnitude.</summary>
    public readonly double SteerEnergyCostPerSecond;

    /// <summary>KE cost per second of boosting at full magnitude.</summary>
    public readonly double BoostEnergyCostPerSecond;

    /// <summary>KE cost per second of braking at full magnitude.</summary>
    public readonly double BrakeEnergyCostPerSecond;

    /// <summary>KE cost per second of guarding at full magnitude.</summary>
    public readonly double GuardEnergyCostPerSecond;

    /// <summary>Regen multiplier applied while overheated (0..1).</summary>
    public readonly double OverheatRegenScale;

    /// <summary>Regen multiplier applied while grinding (0..1).</summary>
    public readonly double GrindingRegenScale;

    /// <summary>Normal force (N) used for the thermal friction term while grinding.</summary>
    public readonly double GrindingNormalForce;

    /// <summary>Constructs a step configuration.</summary>
    public SimStepConfig(
        double deltaSeconds,
        double steerAngularAccel,
        double boostAccel,
        double brakeAccel,
        double guardDamageFactor,
        double steerEnergyCostPerSecond,
        double boostEnergyCostPerSecond,
        double brakeEnergyCostPerSecond,
        double guardEnergyCostPerSecond,
        double overheatRegenScale,
        double grindingRegenScale,
        double grindingNormalForce)
    {
        DeltaSeconds = deltaSeconds;
        SteerAngularAccel = steerAngularAccel;
        BoostAccel = boostAccel;
        BrakeAccel = brakeAccel;
        GuardDamageFactor = guardDamageFactor;
        SteerEnergyCostPerSecond = steerEnergyCostPerSecond;
        BoostEnergyCostPerSecond = boostEnergyCostPerSecond;
        BrakeEnergyCostPerSecond = brakeEnergyCostPerSecond;
        GuardEnergyCostPerSecond = guardEnergyCostPerSecond;
        OverheatRegenScale = overheatRegenScale;
        GrindingRegenScale = grindingRegenScale;
        GrindingNormalForce = grindingNormalForce;
    }

    /// <summary>The canonical 60 Hz configuration with reasonable tuning.</summary>
    public static SimStepConfig Default60Hz => new SimStepConfig(
        deltaSeconds: 1.0 / 60.0,
        steerAngularAccel: 8.0,
        boostAccel: 12.0,
        brakeAccel: 10.0,
        guardDamageFactor: 0.4,
        steerEnergyCostPerSecond: 10.0,
        boostEnergyCostPerSecond: 25.0,
        brakeEnergyCostPerSecond: 15.0,
        guardEnergyCostPerSecond: 20.0,
        overheatRegenScale: 0.3,
        grindingRegenScale: 0.6,
        grindingNormalForce: 200.0);
}
