using GearWars.Domain;
using GearWars.Simulation;
using Xunit;

namespace GearWars.Tests;

public class MassDistributionTests
{
    private static GearSimulationState Radial(int sectors) =>
        GearFactory.CreateRadial(
            new GearId(1),
            sectors,
            sectorMass: 2.0,
            radius: 0.5,
            teethPerSector: 12,
            MaterialProfile.DefaultSteel,
            KineticEnergy.Full(100.0, 200.0));

    [Fact]
    public void RadialGear_HasCenterOfMassNearHub()
    {
        var state = Radial(12);
        // Symmetric layout: COM should be ~ at the hub.
        Assert.True(state.CenterOfMass.Length < 1e-9);
        Assert.True(state.Mass > 0.0);
        Assert.True(state.Inertia > 0.0);
    }

    [Fact]
    public void MassAndInertia_StayPositiveAndFinite_AfterDestroyingSectors()
    {
        var state = Radial(12);

        // Destroy every sector one by one; recompute each boundary.
        for (int i = 0; i < state.SectorCount; i++)
        {
            state.SetSector(i, state.GetSector(i).WithIntegrity(0.0));
            GearMassDistribution.Apply(ref state);

            Assert.True(state.Mass > 0.0, "mass must remain positive");
            Assert.True(state.Inertia > 0.0, "inertia must remain positive");
            Assert.True(double.IsFinite(state.Mass));
            Assert.True(double.IsFinite(state.Inertia));
            Assert.True(double.IsFinite(state.CenterOfMass.X));
            Assert.True(double.IsFinite(state.CenterOfMass.Y));
        }
    }

    [Fact]
    public void LosingOneSector_ShiftsCenterOfMassAwayFromHub()
    {
        var state = Radial(12);
        state.SetSector(0, state.GetSector(0).WithIntegrity(0.0));
        GearMassDistribution.Apply(ref state);

        // Now asymmetric: COM must have moved off the hub.
        Assert.True(state.CenterOfMass.Length > 1e-6);
    }

    [Fact]
    public void Recompute_IsIdempotent_ForSameGeometry()
    {
        var state = Radial(10);
        double m1 = state.Mass, in1 = state.Inertia;
        GearMassDistribution.Apply(ref state);
        GearMassDistribution.Apply(ref state);
        Assert.Equal(m1, state.Mass, 12);
        Assert.Equal(in1, state.Inertia, 12);
    }
}
