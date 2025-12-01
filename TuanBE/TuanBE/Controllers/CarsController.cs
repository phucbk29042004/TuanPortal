using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Models.Dtos;
using TuanBE.Models.Entities;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly CarStoreContext _context;

    public CarsController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CarSummaryResponse>>> GetCars([FromQuery] CarFilterRequest request)
    {
        var query = _context.Cars.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.ToLowerInvariant();
            query = query.Where(c =>
                c.Make.ToLower().Contains(keyword) ||
                c.Model.ToLower().Contains(keyword) ||
                (c.Description != null && c.Description.ToLower().Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(request.Make))
        {
            query = query.Where(c => c.Make == request.Make);
        }

        if (request.YearFrom is not null)
        {
            query = query.Where(c => c.Year >= request.YearFrom);
        }

        if (request.YearTo is not null)
        {
            query = query.Where(c => c.Year <= request.YearTo);
        }

        if (request.PriceFrom is not null)
        {
            query = query.Where(c => c.Price >= request.PriceFrom);
        }

        if (request.PriceTo is not null)
        {
            query = query.Where(c => c.Price <= request.PriceTo);
        }

        if (request.MileageTo is not null)
        {
            query = query.Where(c => c.MileageKm <= request.MileageTo);
        }

        if (!string.IsNullOrWhiteSpace(request.Transmission))
        {
            query = query.Where(c => c.Transmission == request.Transmission);
        }

        if (!string.IsNullOrWhiteSpace(request.FuelType))
        {
            query = query.Where(c => c.FuelType == request.FuelType);
        }

        if (request.Featured is not null)
        {
            query = query.Where(c => c.IsFeatured == request.Featured);
        }

        query = query.Where(c => c.IsActive);

        var total = await query.CountAsync();
        var page = Math.Max(request.Page, 1);
        var size = Math.Min(Math.Max(request.PageSize, 1), 100);
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new CarSummaryResponse(c.Id, c.Make, c.Model, c.Year, c.Price, c.MileageKm, c.ImageUrl, c.IsFeatured))
            .ToListAsync();

        return new PagedResult<CarSummaryResponse>(items, page, size, total);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarDetailResponse>> GetById(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        return new CarDetailResponse(
            car.Id,
            car.Make,
            car.Model,
            car.Year,
            car.Price,
            car.MileageKm,
            car.Transmission,
            car.FuelType,
            car.Color,
            car.ImageUrl,
            car.Description,
            car.CreatedAt,
            car.IsFeatured,
            car.IsActive);
    }

    [HttpGet("latest")]
    public async Task<IEnumerable<CarSummaryResponse>> Latest([FromQuery] int take = 8)
    {
        var limit = Math.Min(Math.Max(take, 1), 20);
        return await _context.Cars
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.CreatedAt)
            .Take(limit)
            .Select(c => new CarSummaryResponse(c.Id, c.Make, c.Model, c.Year, c.Price, c.MileageKm, c.ImageUrl, c.IsFeatured))
            .ToListAsync();
    }

    [HttpGet("featured")]
    public async Task<IEnumerable<CarSummaryResponse>> Featured([FromQuery] int take = 6)
    {
        var limit = Math.Min(Math.Max(take, 1), 20);
        return await _context.Cars
            .Where(c => c.IsActive && c.IsFeatured)
            .OrderByDescending(c => c.CreatedAt)
            .Take(limit)
            .Select(c => new CarSummaryResponse(c.Id, c.Make, c.Model, c.Year, c.Price, c.MileageKm, c.ImageUrl, c.IsFeatured))
            .ToListAsync();
    }

    [HttpGet("~/api/admin/cars")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IEnumerable<CarDetailResponse>> AdminCars()
    {
        var cars = await _context.Cars
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return cars.Select(c => new CarDetailResponse(
            c.Id,
            c.Make,
            c.Model,
            c.Year,
            c.Price,
            c.MileageKm,
            c.Transmission,
            c.FuelType,
            c.Color,
            c.ImageUrl,
            c.Description,
            c.CreatedAt,
            c.IsFeatured,
            c.IsActive));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<CarDetailResponse>> Create([FromBody] UpsertCarRequest request)
    {
        var car = new Car
        {
            Make = request.Make,
            Model = request.Model,
            Year = request.Year,
            Price = request.Price,
            MileageKm = request.MileageKm,
            Transmission = request.Transmission,
            FuelType = request.FuelType,
            Color = request.Color,
            ImageUrl = request.ImageUrl,
            Description = request.Description,
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = car.Id }, new CarDetailResponse(
            car.Id,
            car.Make,
            car.Model,
            car.Year,
            car.Price,
            car.MileageKm,
            car.Transmission,
            car.FuelType,
            car.Color,
            car.ImageUrl,
            car.Description,
            car.CreatedAt,
            car.IsFeatured,
            car.IsActive));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<CarDetailResponse>> Update(int id, [FromBody] UpsertCarRequest request)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        car.Make = request.Make;
        car.Model = request.Model;
        car.Year = request.Year;
        car.Price = request.Price;
        car.MileageKm = request.MileageKm;
        car.Transmission = request.Transmission;
        car.FuelType = request.FuelType;
        car.Color = request.Color;
        car.ImageUrl = request.ImageUrl;
        car.Description = request.Description;
        car.IsFeatured = request.IsFeatured;
        car.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return new CarDetailResponse(
            car.Id,
            car.Make,
            car.Model,
            car.Year,
            car.Price,
            car.MileageKm,
            car.Transmission,
            car.FuelType,
            car.Color,
            car.ImageUrl,
            car.Description,
            car.CreatedAt,
            car.IsFeatured,
            car.IsActive);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car is null)
        {
            return NotFound();
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

