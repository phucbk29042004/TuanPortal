using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Extensions;
using TuanBE.Models.Dtos;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly CarStoreContext _context;

    public CartController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<CartResponse>> GetCart()
    {
        var cart = await LoadCartAsync();
        return MapCart(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> AddItem([FromBody] CartItemRequest request)
    {
        var cart = await LoadCartAsync();
        var car = await _context.Cars.FirstOrDefaultAsync(c => c.Id == request.CarId && c.IsActive);
        if (car is null)
        {
            return NotFound("Car not found.");
        }

        var existing = cart.Items.FirstOrDefault(i => i.CarId == request.CarId);
        if (existing is null)
        {
            cart.Items.Add(new Models.Entities.CartItem
            {
                CarId = car.Id,
                Quantity = request.Quantity,
                UnitPrice = car.Price
            });
        }
        else
        {
            existing.Quantity += request.Quantity;
        }

        await _context.SaveChangesAsync();
        await _context.Entry(cart).Collection(c => c.Items).Query().Include(i => i.Car).LoadAsync();

        return MapCart(cart);
    }

    [HttpPut("items/{carId:int}")]
    public async Task<ActionResult<CartResponse>> UpdateItem(int carId, [FromBody] CartItemRequest request)
    {
        var cart = await LoadCartAsync();
        var item = cart.Items.FirstOrDefault(i => i.CarId == carId);
        if (item is null)
        {
            return NotFound();
        }

        if (request.Quantity <= 0)
        {
            _context.CartItems.Remove(item);
        }
        else
        {
            item.Quantity = request.Quantity;
        }

        await _context.SaveChangesAsync();
        await _context.Entry(cart).Collection(c => c.Items).Query().Include(i => i.Car).LoadAsync();

        return MapCart(cart);
    }

    [HttpDelete("items/{carId:int}")]
    public async Task<ActionResult<CartResponse>> RemoveItem(int carId)
    {
        var cart = await LoadCartAsync();
        var item = cart.Items.FirstOrDefault(i => i.CarId == carId);
        if (item is null)
        {
            return NotFound();
        }

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        await _context.Entry(cart).Collection(c => c.Items).Query().Include(i => i.Car).LoadAsync();

        return MapCart(cart);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var cart = await LoadCartAsync();
        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<Models.Entities.Cart> LoadCartAsync()
    {
        var userId = User.GetUserId() ?? throw new UnauthorizedAccessException();

        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Car)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart is not null)
        {
            return cart;
        }

        cart = new Models.Entities.Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();

        await _context.Entry(cart).Collection(c => c.Items).LoadAsync();

        return cart;
    }

    private static CartResponse MapCart(Models.Entities.Cart cart)
    {
        var items = cart.Items.Select(i => new CartItemResponse(
            i.CarId,
            i.Car.Make,
            i.Car.Model,
            i.UnitPrice,
            i.Quantity,
            i.UnitPrice * i.Quantity,
            i.Car.ImageUrl)).ToList();

        var total = items.Sum(i => i.LineAmount);
        return new CartResponse(items, total);
    }
}

