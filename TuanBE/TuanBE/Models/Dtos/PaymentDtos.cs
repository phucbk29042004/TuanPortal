namespace TuanBE.Models.Dtos;

public record CreatePaymentRequest(int OrderId, string Provider);

public record PaymentResponse(int PaymentId, string Provider, string Status, decimal Amount, string CheckoutUrl);

