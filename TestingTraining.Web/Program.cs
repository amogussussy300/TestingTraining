using TestingTraining.Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content(Page(""), "text/html; charset=utf-8"));

app.MapPost("/order", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    string? quantityRaw = form["quantity"];
    string? priceRaw = form["price"];

    if (!int.TryParse(quantityRaw, out int quantity) ||
        !decimal.TryParse(priceRaw, out decimal price) ||
        !OrderValidator.IsValid(quantity, price))
    {
        return Results.Content(Page("Введите корректные quantity и price"), "text/html; charset=utf-8");
    }

    decimal total = quantity * price;
    decimal discount = DiscountCalculator.Calculate(total);
    decimal result = total - discount;

    return Results.Content(Page($"Итого: {result}"), "text/html; charset=utf-8");
});

app.Run();

static string Page(string message) => $$"""
<!DOCTYPE html>
<html lang="ru">
<head><meta charset="utf-8"><title>Order</title></head>
<body>
  <h1>Оформление заказа</h1>
  <form method="post" action="/order">
    <label>Quantity <input id="quantity" name="quantity" type="number" /></label>
    <label>Price <input id="price" name="price" type="number" step="0.01" /></label>
    <button id="submit" type="submit">Submit</button>
  </form>
  <p id="result">{{message}}</p>
</body>
</html>
""";
