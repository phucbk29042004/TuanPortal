namespace TuanBE.Models.Dtos;

public record CarFilterRequest(
    string? Keyword,
    string? Make,
    int? YearFrom,
    int? YearTo,
    decimal? PriceFrom,
    decimal? PriceTo,
    int? MileageTo,
    string? Transmission,
    string? FuelType,
    bool? Featured,
    int Page = 1,
    int PageSize = 12);

public record UpsertCarRequest(
    string Make,
    string Model,
    int Year,
    decimal Price,
    int MileageKm,
    string? Transmission,
    string? FuelType,
    string? Color,
    string? ImageUrl,
    string? Description,
    bool IsFeatured = false,
    bool IsActive = true);

public record CarSummaryResponse(
    int Id,
    string Make,
    string Model,
    int Year,
    decimal Price,
    int MileageKm,
    string? ImageUrl,
    bool IsFeatured);

public record CarDetailResponse(
    int Id,
    string Make,
    string Model,
    int Year,
    decimal Price,
    int MileageKm,
    string? Transmission,
    string? FuelType,
    string? Color,
    string? ImageUrl,
    string? Description,
    DateTime CreatedAt,
    bool IsFeatured,
    bool IsActive);

public record PagedResult<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalItems);

