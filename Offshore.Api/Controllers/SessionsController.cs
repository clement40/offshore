using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.DTOs;
using Offshore.Api.Models;
using Offshore.Api.Services;

namespace Offshore.Api.Controllers;

[ApiController]
[Route("api/v1/sessions")]
[Authorize]
public class SessionsController(AppDbContext db, LearningService learning) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateSession([FromBody] SessionRequest request)
    {
        if (request.RealScore < 0 || request.RealScore > 3)
            return BadRequest("RealScore doit être entre 0 et 3.");

        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await GetOrCreateUserAsync(clerkId);

        var spot = await db.Spots.FindAsync(request.SpotId);
        if (spot is null) return NotFound("Spot introuvable.");

        var session = new Session
        {
            UserId = user.Id,
            SpotId = request.SpotId,
            SessionDate = request.SessionDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            PredictedScore = 0,
            RealScore = request.RealScore,
            Comment = request.Comment,
            ConditionsSnapshot = new ConditionsSnapshot()
        };

        db.Sessions.Add(session);
        await db.SaveChangesAsync();

        await learning.LearnFromSessionAsync(session);

        return CreatedAtAction(nameof(GetSessions), ToResponse(session, spot.Name), ToResponse(session, spot.Name));
    }

    [HttpGet]
    public async Task<IActionResult> GetSessions()
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null) return Ok(Array.Empty<SessionResponse>());

        var sessions = await db.Sessions
            .Where(s => s.UserId == user.Id)
            .Include(s => s.Spot)
            .OrderByDescending(s => s.SessionDate)
            .ToListAsync();

        return Ok(sessions.Select(s => ToResponse(s, s.Spot.Name)));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSession(int id, [FromBody] UpdateSessionRequest request)
    {
        if (request.RealScore < 0 || request.RealScore > 3)
            return BadRequest("RealScore doit être entre 0 et 3.");

        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null) return Unauthorized();

        var session = await db.Sessions.Include(s => s.Spot).FirstOrDefaultAsync(s => s.Id == id && s.UserId == user.Id);
        if (session is null) return NotFound();

        session.SessionDate = request.SessionDate;
        session.StartTime = request.StartTime;
        session.EndTime = request.EndTime;
        session.RealScore = request.RealScore;
        session.Comment = request.Comment;
        await db.SaveChangesAsync();
        await learning.LearnFromSessionAsync(session);

        return Ok(ToResponse(session, session.Spot.Name));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        var clerkId = User.FindFirst("sub")?.Value;
        if (clerkId is null) return Unauthorized();

        var user = await db.Users.FirstOrDefaultAsync(u => u.ClerkId == clerkId);
        if (user is null) return Unauthorized();

        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == user.Id);
        if (session is null) return NotFound();

        db.Sessions.Remove(session);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static SessionResponse ToResponse(Session s, string spotName) => new(
        s.Id,
        s.SpotId,
        spotName,
        s.SessionDate,
        s.StartTime,
        s.EndTime,
        s.PredictedScore,
        s.RealScore,
        s.Comment,
        new ConditionsSnapshotDto(
            s.ConditionsSnapshot.SwellHeight,
            s.ConditionsSnapshot.SwellPeriod,
            s.ConditionsSnapshot.WindSpeed,
            s.ConditionsSnapshot.Score
        )
    );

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
