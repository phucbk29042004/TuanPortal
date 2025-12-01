using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Extensions;
using TuanBE.Models.Dtos;
using TuanBE.Models.Entities;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly CarStoreContext _context;

    public PaymentsController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpPost("create")]
    [Authorize]
    public async Task<ActionResult<PaymentResponse>> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        var userId = User.GetUserId() ?? throw new UnauthorizedAccessException();

        var order = await _context.Orders
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.UserId == userId);

        if (order is null)
        {
            return NotFound("Order not found.");
        }

        if (order.Payment is not null)
        {
            _context.Payments.Remove(order.Payment);
        }

        var normalizedProvider = request.Provider;
        var payment = new Payment
        {
            OrderId = order.Id,
            Provider = normalizedProvider,
            Amount = order.TotalAmount,
            Status = "Initiated",
            MetaJson = JsonSerializer.Serialize(new { redirect = "simulated" })
        };

        // Đối với các phương thức không qua cổng (tiền mặt/thẻ), coi như thanh toán thành công ngay
        if (!string.Equals(normalizedProvider, "VNPay", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(normalizedProvider, "MoMo", StringComparison.OrdinalIgnoreCase))
        {
            payment.Status = "Paid";
            payment.PaidAt = DateTime.UtcNow;
            order.Status = "Paid";
        }

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        var checkoutUrl = $"https://payments.example.com/{normalizedProvider.ToLower()}?orderId={order.Id}";

        return new PaymentResponse(payment.Id, payment.Provider, payment.Status, payment.Amount, checkoutUrl);
    }

    [HttpGet("vnpay-return")]
    [AllowAnonymous]
    public async Task<IActionResult> VnPayReturn([FromQuery] int orderId, [FromQuery] string status = "success")
    {
        return await HandleGatewayCallback(orderId, "VNPay", status);
    }

    [HttpGet("momo-return")]
    [AllowAnonymous]
    public async Task<IActionResult> MoMoReturn([FromQuery] int orderId, [FromQuery] string status = "success")
    {
        return await HandleGatewayCallback(orderId, "MoMo", status);
    }

    private async Task<IActionResult> HandleGatewayCallback(int orderId, string provider, string status)
    {
        var payment = await _context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.OrderId == orderId && p.Provider == provider);

        if (payment is null)
        {
            return NotFound("Payment not found.");
        }

        var succeeded = status.Equals("success", StringComparison.OrdinalIgnoreCase);
        payment.Status = succeeded ? "Paid" : "Failed";
        payment.PaidAt = succeeded ? DateTime.UtcNow : null;
        payment.Order.Status = succeeded ? "Paid" : "PendingPayment";

        await _context.SaveChangesAsync();

        return Ok(new
        {
            orderId,
            provider,
            payment.Status
        });
    }
}

