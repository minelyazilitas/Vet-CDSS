namespace VetCDSS.Domain.ValueObjects;

public class Age
{
    public int Years { get; private set; }
    public int Months { get; private set; }
    public int Days { get; private set; }

    public Age(int years, int months, int days)
    {
        if (years < 0 || months < 0 || days < 0)
            throw new ArgumentException("Age values cannot be negative.");

        Years = years;
        Months = months;
        Days = days;
    }

    public int TotalMonths => Years * 12 + Months;

    public override string ToString() => $"{Years}y {Months}m {Days}d";
}
