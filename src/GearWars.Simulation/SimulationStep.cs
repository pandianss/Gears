using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// The deterministic fixed-tick advance of a <see cref="GearSimulationState"/>.
/// <para><b>Determinism:</b> no wall-clock reads, no unseeded RNG, no LINQ, no
/// per-tick heap allocation in the state path. Identical inputs always produce
/// identical output state and an identical, ordered event sequence.</para>
/// <para><b>Units:</b> time in seconds (Δt = 1/60 at 60 Hz); angles in
/// <i>radians</i>; positions in meters; velocities in m/s; angular velocity in
/// rad/s. Steering integrates angular velocity, so a positive steer magnitude
/// increases <see cref="GearSimulationState.Orientation"/> (counter-clockwise).</para>
/// </summary>
public static class SimulationStep
{
    /// <summary>Canonical fixed timestep: 60 Hz.</summary>
    public const double FixedHz = 60.0;

    /// <summary>Canonical fixed delta time in seconds (1/60).</summary>
    public const double FixedDeltaSeconds = 1.0 / FixedHz;

    /// <summary>
    /// Advances <paramref name="state"/> by exactly one fixed tick.
    /// Processing order (fixed for determinism):
    /// <list type="number">
    /// <item>Apply the player command (movement + KE cost, guard detection).</item>
    /// <item>Apply impacts in the given order via <see cref="SectorDamageSystem"/>.</item>
    /// <item>Advance thermal state for every sector.</item>
    /// <item>Update overheat status and emit transition events.</item>
    /// <item>Recompute mass distribution at this boundary (if geometry changed).</item>
    /// <item>Integrate motion and regenerate kinetic energy.</item>
    /// </list>
    /// </summary>
    /// <param name="state">Gear state, advanced in place (by ref, no allocation).</param>
    /// <param name="command">The player's command this tick.</param>
    /// <param name="impacts">
    /// Impacts to resolve this tick, applied in array order (order-stable). May be
    /// empty. The caller supplies a deterministic ordering.
    /// </param>
    /// <param name="config">Authored step tuning.</param>
    /// <param name="events">Caller-owned event sink; cleared by the caller per tick.</param>
    public static void Advance(
        ref GearSimulationState state,
        in GearCommand command,
        System.ReadOnlySpan<ImpactCommand> impacts,
        in SimStepConfig config,
        SimEventSink events)
    {
        double dt = config.DeltaSeconds;

        // --- 1. Apply command: movement intent + kinetic-energy cost. ---
        bool guarding = false;
        ApplyCommand(ref state, in command, in config, dt, out guarding);

        // --- 2. Apply impacts (order-stable). ---
        bool geometryChanged = false;
        double guardFactor = guarding ? config.GuardDamageFactor : 1.0;

        for (int i = 0; i < impacts.Length; i++)
        {
            ImpactCommand impact = impacts[i];
            int sectorIndex = impact.Sector.Value;
            if ((uint)sectorIndex >= (uint)state.SectorCount)
            {
                continue; // ignore impacts on non-existent sectors
            }

            Sector before = state.GetSector(sectorIndex);
            SectorConditionTier tierBefore = SectorDamageSystem.TierOf(in before);

            SectorDamageResult result =
                SectorDamageSystem.Apply(in before, in impact, in state.Material, guardFactor);

            state.SetSector(sectorIndex, result.Sector);

            SectorId sid = impact.Sector;

            if (result.TeethLost > 0)
            {
                events.Add(new SimEvent(SimEventKind.ToothLost, state.Id, sid, result.TeethLost));
            }

            SectorConditionTier tierAfter = SectorDamageSystem.TierOf(in result.Sector);
            if (tierAfter != tierBefore)
            {
                events.Add(new SimEvent(
                    SimEventKind.SectorTierChanged, state.Id, sid, (double)(byte)tierAfter));
            }

            if (result.NewlyExposed)
            {
                events.Add(new SimEvent(SimEventKind.SectorExposed, state.Id, sid, 0.0));
            }

            if (result.NewlyDestroyed)
            {
                events.Add(new SimEvent(SimEventKind.SectorDestroyed, state.Id, sid, 0.0));
                geometryChanged = true;
            }
        }

        // --- 3. Thermal advance for every sector. ---
        // Grinding = a sustained-contact tick, approximated as "any impact this tick".
        bool grinding = impacts.Length > 0;
        double slipSpeed = System.Math.Abs(state.AngularVelocity); // tangential proxy
        double normalForce = grinding ? config.GrindingNormalForce : 0.0;

        for (int i = 0; i < state.SectorCount; i++)
        {
            Sector s = state.GetSector(i);
            double nextTemp = ThermalSystem.Step(
                s.Temperature,
                normalForce,
                slipSpeed,
                in state.Material,
                dt);
            state.SetSector(i, s.WithTemperature(nextTemp));
        }

        // --- 4. Overheat status transitions (based on hottest sector). ---
        double maxTemp = double.NegativeInfinity;
        for (int i = 0; i < state.SectorCount; i++)
        {
            double t = state.GetSector(i).Temperature;
            if (t > maxTemp)
            {
                maxTemp = t;
            }
        }

        bool overheatedNow = ThermalSystem.IsOverheated(maxTemp, in state.Material);
        if (overheatedNow && !state.Overheated)
        {
            events.Add(new SimEvent(SimEventKind.Overheated, state.Id, new SectorId(0), maxTemp));
        }
        else if (!overheatedNow && state.Overheated)
        {
            events.Add(new SimEvent(SimEventKind.OverheatCleared, state.Id, new SectorId(0), maxTemp));
        }

        state.Overheated = overheatedNow;

        // --- 5. Recompute mass distribution at this boundary if geometry changed. ---
        if (geometryChanged)
        {
            GearMassDistribution.Apply(ref state);
            events.Add(new SimEvent(SimEventKind.MassRecomputed, state.Id, new SectorId(0), state.Mass));
        }

        // --- 6. Integrate motion and regenerate kinetic energy. ---
        state.Orientation = WrapAngle(state.Orientation + (state.AngularVelocity * dt));
        state.Position = state.Position + (state.Velocity * dt);

        double regenScale = ThermalSystem.RegenScale(
            state.Overheated,
            grinding,
            config.OverheatRegenScale,
            config.GrindingRegenScale);
        state.Energy = state.Energy.Regen(dt, regenScale);
    }

