# SampleApp

Public API. Each line: source line (L), signature, then the XML summary when present. Members are indented under their type.

## RepoContext.Tests/Fixtures/SampleApp/Models/Customer.cs
- L4 `public class Customer`: A customer account.
  - L7 `public int Id { get; set; }`: Gets or sets the customer id.
  - L9 `public string Name { get; set; }`
  - L13 `public void Rename(string newName)`: Renames the customer.

## RepoContext.Tests/Fixtures/SampleApp/Services/IOrderService.cs
- L4 `public interface IOrderService`: Contract for order processing.
  - L7 `int Count { get; }`: Number of orders placed.

## RepoContext.Tests/Fixtures/SampleApp/Services/OrderService.cs
- L6 `public sealed class OrderService : IOrderService`: Places orders for customers.
  - L11 `public int PlaceOrder(Customer customer, decimal amount)`: Places an order and returns its number.
  - L17 `public int Count { get; }`
  - L19 `public void Cancel(int orderNumber)`

