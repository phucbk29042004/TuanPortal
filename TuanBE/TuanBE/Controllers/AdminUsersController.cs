using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Models.Entities;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = "AdminOnly")]
public class AdminUsersController : ControllerBase
{
    private readonly CarStoreContext _context;

    public AdminUsersController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IEnumerable<object>> GetUsers()
    {
        var users = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return users.Select(u => new
        {
            u.Id,
            u.FullName,
            u.Email,
            u.Role,
            u.IsActive,
            u.CreatedAt
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return NotFound();

        return new
        {
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt
        };
    }

    public record AdminUpsertUserRequest(string FullName, string Email, string Role, bool IsActive, string? Password);

    [HttpPost]
    public async Task<ActionResult<object>> CreateUser([FromBody] AdminUpsertUserRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return Conflict("Email already exists.");
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email.Trim().ToLowerInvariant(),
            Role = request.Role,
            IsActive = request.IsActive,
            PasswordHash = request.Password is not null
                ? BCrypt.Net.BCrypt.HashPassword(request.Password)
                : BCrypt.Net.BCrypt.HashPassword("123456"),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new
        {
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] AdminUpsertUserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return NotFound();

        user.FullName = request.FullName;
        user.Email = request.Email.Trim().ToLowerInvariant();
        user.Role = string.IsNullOrWhiteSpace(request.Role) ? user.Role : request.Role;
        user.IsActive = request.IsActive;

        if (!string.IsNullOrEmpty(request.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null) return NotFound();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}


