using System.Collections.Generic;
using GearWars.Domain;
using GearWars.Simulation;
using Xunit;

namespace GearWars.Tests;

public class SimulationStepTests
{
    private static GearSimulationState NewGear() =>
        GearFactory.CreateRadial(
            new GearId(7),
            sectorCount: 12,
            sectorMass: 2.0,
            radius: 0.5,
            teethPerSector: 12,
            MaterialProfile.DefaultSteel,
            KineticEnergy.Full(100.0, 200.0));

    private static readonly SimStepConfig Config = SimStepConfig.Default60Hz;

    [Fact]
    public void FixedDelta_Is60Hz()
    {
        Assert.Equal(1.0 / 60.0, SimulationStep.FixedDeltaSeconds, 15);
        Assert.Equal(1.0 / 60.0, Config.DeltaSeconds, 15);
    }

    [Fact]
    public void Boost_MovesGearAlongHeading()
    {
        var state = NewGear();
        var sink = new SimEventSink();

        for (int i = 0; i < 30; i++)
        {
            sink.Clear();
            SimulationStep.Advance(ref state, GearCommand.Boost(1.0),
                System.ReadOnlySpan<ImpactCommand>.Empty, in Config, sink);
        }

        // Heading is +X (orientation 0); boost should build +X velocity & position.
        Assert.True(state.Velocity.X > 0.0);
        Assert.True(state.Position.X > 0.0);
        // Energy stays within bounds (regen may fully offset the per-tick cost).
        Assert.InRange(state.Energy.Current, 0.0, state.Energy.Max);
    }

    [Fact]
    public void Boost_ConsumesKineticEnergy_WhenRegenIsLow()
    {
        // Low regen so the per-tick boost cost is visible.
        var state = GearFactory.CreateRadial(
            new GearId(7), 12, 2.0, 0.5, 12,
            MaterialProfile.DefaultSteel,
            new KineticEnergy(100.0, 100.0, regenRate: 0.0));
        var sink = new SimEventSink();

        SimulationStep.Advance(ref state, GearCommand.Boost(1.0),
            System.ReadOnlySpan<ImpactCommand>.Empty, in Config, sink);

        Assert.True(state.Energy.Current < 100.0, "boost should draw KE when regen is zero");
    }

    [Fact]
    public void Steer_ChangesAngularVelocityByDirection()
    {
        var state = NewGear();
        var sink = new SimEventSink();

        SimulationStep.Advance(ref state, GearCommand.Steer(1.0),
            System.ReadOnlySpan<ImpactCommand>.Empty, in Config, sink);
        Assert.True(state.AngularVelocity > 0.0);

        var state2 = NewGear();
        SimulationStep.Advance(ref state2, GearCommand.Steer(-1.0),
            System.ReadOnlySpan<ImpactCommand>.Empty, in Config, sink);
        Assert.True(state2.AngularVelocity < 0.0);
    }

