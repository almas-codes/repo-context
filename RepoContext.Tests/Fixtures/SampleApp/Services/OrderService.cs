using SampleApp.Models;

namespace SampleApp.Services;

/// <summary>Places orders for customers.</summary>
public sealed class OrderService : IOrderService
{
    private int count;

    /// <summary>Places an order and returns its number.</summary>
    public int PlaceOrder(Customer customer, decimal amount)
    {
        count++;
        return count;
    }

    public int Count => count;

    public void Cancel(int orderNumber) { }
}
