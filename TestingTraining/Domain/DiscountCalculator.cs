namespace TestingTraining.Domain;

public static class DiscountCalculator
{
    // Правило: скидка 10% начинается с total = 1000 включительно.
    public static decimal Calculate(decimal total)
    {
        if (total >= 1000m)
        {
            return total * 0.10m;
        }

        return 0m;
    }
}
