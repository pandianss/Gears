namespace GearWars.Domain;

/// <summary>
/// The complete authoritative state of a single gear at one instant.
/// <para>Designed for the deterministic per-tick hot path: sectors live in an
/// inline fixed-capacity buffer (<see cref="MaxSectors"/>) so a full gear state
/// is a value type with no heap allocation. Copying a state is a struct copy.</para>
/// <para>Angles are in radians. Positions in meters, velocities in m/s,
/// angular velocity in rad/s, mass in kg, inertia in kg·m².</para>
/// </summary>
public struct GearSimulationState
{
    /// <summary>Minimum authoritative sectors a gear may have.</summary>
    public const int MinSectors = 8;

    /// <summary>Maximum authoritative sectors a gear may have.</summary>
    public const int MaxSectors = 16;

    private SectorBuffer _sectors;

    /// <summary>Identifier of this gear.</summary>
    public GearId Id;

    /// <summary>Number of sectors currently populated (8..16).</summary>
    public int SectorCount;

    /// <summary>Center-of-mass position of the gear hub in world space (m).</summary>
    public Vector2D Position;

    /// <summary>Linear velocity of the gear (m/s).</summary>
    public Vector2D Velocity;

    /// <summary>Orientation angle of the gear, in radians.</summary>
    public double Orientation;

    /// <summary>Angular velocity of the gear, in rad/s.</summary>
    public double AngularVelocity;

    /// <summary>Total mass recomputed from surviving sectors (kg).</summary>
    public double Mass;

    /// <summary>Rotational inertia about the hub recomputed from sectors (kg·m²).</summary>
    public double Inertia;

    /// <summary>
    /// Center of mass offset from the hub, recomputed from surviving sectors (m).
    /// Recomputed at boundaries; never accumulated incrementally.
    /// </summary>
    public Vector2D CenterOfMass;

    /// <summary>Shared regenerating tactical resource for this gear.</summary>
    public KineticEnergy Energy;

    /// <summary>Material curve governing thermal + damage behavior.</summary>
    public MaterialProfile Material;

    /// <summary>True when the gear is currently overheated (regen slowed).</summary>
    public bool Overheated;

    /// <summary>Reads the sector at <paramref name="index"/> (0..SectorCount-1).</summary>
    public Sector GetSector(int index)
    {
        if ((uint)index >= (uint)SectorCount)
        {
            throw new System.ArgumentOutOfRangeException(nameof(index));
        }

        return _sectors[index];
    }

    /// <summary>Writes the sector at <paramref name="index"/> (0..SectorCount-1).</summary>
    public void SetSector(int index, Sector sector)
    {
        if ((uint)index >= (uint)SectorCount)
        {
            throw new System.ArgumentOutOfRangeException(nameof(index));
        }

        _sectors[index] = sector;
    }

    /// <summary>
    /// Appends a sector, growing <see cref="SectorCount"/>. Throws if capacity
    /// (<see cref="MaxSectors"/>) is exceeded. Used only during build/setup.
    /// </summary>
    public void AddSector(Sector sector)
    {
        if (SectorCount >= MaxSectors)
        {
            throw new System.InvalidOperationException("Gear cannot exceed 16 sectors.");
        }

        _sectors[SectorCount] = sector;
        SectorCount++;
    }

    /// <summary>
    /// Inline fixed-capacity storage for up to 16 sectors. Avoids a heap array so
    /// the whole gear state remains a copyable value type in the hot path.
    /// </summary>
    [System.Runtime.CompilerServices.InlineArray(MaxSectors)]
    private struct SectorBuffer
    {
        private Sector _element0;
    }
}
