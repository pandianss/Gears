namespace GearWars.Domain;

/// <summary>
/// Stable identifier for a gear participating in a match.
/// Value type to avoid heap allocation in the per-tick hot path.
/// </summary>
public readonly struct GearId : System.IEquatable<GearId>
{
    /// <summary>The raw underlying identifier value.</summary>
    public readonly int Value;

    /// <summary>Creates a gear identifier from a raw value.</summary>
    public GearId(int value) => Value = value;

    /// <inheritdoc/>
    public bool Equals(GearId other) => Value == other.Value;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GearId other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Value;

    /// <summary>Equality operator.</summary>
    public static bool operator ==(GearId a, GearId b) => a.Value == b.Value;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(GearId a, GearId b) => a.Value != b.Value;

    /// <inheritdoc/>
    public override string ToString() => $"Gear({Value})";
}

/// <summary>
/// Index of a structural sector within a gear (0..SectorCount-1).
/// Stored as a byte because a gear has at most 16 sectors.
/// </summary>
public readonly struct SectorId : System.IEquatable<SectorId>
{
    /// <summary>The raw sector index (0..15).</summary>
    public readonly byte Value;

    /// <summary>Creates a sector identifier from a raw index.</summary>
    public SectorId(byte value) => Value = value;

    /// <inheritdoc/>
    public bool Equals(SectorId other) => Value == other.Value;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is SectorId other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Value;

    /// <summary>Equality operator.</summary>
    public static bool operator ==(SectorId a, SectorId b) => a.Value == b.Value;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(SectorId a, SectorId b) => a.Value != b.Value;

    /// <inheritdoc/>
    public override string ToString() => $"Sector({Value})";
}
