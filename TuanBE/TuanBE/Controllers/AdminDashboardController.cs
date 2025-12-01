using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Models.Dtos;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/admin/stats")]
[Authorize(Policy = "AdminOnly")]
public class AdminDashboardController : ControllerBase
{
    private readonly CarStoreContext _context;

    public AdminDashboardController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<DashboardStatsResponse> GetStats()
    {
        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var yearStart = new DateTime(today.Year, 1, 1);
        var tomorrow = today.AddDays(1);

        var totalCars = await _context.Cars.CountAsync();
        var totalOrders = await _context.Orders.CountAsync();
        var totalUsers = await _context.Users.CountAsync();

        var paidPayments = _context.Payments.Where(p => p.Status == "Paid" && p.PaidAt != null);

        var revenueToday = await paidPayments
            .Where(p => p.PaidAt >= today && p.PaidAt < tomorrow)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var revenueThisMonth = await paidPayments
            .Where(p => p.PaidAt >= monthStart && p.PaidAt < monthStart.AddMonths(1))
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var revenueThisYear = await paidPayments
            .Where(p => p.PaidAt >= yearStart && p.PaidAt < yearStart.AddYears(1))
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var ordersToday = await _context.Orders
            .Where(o => o.CreatedAt >= today && o.CreatedAt < tomorrow)
            .CountAsync();

        var ordersThisMonth = await _context.Orders
            .Where(o => o.CreatedAt >= monthStart && o.CreatedAt < monthStart.AddMonths(1))
            .CountAsync();

        var ordersThisYear = await _context.Orders
            .Where(o => o.CreatedAt >= yearStart && o.CreatedAt < yearStart.AddYears(1))
            .CountAsync();

        var paymentGroups = await paidPayments
            .GroupBy(p => p.Provider)
            .Select(g => new PaymentMethodStat(
                g.Key,
                g.Count(),
                g.Sum(x => x.Amount)))
            .ToListAsync();

        return new DashboardStatsResponse(
            totalCars,
            totalOrders,
            totalUsers,
            revenueToday,
            revenueThisMonth,
            revenueThisYear,
            ordersToday,
            ordersThisMonth,
            ordersThisYear,
            paymentGroups);
    }
}

