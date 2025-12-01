namespace TuanBE.Models.Dtos;

public record RegisterRequest(string FullName, string Email, string Password, bool IsAdmin = false);

public record LoginRequest(string Email, string Password);

public record AuthResponse(int UserId, string FullName, string Email, string Role, string Token);

