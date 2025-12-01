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
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly CarStoreContext _context;

    public OrdersController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<CreateOrderResponse>> CreateOrder()
    {
        var userId = User.GetUserId() ?? throw new UnauthorizedAccessException();

        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Car)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is null || cart.Items.Count == 0)
        {
            return BadRequest("Cart is empty.");
        }

        var order = new Order
        {
            UserId = userId,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                CarId = item.CarId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.Items);

        await _context.SaveChangesAsync();

        return new CreateOrderResponse(order.Id, order.TotalAmount);
    }

    [HttpGet]
    public async Task<IEnumerable<OrderResponse>> GetMyOrders()
    {
        var userId = User.GetUserId() ?? throw new UnauthorizedAccessException();

        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Include(o => o.Items)
            .ThenInclude(i => i.Car)
            .ToListAsync();

        return orders.Select(MapOrder);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetOrder(int id)
    {
        var userId = User.GetUserId() ?? throw new UnauthorizedAccessException();

        var order = await _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Car)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null)
        {
            return NotFound();
        }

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

