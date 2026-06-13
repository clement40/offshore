using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.DTOs;
using Offshore.Api.Models;

namespace Offshore.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null) return NotFound();

        return Ok(new UserResponse(user.Id, user.Email, user.ClerkId));
    }

    [HttpPost("me")]
    public async Task<IActionResult> SyncMe(SyncUserRequest dto)
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);

        if (user is null)
        {
            user = new User
            {
                ClerkId = clerkId,
                Email = dto.Email,
                NotificationPreferences = new NotificationPreferences()
            };
            _db.Users.Add(user);
        }
        else
        {
            user.Email = dto.Email;
        }

        await _db.SaveChangesAsync();
        return Ok(new UserResponse(user.Id, user.Email, user.ClerkId));
    }
}