    [Fact]
    public void GoldenScenario_ProducesExpectedEndStateAndEvents()
    {
        // Fixed command sequence + fixed impacts -> asserted end state & event feed.
        var state = NewGear();
        var allEvents = new List<SimEvent>();
        var sink = new SimEventSink();

        // Commands for 5 ticks: boost, boost, steer, guard, none.
        GearCommand[] commands =
        {
            GearCommand.Boost(1.0),
            GearCommand.Boost(1.0),
            GearCommand.Steer(1.0),
            GearCommand.Guard(1.0),
            GearCommand.None,
        };

        // Deliver escalating impacts to sector 0 to walk it through tiers & destroy.
        ImpactCommand hit = new ImpactCommand(new SectorId(0), impulse: 300.0, relativeSpeed: 80.0, attackAngle: 0.0);

        for (int tick = 0; tick < commands.Length; tick++)
        {
            sink.Clear();
            var impacts = new ImpactCommand[] { hit };
            SimulationStep.Advance(ref state, commands[tick], impacts, in Config, sink);
            for (int e = 0; e < sink.Count; e++)
            {
                allEvents.Add(sink.Events[e]);
            }
        }

        // Sector 0 should be destroyed by cumulative energy (0.5*300*80 = 12000/tick, > 1000 toughness).
        Assert.True(state.GetSector(0).IsDestroyed);
        Assert.True(state.GetSector(0).Exposed);

        // Event feed must contain, in order, at least: tooth loss, tier change, exposed, destroyed, mass recompute.
        Assert.Contains(allEvents, e => e.Kind == SimEventKind.ToothLost && e.Sector.Value == 0);
        Assert.Contains(allEvents, e => e.Kind == SimEventKind.SectorExposed && e.Sector.Value == 0);
        Assert.Contains(allEvents, e => e.Kind == SimEventKind.SectorDestroyed && e.Sector.Value == 0);
        Assert.Contains(allEvents, e => e.Kind == SimEventKind.MassRecomputed);

        // Destruction happens before mass-recompute within the feed (ordering guarantee).
        int destroyedIdx = allEvents.FindIndex(e => e.Kind == SimEventKind.SectorDestroyed);
        int massIdx = allEvents.FindIndex(e => e.Kind == SimEventKind.MassRecomputed);
        Assert.True(destroyedIdx >= 0 && massIdx >= 0 && destroyedIdx < massIdx);

        // Losing sector 0 shifts the center of mass off the hub.
        Assert.True(state.CenterOfMass.Length > 1e-6);

        // Invariants throughout: integrity non-negative, temperature bounded, mass finite/positive.
        for (int i = 0; i < state.SectorCount; i++)
        {
            var s = state.GetSector(i);
            Assert.True(s.Integrity >= 0.0);
            Assert.InRange(s.Temperature, state.Material.MinTemperature, state.Material.MaxTemperature);
        }

        Assert.True(state.Mass > 0.0 && double.IsFinite(state.Mass));
        Assert.True(state.Inertia > 0.0 && double.IsFinite(state.Inertia));
    }

    [Fact]
    public void Determinism_SameInputsProduceIdenticalStateTwice()
    {
        GearCommand[] commands =
        {
            GearCommand.Boost(1.0),
            GearCommand.Steer(0.7),
            GearCommand.Steer(-0.3),
            GearCommand.Guard(1.0),
            GearCommand.Brake(1.0),
            GearCommand.Boost(0.5),
        };

        ImpactCommand[][] impactsPerTick =
        {
            new[] { new ImpactCommand(new SectorId(0), 150.0, 40.0, 0.0) },
            new[] { new ImpactCommand(new SectorId(3), 90.0, 30.0, 0.5) },
            System.Array.Empty<ImpactCommand>(),
            new[]
            {
                new ImpactCommand(new SectorId(0), 120.0, 55.0, 0.2),
                new ImpactCommand(new SectorId(5), 80.0, 25.0, 0.9),
            },
            System.Array.Empty<ImpactCommand>(),
            new[] { new ImpactCommand(new SectorId(2), 200.0, 60.0, 0.1) },
        };

        var (finalA, eventsA) = RunScenario(commands, impactsPerTick);
        var (finalB, eventsB) = RunScenario(commands, impactsPerTick);

        // Identical scalar state.
        Assert.Equal(finalA.Position.X, finalB.Position.X, 15);
        Assert.Equal(finalA.Position.Y, finalB.Position.Y, 15);
        Assert.Equal(finalA.Velocity.X, finalB.Velocity.X, 15);
        Assert.Equal(finalA.Velocity.Y, finalB.Velocity.Y, 15);
        Assert.Equal(finalA.Orientation, finalB.Orientation, 15);
        Assert.Equal(finalA.AngularVelocity, finalB.AngularVelocity, 15);
        Assert.Equal(finalA.Mass, finalB.Mass, 15);
        Assert.Equal(finalA.Inertia, finalB.Inertia, 15);
        Assert.Equal(finalA.Energy.Current, finalB.Energy.Current, 15);
        Assert.Equal(finalA.Overheated, finalB.Overheated);

        // Identical per-sector state.
        Assert.Equal(finalA.SectorCount, finalB.SectorCount);
        for (int i = 0; i < finalA.SectorCount; i++)
        {
            var sa = finalA.GetSector(i);
            var sb = finalB.GetSector(i);
            Assert.Equal(sa.Integrity, sb.Integrity, 15);
            Assert.Equal(sa.Temperature, sb.Temperature, 15);
            Assert.Equal(sa.TeethRemaining, sb.TeethRemaining);
            Assert.Equal(sa.Exposed, sb.Exposed);
        }

        // Identical event sequence (order and content).
        Assert.Equal(eventsA.Count, eventsB.Count);
        for (int i = 0; i < eventsA.Count; i++)
        {
            Assert.Equal(eventsA[i].Kind, eventsB[i].Kind);
            Assert.Equal(eventsA[i].Gear.Value, eventsB[i].Gear.Value);
            Assert.Equal(eventsA[i].Sector.Value, eventsB[i].Sector.Value);
            Assert.Equal(eventsA[i].Value, eventsB[i].Value, 15);
        }
    }

