using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Recomputed mass properties of a gear derived FROM its surviving sectors.
/// Value type. Center of mass is expressed relative to the hub (m).
/// </summary>
public readonly struct MassProperties
{
    /// <summary>Total mass of surviving sectors (kg). Always &gt; 0 for a valid gear.</summary>
    public readonly double Mass;

    /// <summary>Rotational inertia about the hub (kg·m²). Always &gt; 0 for a valid gear.</summary>
    public readonly double Inertia;

    /// <summary>Center of mass offset from the hub (m).</summary>
    public readonly Vector2D CenterOfMass;

    /// <summary>Constructs mass properties.</summary>
    public MassProperties(double mass, double inertia, Vector2D centerOfMass)
    {
        Mass = mass;
        Inertia = inertia;
        CenterOfMass = centerOfMass;
    }
}

/// <summary>
/// Pure recomputation of a gear's mass, rotational inertia, and center of mass
/// FROM its surviving (non-destroyed) sectors. This is called at controlled
/// boundaries (setup, and after a batch of damage) — never accumulated
/// incrementally — so numerical drift and arbitrary offsets cannot creep in.
/// </summary>
public static class GearMassDistribution
{
    /// <summary>
    /// A small positive floor so a gear that has lost (almost) all sectors still
    /// reports a positive, finite mass/inertia. Keeps downstream physics stable.
    /// </summary>
    public const double MinimumMass = 1e-4;

    /// <summary>Minimum inertia floor (kg·m²).</summary>
    public const double MinimumInertia = 1e-6;

    /// <summary>
    /// Recomputes <see cref="MassProperties"/> from the surviving sectors of a
    /// gear. Destroyed sectors (integrity 0) contribute nothing.
    /// <para>Each intact sector contributes its <see cref="Sector.Mass"/> scaled
    /// by its remaining integrity (a damaged sector is lighter/weaker), placed at
    /// polar (<see cref="Sector.Radius"/>, <see cref="Sector.Angle"/> in radians).
    /// Inertia is Σ m·r² about the hub. Center of mass is the mass-weighted mean
    /// position. All results are clamped to positive, finite floors.</para>
    /// </summary>
    public static MassProperties Recompute(in GearSimulationState state)
    {
        double totalMass = 0.0;
        double inertia = 0.0;
        double cxNum = 0.0;
        double cyNum = 0.0;

        int count = state.SectorCount;
        for (int i = 0; i < count; i++)
        {
            Sector s = state.GetSector(i);
            if (s.Integrity <= 0.0)
            {
                continue; // destroyed sector contributes no mass
            }

            double m = s.Mass * s.Integrity;
            if (m <= 0.0)
            {
                continue;
            }

            double x = s.Radius * System.Math.Cos(s.Angle);
            double y = s.Radius * System.Math.Sin(s.Angle);

            totalMass += m;
            inertia += m * s.Radius * s.Radius; // m·r² about the hub
            cxNum += m * x;
            cyNum += m * y;
        }

        if (totalMass < MinimumMass)
        {
            totalMass = MinimumMass;
        }

        if (inertia < MinimumInertia)
        {
            inertia = MinimumInertia;
        }

        Vector2D com = Vector2D.Zero;
        if (totalMass > 0.0)
        {
            com = new Vector2D(cxNum / totalMass, cyNum / totalMass);
        }

        return new MassProperties(totalMass, inertia, com);
    }

    /// <summary>
    /// Recomputes mass properties and writes them back onto the gear state at a
    /// boundary. Mutates <paramref name="state"/> in place (it is a struct passed
    /// by ref; no allocation).
    /// </summary>
    public static void Apply(ref GearSimulationState state)
    {
        MassProperties mp = Recompute(in state);
        state.Mass = mp.Mass;
        state.Inertia = mp.Inertia;
        state.CenterOfMass = mp.CenterOfMass;
    }
}
