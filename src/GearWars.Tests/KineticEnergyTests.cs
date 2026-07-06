using GearWars.Domain;
using Xunit;

namespace GearWars.Tests;

public class KineticEnergyTests
{
    [Fact]
    public void TryConsume_AllOrNothing()
    {
        var ke = new KineticEnergy(100.0, 50.0, 200.0);

        Assert.True(ke.TryConsume(30.0, out var after));
        Assert.Equal(20.0, after.Current, 9);

        Assert.False(after.TryConsume(1000.0, out var unchanged));
        Assert.Equal(after.Current, unchanged.Current, 9);
    }

    [Fact]
    public void ConsumeClamped_DrainsToZero()
    {
        var ke = new KineticEnergy(100.0, 10.0, 200.0);
        var after = ke.ConsumeClamped(1000.0);
        Assert.Equal(0.0, after.Current, 12);
        Assert.True(after.IsEmpty);
    }

    [Fact]
    public void Regen_RespectsMaxAndScale()
    {
        var ke = new KineticEnergy(100.0, 0.0, 60.0); // 60 KE/sec
        var afterFull = ke.Regen(1.0 / 60.0, 1.0);    // +1 per tick at full scale
        Assert.Equal(1.0, afterFull.Current, 9);

        var afterHalf = ke.Regen(1.0 / 60.0, 0.5);
        Assert.Equal(0.5, afterHalf.Current, 9);

        // Never exceed Max.
        var nearFull = new KineticEnergy(100.0, 99.9, 60.0);
        var capped = nearFull.Regen(10.0, 1.0);
        Assert.Equal(100.0, capped.Current, 9);
    }

    [Fact]
    public void Fraction_IsInRange()
    {
        var ke = new KineticEnergy(80.0, 20.0, 100.0);
        Assert.Equal(0.25, ke.Fraction, 9);
        Assert.InRange(ke.Fraction, 0.0, 1.0);
    }
}
