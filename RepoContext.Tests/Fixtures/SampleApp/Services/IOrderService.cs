namespace SampleApp.Services;

/// <summary>Contract for order processing.</summary>
public interface IOrderService
{
    /// <summary>Number of orders placed.</summary>
    int Count { get; }
}
