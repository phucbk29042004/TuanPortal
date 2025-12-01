using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuanBE.Data;
using TuanBE.Models.Dtos;
using TuanBE.Extensions;

namespace TuanBE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly CarStoreContext _context;

    public UsersController(CarStoreContext context)
    {
        _context = context;
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> Update(int id, [FromBody] UpdateUserRequest request)
    {
        var currentUserId = User.GetUserId();
        var isAdmin = User.IsAdmin();

        if (currentUserId is null)
        {
            return Unauthorized();
        }

        if (!isAdmin && currentUserId != id)
        {
            return Forbid();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
        {
            return NotFound();
        }

        user.FullName = request.FullName;
        if (isAdmin)
        {
            user.IsActive = request.IsActive;
        }

        await _context.SaveChangesAsync();

        return new UserResponse(user.Id, user.FullName, user.Email, user.Role, user.IsActive, user.CreatedAt);
    }
}

