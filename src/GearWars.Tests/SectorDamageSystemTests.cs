using GearWars.Domain;
using GearWars.Simulation;
using Xunit;

namespace GearWars.Tests;

public class SectorDamageSystemTests
{
    private static Sector FreshSector() =>
        new Sector(1.0, 20.0, 0.0, 2.0, 0.5, teethRemaining: 12, teethMax: 12, exposed: false);

    [Fact]
    public void HeadOnImpact_TransfersMoreEnergyThanGlancing()
    {
        var headOn = new ImpactCommand(new SectorId(0), impulse: 100.0, relativeSpeed: 40.0, attackAngle: 0.0);
        var glancing = new ImpactCommand(new SectorId(0), impulse: 100.0, relativeSpeed: 40.0,
            attackAngle: System.Math.PI / 2.0);

        double eHead = SectorDamageSystem.EffectiveEnergy(in headOn, 1.0);
        double eGlance = SectorDamageSystem.EffectiveEnergy(in glancing, 1.0);

        Assert.True(eHead > eGlance);
        Assert.True(eGlance < 1e-9, "a fully glancing (pi/2) hit transfers ~zero energy");
    }

    [Fact]
    public void Guard_ReducesEffectiveEnergy()
    {
        var impact = new ImpactCommand(new SectorId(0), 100.0, 40.0, 0.0);
        double unguarded = SectorDamageSystem.EffectiveEnergy(in impact, 1.0);
        double guarded = SectorDamageSystem.EffectiveEnergy(in impact, 0.4);
        Assert.True(guarded < unguarded);
        Assert.Equal(unguarded * 0.4, guarded, 9);
    }

    [Fact]
    public void Impact_LosesIntegrityAndTeeth()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        Sector s = FreshSector();
        // Energy = 0.5 * 200 * 60 = 6000 (angle 0). Enough for tooth loss & integrity.
        var impact = new ImpactCommand(new SectorId(0), 200.0, 60.0, 0.0);

        var result = SectorDamageSystem.Apply(in s, in impact, in m, 1.0);

        Assert.True(result.IntegrityLost > 0.0);
        Assert.True(result.Sector.Integrity < 1.0);
        Assert.True(result.TeethLost > 0);
        Assert.True(result.Sector.TeethRemaining < s.TeethRemaining);
    }

    [Fact]
    public void Integrity_NeverGoesNegative_UnderRepeatedHugeImpacts()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        Sector s = FreshSector();
        var impact = new ImpactCommand(new SectorId(0), 1e6, 1e6, 0.0);

        for (int i = 0; i < 50; i++)
        {
            var r = SectorDamageSystem.Apply(in s, in impact, in m, 1.0);
            s = r.Sector;
            Assert.True(s.Integrity >= 0.0, "integrity must never be negative");
            Assert.True(s.TeethRemaining <= s.TeethMax);
        }

        Assert.True(s.IsDestroyed);
        Assert.True(s.Exposed);
    }

    [Fact]
    public void Exposure_TriggersAtThreshold()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        // Start just above exposure threshold, deal a hit that crosses it.
        Sector s = new Sector(0.30, 20.0, 0.0, 2.0, 0.5, 12, 12, false);
        // Energy tuned to drop integrity below 0.25.
        var impact = new ImpactCommand(new SectorId(0), 200.0, 60.0, 0.0);

        var r = SectorDamageSystem.Apply(in s, in impact, in m, 1.0);

        Assert.True(r.Sector.Integrity <= SectorDamageSystem.ExposureIntegrityThreshold);
        Assert.True(r.Sector.Exposed);
        Assert.True(r.NewlyExposed);
    }

    [Fact]
    public void DestroyedSector_IsIdempotentUnderFurtherImpacts()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        Sector destroyed = new Sector(0.0, 20.0, 0.0, 2.0, 0.5, 0, 12, true);
        var impact = new ImpactCommand(new SectorId(0), 1e6, 1e6, 0.0);

        var r = SectorDamageSystem.Apply(in destroyed, in impact, in m, 1.0);

        Assert.Equal(0.0, r.Sector.Integrity);
        Assert.False(r.NewlyDestroyed);
        Assert.Equal(0, r.TeethLost);
    }

    [Theory]
    [InlineData(1.0, SectorConditionTier.Healthy)]
    [InlineData(0.5, SectorConditionTier.Worn)]
    [InlineData(0.3, SectorConditionTier.Critical)]
    [InlineData(0.0, SectorConditionTier.Destroyed)]
    public void Tier_MapsCorrectly(double integrity, SectorConditionTier expected)
    {
        Sector s = new Sector(integrity, 20.0, 0.0, 1.0, 1.0, 0, 0, false);
        Assert.Equal(expected, SectorDamageSystem.TierOf(in s));
    }
}
