namespace TestingTraining.Domain;

public static class OrderValidator
{
    // Правило: заказ валиден, только если quantity > 0 и price > 0.
    public static bool IsValid(int quantity, decimal price)
    {
        if (quantity > 0 && price > 0)
        {
            return true;
        }

        return false;
    }
}