    /// <summary>
    /// Applies the movement effect and kinetic-energy cost of a command. If the
    /// gear lacks enough KE for the full step, the effect scales down to what the
    /// remaining energy affords (deterministic, no all-or-nothing snapping mid-step).
    /// </summary>
    private static void ApplyCommand(
        ref GearSimulationState state,
        in GearCommand command,
        in SimStepConfig config,
        double dt,
        out bool guarding)
    {
        guarding = false;
        double mag = System.Math.Abs(command.Magnitude);

        switch (command.Kind)
        {
            case CommandKind.None:
                return;

            case CommandKind.Steer:
            {
                double cost = config.SteerEnergyCostPerSecond * mag * dt;
                double afford = AffordFraction(in state.Energy, cost);
                state.Energy = state.Energy.ConsumeClamped(cost * afford);
                // Signed steer: preserve command sign for direction.
                double dir = command.Magnitude < 0.0 ? -1.0 : 1.0;
                state.AngularVelocity += config.SteerAngularAccel * mag * dir * afford * dt;
                return;
            }

            case CommandKind.Boost:
            {
                double cost = config.BoostEnergyCostPerSecond * mag * dt;
                double afford = AffordFraction(in state.Energy, cost);
                state.Energy = state.Energy.ConsumeClamped(cost * afford);
                Vector2D heading = new Vector2D(
                    System.Math.Cos(state.Orientation),
                    System.Math.Sin(state.Orientation));
                state.Velocity = state.Velocity + (heading * (config.BoostAccel * mag * afford * dt));
                return;
            }

            case CommandKind.Brake:
            {
                double cost = config.BrakeEnergyCostPerSecond * mag * dt;
                double afford = AffordFraction(in state.Energy, cost);
                state.Energy = state.Energy.ConsumeClamped(cost * afford);
                double speed = state.Velocity.Length;
                if (speed > 1e-9)
                {
                    double decel = config.BrakeAccel * mag * afford * dt;
                    double newSpeed = speed - decel;
                    if (newSpeed < 0.0)
                    {
                        newSpeed = 0.0;
                    }

                    state.Velocity = state.Velocity.Normalized() * newSpeed;
                }

                return;
            }

            case CommandKind.Guard:
            {
                double cost = config.GuardEnergyCostPerSecond * mag * dt;
                double afford = AffordFraction(in state.Energy, cost);
                state.Energy = state.Energy.ConsumeClamped(cost * afford);
                // Guard is only effective if fully afforded this tick.
                guarding = afford >= 1.0 && mag > 0.0;
                return;
            }

            default:
                return;
        }
    }

    /// <summary>
    /// Fraction (0..1) of a desired KE cost the gear can currently afford.
    /// Returns 1 if cost is zero.
    /// </summary>
    private static double AffordFraction(in KineticEnergy energy, double cost)
    {
        if (cost <= 0.0)
        {
            return 1.0;
        }

        if (energy.Current >= cost)
        {
            return 1.0;
        }

        return energy.Current <= 0.0 ? 0.0 : energy.Current / cost;
    }

    /// <summary>Wraps an angle (radians) into (-π, π] for numerical stability.</summary>
    private static double WrapAngle(double radians)
    {
        const double twoPi = 2.0 * System.Math.PI;
        double r = radians % twoPi;
        if (r <= -System.Math.PI)
        {
            r += twoPi;
        }
        else if (r > System.Math.PI)
        {
            r -= twoPi;
        }

        return r;
    }
}
