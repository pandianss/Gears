using GearWars.Domain;
using GearWars.Simulation;
using Xunit;

namespace GearWars.Tests;

public class BuildValidatorTests
{
    private static readonly BuildBudget Budget = BuildBudget.DefaultRanked;

    [Fact]
    public void ValidBuild_IsAccepted()
    {
        var cost = new BuildCost(weight: 100.0, power: 80.0, heat: 70.0, sectorCount: 12);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.IsValid);
        Assert.Equal(BuildRejectionReason.None, result.Reasons);
    }

    [Fact]
    public void OverWeight_IsRejected()
    {
        var cost = new BuildCost(1000.0, 80.0, 70.0, 12);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.False(result.IsValid);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverWeight));
    }

    [Fact]
    public void OverPower_IsRejected()
    {
        var cost = new BuildCost(50.0, 500.0, 70.0, 12);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverPower));
    }

    [Fact]
    public void OverHeat_IsRejected()
    {
        var cost = new BuildCost(50.0, 50.0, 500.0, 12);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverHeat));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(17)]
    [InlineData(0)]
    public void SectorCountOutOfRange_IsRejected(int count)
    {
        var cost = new BuildCost(50.0, 50.0, 50.0, count);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.SectorCountOutOfRange));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    public void SectorCountAtBounds_IsAccepted(int count)
    {
        var cost = new BuildCost(50.0, 50.0, 50.0, count);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void MultipleViolations_CombineFlags()
    {
        var cost = new BuildCost(1000.0, 1000.0, 1000.0, 3);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverWeight));
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverPower));
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.OverHeat));
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.SectorCountOutOfRange));
    }

    [Fact]
    public void NonFiniteCost_IsRejected()
    {
        var cost = new BuildCost(double.NaN, 50.0, 50.0, 12);
        var result = BuildValidator.Validate(in cost, in Budget);
        Assert.True(result.Reasons.HasFlag(BuildRejectionReason.InvalidCost));
    }
}
