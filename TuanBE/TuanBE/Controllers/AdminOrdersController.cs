using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Models.Dtos;
using TuanBE.Models.Entities;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Policy = "AdminOnly")]
public class AdminOrdersController : ControllerBase
{
    private readonly CarStoreContext _context;

    public AdminOrdersController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<PagedResult<OrderResponse>> GetOrders([FromQuery] AdminOrdersFilter filter)
    {
        var query = _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Car)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = query.Where(o => o.Status == filter.Status);
        }

        var total = await query.CountAsync();
        var page = Math.Max(filter.Page, 1);
        var size = Math.Min(Math.Max(filter.PageSize, 1), 100);

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var items = orders.Select(MapOrder).ToList();
        return new PagedResult<OrderResponse>(items, page, size, total);
    }

    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var allowedStatuses = new[] { "Pending", "PendingPayment", "Paid", "Delivered", "Cancelled" };
        if (!allowedStatuses.Contains(request.Status))
        {
            return BadRequest("Invalid status.");
        }

        var order = await _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Car)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        order.Status = request.Status;
        await _context.SaveChangesAsync();

        return MapOrder(order);
    }

    private static OrderResponse MapOrder(Order order) =>
        new(order.Id,
            order.UserId,
            order.CreatedAt,
            order.Status,
            order.TotalAmount,
            order.Items.Select(i => new OrderItemResponse(
                i.CarId,
                i.Car.Make,
                i.Car.Model,
                i.UnitPrice,
                i.Quantity,
                i.UnitPrice * i.Quantity)));
}

