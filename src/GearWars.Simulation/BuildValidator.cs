using GearWars.Domain;

namespace GearWars.Simulation;

/// <summary>
/// Pure validation of a candidate build against an authored <see cref="BuildBudget"/>.
/// A build that violates weight, power, heat, or the 8..16 sector-count rule is
/// rejected (mirrors the design doc's server-side budget validation).
/// </summary>
public static class BuildValidator
{
    /// <summary>
    /// Validates <paramref name="cost"/> against <paramref name="budget"/>.
    /// Returns a result whose <see cref="BuildValidationResult.Reasons"/> is
    /// <see cref="BuildRejectionReason.None"/> when the build is legal.
    /// </summary>
    public static BuildValidationResult Validate(in BuildCost cost, in BuildBudget budget)
    {
        BuildRejectionReason reasons = BuildRejectionReason.None;

        if (!IsFinite(cost.Weight) || !IsFinite(cost.Power) || !IsFinite(cost.Heat)
            || cost.Weight < 0.0 || cost.Power < 0.0 || cost.Heat < 0.0)
        {
            reasons |= BuildRejectionReason.InvalidCost;
        }

        if (cost.SectorCount < GearSimulationState.MinSectors
            || cost.SectorCount > GearSimulationState.MaxSectors)
        {
            reasons |= BuildRejectionReason.SectorCountOutOfRange;
        }

        if (cost.Weight > budget.MaxWeight)
        {
            reasons |= BuildRejectionReason.OverWeight;
        }

        if (cost.Power > budget.MaxPower)
        {
            reasons |= BuildRejectionReason.OverPower;
        }

        if (cost.Heat > budget.MaxHeat)
        {
            reasons |= BuildRejectionReason.OverHeat;
        }

        return new BuildValidationResult(reasons);
    }

    private static bool IsFinite(double v) => !double.IsNaN(v) && !double.IsInfinity(v);
}
