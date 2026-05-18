namespace VetCDSS.Domain.ValueObjects;

public class Weight
{
    public decimal Value { get; private set; }
    public string Unit { get; private set; }

    public Weight(decimal value, string unit = "kg")
    {
        if (value <= 0)
            throw new ArgumentException("Weight must be positive.");

        Value = value;
        Unit = unit;
    }

    public decimal ToKilograms() => Unit.ToLower() == "g" ? Value / 1000m : Value;

    public override string ToString() => $"{Value} {Unit}";
}
