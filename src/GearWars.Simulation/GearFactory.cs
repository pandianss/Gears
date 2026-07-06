using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Convenience construction of valid <see cref="GearSimulationState"/> instances
/// with sectors laid out evenly around the hub. Not used in the per-tick hot
/// path; intended for setup/tests/hosts.
/// </summary>
public static class GearFactory
{
    /// <summary>
    /// Builds a radially symmetric gear with <paramref name="sectorCount"/>
    /// sectors (clamped to 8..16) evenly spaced around the hub, then recomputes
    /// its mass distribution at the setup boundary.
    /// </summary>
    /// <param name="id">Gear identifier.</param>
    /// <param name="sectorCount">Desired sector count (clamped to 8..16).</param>
    /// <param name="sectorMass">Mass of each intact sector (kg).</param>
    /// <param name="radius">Radial distance of each sector's mass center (m).</param>
    /// <param name="teethPerSector">Initial teeth per sector.</param>
    /// <param name="material">Material curve.</param>
    /// <param name="energy">Initial kinetic-energy pool.</param>
    public static GearSimulationState CreateRadial(
        GearId id,
        int sectorCount,
        double sectorMass,
        double radius,
        byte teethPerSector,
        MaterialProfile material,
        KineticEnergy energy)
    {
        if (sectorCount < GearSimulationState.MinSectors)
        {
            sectorCount = GearSimulationState.MinSectors;
        }
        else if (sectorCount > GearSimulationState.MaxSectors)
        {
            sectorCount = GearSimulationState.MaxSectors;
        }

        GearSimulationState state = default;
        state.Id = id;
        state.Material = material;
        state.Energy = energy;
        state.Position = Vector2D.Zero;
        state.Velocity = Vector2D.Zero;
        state.Orientation = 0.0;
        state.AngularVelocity = 0.0;
        state.Overheated = false;

        double twoPi = 2.0 * System.Math.PI;
        for (int i = 0; i < sectorCount; i++)
        {
            double angle = twoPi * i / sectorCount; // radians, evenly spaced
            Sector s = new Sector(
                integrity: 1.0,
                temperature: material.AmbientTemperature,
                angle: angle,
                mass: sectorMass,
                radius: radius,
                teethRemaining: teethPerSector,
                teethMax: teethPerSector,
                exposed: false);
            state.AddSector(s);
        }

        GearMassDistribution.Apply(ref state);
        return state;
    }
}
