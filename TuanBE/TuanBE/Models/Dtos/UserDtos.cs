namespace TuanBE.Models.Dtos;

public record UpdateUserRequest(string FullName, bool IsActive);

public record UserResponse(int Id, string FullName, string Email, string Role, bool IsActive, DateTime CreatedAt);

