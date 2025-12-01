namespace TuanBE.Models.Dtos;

public record UpdateOrderStatusRequest(string Status);

public record AdminOrdersFilter(int Page = 1, int PageSize = 20, string? Status = null);

public record PaymentMethodStat(string Provider, int Count, decimal Amount);

public record DashboardStatsResponse(
    int TotalCars,
    int TotalOrders,
    int TotalUsers,
    decimal RevenueToday,
    decimal RevenueThisMonth,
    decimal RevenueThisYear,
    int OrdersToday,
    int OrdersThisMonth,
    int OrdersThisYear,
    IReadOnlyCollection<PaymentMethodStat> PaymentMethods);

