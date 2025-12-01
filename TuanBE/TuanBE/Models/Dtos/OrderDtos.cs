namespace TuanBE.Models.Dtos;

public record OrderItemResponse(int CarId, string Make, string Model, decimal UnitPrice, int Quantity, decimal LineAmount);

public record OrderResponse(int Id, int UserId, DateTime CreatedAt, string Status, decimal TotalAmount, IEnumerable<OrderItemResponse> Items);

public record CreateOrderResponse(int OrderId, decimal TotalAmount);

