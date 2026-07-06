namespace GearWars.Domain;

/// <summary>
/// Authored ranked-build budget. Every legal build must satisfy weight, power,
/// and heat ceilings (per the design doc's "Build budgets"). Immutable.
/// </summary>
public readonly struct BuildBudget
{
    /// <summary>Maximum total mass (kg) a build may use.</summary>
    public readonly double MaxWeight;

    /// <summary>Maximum total power draw (abstract power units) a build may use.</summary>
    public readonly double MaxPower;

    /// <summary>Maximum authored heat capacity/load a build may use.</summary>
    public readonly double MaxHeat;

    /// <summary>Constructs a build budget.</summary>
    public BuildBudget(double maxWeight, double maxPower, double maxHeat)
    {
        MaxWeight = maxWeight;
        MaxPower = maxPower;
        MaxHeat = maxHeat;
    }

    /// <summary>A default ranked budget for tests/examples.</summary>
    public static BuildBudget DefaultRanked => new BuildBudget(maxWeight: 120.0, maxPower: 100.0, maxHeat: 100.0);
}

/// <summary>
/// The measured cost of a candidate build, checked against a <see cref="BuildBudget"/>.
/// </summary>
public readonly struct BuildCost
{
    /// <summary>Total build mass (kg).</summary>
    public readonly double Weight;

    /// <summary>Total power draw (abstract power units).</summary>
    public readonly double Power;

    /// <summary>Total heat load (authored units).</summary>
    public readonly double Heat;

    /// <summary>Number of sectors in the build (must be 8..16).</summary>
    public readonly int SectorCount;

    /// <summary>Constructs a build cost.</summary>
    public BuildCost(double weight, double power, double heat, int sectorCount)
    {
        Weight = weight;
        Power = power;
        Heat = heat;
        SectorCount = sectorCount;
    }
}

/// <summary>Reasons a build may be rejected. Flags so multiple can combine.</summary>
[System.Flags]
public enum BuildRejectionReason
{
    /// <summary>Build is valid.</summary>
    None = 0,

    /// <summary>Fewer than 8 or more than 16 sectors.</summary>
    SectorCountOutOfRange = 1,

    /// <summary>Weight exceeds the budget.</summary>
    OverWeight = 2,

    /// <summary>Power exceeds the budget.</summary>
    OverPower = 4,

    /// <summary>Heat exceeds the budget.</summary>
    OverHeat = 8,

    /// <summary>A cost value was negative or non-finite.</summary>
    InvalidCost = 16,
}

/// <summary>Result of validating a build against a budget.</summary>
public readonly struct BuildValidationResult
{
    /// <summary>Combined rejection reasons; <see cref="BuildRejectionReason.None"/> means valid.</summary>
    public readonly BuildRejectionReason Reasons;

    /// <summary>Constructs a validation result.</summary>
    public BuildValidationResult(BuildRejectionReason reasons) => Reasons = reasons;

    /// <summary>True when the build satisfies all budget constraints.</summary>
    public bool IsValid => Reasons == BuildRejectionReason.None;
}
