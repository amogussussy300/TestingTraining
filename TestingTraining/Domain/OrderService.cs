namespace TestingTraining.Domain;

public sealed class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public decimal Place(string orderId, int quantity, decimal price)
    {
        if (!OrderValidator.IsValid(quantity, price))
        {
            throw new ArgumentException("Invalid order", nameof(price));
        }

        decimal total = quantity * price;
        decimal discount = DiscountCalculator.Calculate(total);
        decimal result = total - discount;

        _repository.Save(orderId);

        return result;
    }
}
