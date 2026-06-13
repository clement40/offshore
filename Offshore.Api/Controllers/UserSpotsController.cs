using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.DTOs;
using Offshore.Api.Models;

namespace Offshore.Api.Controllers;

[ApiController]
[Route("api/v1/user-spots")]
[Authorize]
public class UserSpotsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetFavorites()
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await GetOrCreateUserAsync(clerkId);

        var spots = await db.UserSpots
            .Where(us => us.UserId == user.Id)
            .Select(us => us.Spot)
            .Select(s => new SpotResponse(s.Id, s.Name, s.City, s.Latitude, s.Longitude, s.BreakType.ToString(), s.IdealOrientations))
            .ToListAsync();

        return Ok(spots);
    }

    [HttpPost("{spotId}")]
    public async Task<IActionResult> AddFavorite(int spotId)
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var spot = await db.Spots.FindAsync(spotId);
        if (spot is null) return NotFound();

        var user = await GetOrCreateUserAsync(clerkId);

        var exists = await db.UserSpots.AnyAsync(us => us.UserId == user.Id && us.SpotId == spotId);
        if (!exists)
        {
            db.UserSpots.Add(new UserSpot { UserId = user.Id, SpotId = spotId });
            await db.SaveChangesAsync();
        }

        return Ok();
    }

    [HttpDelete("{spotId}")]
    public async Task<IActionResult> RemoveFavorite(int spotId)
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null) return NoContent();

        var userSpot = await db.UserSpots
            .FirstOrDefaultAsync(us => us.UserId == user.Id && us.SpotId == spotId);

        if (userSpot is not null)
        {
            db.UserSpots.Remove(userSpot);
            await db.SaveChangesAsync();
        }

        return NoContent();
    }

    private async Task<User> GetOrCreateUserAsync(string clerkId)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null)
        {
            user = new User
            {
                ClerkId = clerkId,
                Email = $"pending_{clerkId}@clerk.local",
                NotificationPreferences = new NotificationPreferences()
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
        return user;
    }
}
