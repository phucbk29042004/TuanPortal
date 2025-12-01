namespace TuanBE.Models.Dtos;

public record CartItemRequest(int CarId, int Quantity);

public record CartItemResponse(int CarId, string Make, string Model, decimal UnitPrice, int Quantity, decimal LineAmount, string? ImageUrl);

public record CartResponse(IReadOnlyCollection<CartItemResponse> Items, decimal Total);

