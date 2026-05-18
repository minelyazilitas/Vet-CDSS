namespace VetCDSS.Domain.ValueObjects;

public class Dosage
{
    public decimal Amount { get; private set; }
    public string Unit { get; private set; }

    public Dosage(decimal amount, string unit)
    {
        if (amount <= 0)
            throw new ArgumentException("Dosage amount must be positive.");

        Amount = amount;
        Unit = unit;
    }

    public override string ToString() => $"{Amount} {Unit}";
}
