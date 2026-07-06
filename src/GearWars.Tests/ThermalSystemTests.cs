using GearWars.Domain;
using GearWars.Simulation;
using Xunit;

namespace GearWars.Tests;

public class ThermalSystemTests
{
    [Fact]
    public void FrictionHeat_RaisesTemperature()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        double start = m.AmbientTemperature;

        double next = ThermalSystem.Step(
            currentTemperature: start,
            normalForce: 500.0,
            tangentialSpeed: 50.0,
            material: m,
            deltaSeconds: 1.0 / 60.0);

        Assert.True(next > start, "friction should raise temperature");
    }

    [Fact]
    public void NoFriction_RelaxesTowardAmbient()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        double hot = 500.0;

        double next = ThermalSystem.Step(hot, 0.0, 0.0, m, 1.0 / 60.0);

        Assert.True(next < hot, "should cool with no friction input");
        Assert.True(next >= m.AmbientTemperature, "should not overshoot below ambient in one step");
    }

    [Fact]
    public void Temperature_StaysWithinMaterialBounds_UnderExtremeInput()
    {
        MaterialProfile m = MaterialProfile.DefaultSteel;
        double temp = m.AmbientTemperature;

        // Hammer with huge friction for many steps; must never exceed Max.
        for (int i = 0; i < 100000; i++)
        {
            temp = ThermalSystem.Step(temp, 1e9, 1e9, m, 1.0 / 60.0);
            Assert.InRange(temp, m.MinTemperature, m.MaxTemperature);
        }

        // Now cool hard for many steps; must never fall below Min.
        for (int i = 0; i < 100000; i++)
        {
            temp = ThermalSystem.Step(temp, 0.0, 0.0, m, 1.0 / 60.0);
            Assert.InRange(temp, m.MinTemperature, m.MaxTemperature);
        }
    }

    [Fact]
    public void RegenScale_SlowsWhenOverheatedAndGrinding()
    {
        double nominal = ThermalSystem.RegenScale(false, false, 0.3, 0.6);
        double overheated = ThermalSystem.RegenScale(true, false, 0.3, 0.6);
        double both = ThermalSystem.RegenScale(true, true, 0.3, 0.6);

        Assert.Equal(1.0, nominal, 12);
        Assert.True(overheated < nominal);
        Assert.True(both < overheated);
        Assert.InRange(both, 0.0, 1.0);
    }
}
