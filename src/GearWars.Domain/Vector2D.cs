namespace GearWars.Domain;

/// <summary>
/// A minimal engine-agnostic 2D vector using <see cref="double"/> for
/// deterministic, engine-independent math. Deliberately does NOT depend on
/// any game engine's vector type. Immutable value type.
/// <para>Units: positions in meters, velocities in meters/second unless a member
/// documents otherwise.</para>
/// </summary>
public readonly struct Vector2D : System.IEquatable<Vector2D>
{
    /// <summary>X component.</summary>
    public readonly double X;

    /// <summary>Y component.</summary>
    public readonly double Y;

    /// <summary>Constructs a vector from components.</summary>
    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>The zero vector.</summary>
    public static Vector2D Zero => new Vector2D(0.0, 0.0);

    /// <summary>Squared magnitude (avoids a sqrt when only comparisons are needed).</summary>
    public double LengthSquared => (X * X) + (Y * Y);

    /// <summary>Euclidean magnitude.</summary>
    public double Length => System.Math.Sqrt(LengthSquared);

    /// <summary>Vector addition.</summary>
    public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);

    /// <summary>Vector subtraction.</summary>
    public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);

    /// <summary>Scalar multiplication.</summary>
    public static Vector2D operator *(Vector2D a, double s) => new Vector2D(a.X * s, a.Y * s);

    /// <summary>Scalar multiplication (scalar first).</summary>
    public static Vector2D operator *(double s, Vector2D a) => new Vector2D(a.X * s, a.Y * s);

    /// <summary>Dot product.</summary>
    public double Dot(Vector2D other) => (X * other.X) + (Y * other.Y);

    /// <summary>
    /// Returns a unit-length copy, or <see cref="Zero"/> if the vector is
    /// (near) zero length. Never throws; safe in the hot path.
    /// </summary>
    public Vector2D Normalized()
    {
        double len = Length;
        if (len < 1e-12)
        {
            return Zero;
        }

        double inv = 1.0 / len;
        return new Vector2D(X * inv, Y * inv);
    }

    /// <inheritdoc/>
    public bool Equals(Vector2D other) => X.Equals(other.X) && Y.Equals(other.Y);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Vector2D other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => System.HashCode.Combine(X, Y);

    /// <inheritdoc/>
    public override string ToString() => $"({X:0.###}, {Y:0.###})";
}
