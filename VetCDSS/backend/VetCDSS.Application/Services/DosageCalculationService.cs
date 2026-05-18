namespace VetCDSS.Application.Services;

public class DosageCalculationService
{
    public decimal Calculate(Drug drug, Animal animal)
    {
        var weightKg = animal.Weight.ToKilograms();
        return Math.Round(drug.DefaultDosagePerKg * weightKg, 2);
    }

    public decimal CalculateWithAdjustment(Drug drug, Animal animal, decimal adjustmentFactor)
    {
        var base_ = Calculate(drug, animal);
        return Math.Round(base_ * adjustmentFactor, 2);
    }
}