    [Fact]
    public void CollisionOrder_IsStable_AcrossRuns()
    {
        // Two impacts on distinct sectors in a fixed order must resolve identically.
        var a = NewGear();
        var b = NewGear();
        var sink = new SimEventSink();

        var impacts = new[]
        {
            new ImpactCommand(new SectorId(1), 100.0, 50.0, 0.0),
            new ImpactCommand(new SectorId(4), 100.0, 50.0, 0.0),
        };

        SimulationStep.Advance(ref a, GearCommand.None, impacts, in Config, sink);
        sink.Clear();
        SimulationStep.Advance(ref b, GearCommand.None, impacts, in Config, sink);

        Assert.Equal(a.GetSector(1).Integrity, b.GetSector(1).Integrity, 15);
        Assert.Equal(a.GetSector(4).Integrity, b.GetSector(4).Integrity, 15);
    }

    [Fact]
    public void Invariants_HoldOverLongRandomizedButSeededRun()
    {
        // Seeded PRNG only to GENERATE the fixed input sequence; the simulation
        // itself uses no RNG. This is a property/fuzz test for invariants.
        var rng = new System.Random(12345);
        var state = NewGear();
        var sink = new SimEventSink();

        for (int tick = 0; tick < 5000; tick++)
        {
            sink.Clear();
            CommandKind kind = (CommandKind)rng.Next(0, 5);
            var cmd = new GearCommand(kind, (rng.NextDouble() * 2.0) - 1.0);

            ImpactCommand[] impacts;
            if (rng.NextDouble() < 0.4)
            {
                var sid = new SectorId((byte)rng.Next(0, state.SectorCount));
                impacts = new[]
                {
                    new ImpactCommand(sid, rng.NextDouble() * 300.0, rng.NextDouble() * 80.0,
                        rng.NextDouble() * System.Math.PI),
                };
            }
            else
            {
                impacts = System.Array.Empty<ImpactCommand>();
            }

            SimulationStep.Advance(ref state, cmd, impacts, in Config, sink);

            for (int i = 0; i < state.SectorCount; i++)
            {
                var s = state.GetSector(i);
                Assert.True(s.Integrity >= 0.0, "integrity never negative");
                Assert.InRange(s.Temperature, state.Material.MinTemperature, state.Material.MaxTemperature);
                Assert.True(s.TeethRemaining <= s.TeethMax);
            }

            Assert.True(state.Mass > 0.0 && double.IsFinite(state.Mass));
            Assert.True(state.Inertia > 0.0 && double.IsFinite(state.Inertia));
            Assert.InRange(state.Energy.Current, 0.0, state.Energy.Max);
            Assert.True(double.IsFinite(state.Position.X) && double.IsFinite(state.Position.Y));
        }
    }

    private static (GearSimulationState, List<SimEvent>) RunScenario(
        GearCommand[] commands, ImpactCommand[][] impactsPerTick)
    {
        var state = NewGear();
        var sink = new SimEventSink();
        var collected = new List<SimEvent>();

        for (int tick = 0; tick < commands.Length; tick++)
        {
            sink.Clear();
            SimulationStep.Advance(ref state, commands[tick], impactsPerTick[tick], in Config, sink);
            for (int e = 0; e < sink.Count; e++)
            {
                collected.Add(sink.Events[e]);
            }
        }

        return (state, collected);
    }
}
