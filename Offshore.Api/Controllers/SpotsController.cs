using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Offshore.Api.Data;
using Offshore.Api.DTOs;
using Offshore.Api.Models;

namespace Offshore.Api.Controllers;

[ApiController]
[Route("api/v1/spots")]
public class SpotsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SpotsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var spots = await _db.Spots
            .Select(s => ToResponse(s))
            .ToListAsync();
        return Ok(spots);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var spot = await _db.Spots.FindAsync(id);
        if (spot is null) return NotFound();
        return Ok(ToResponse(spot));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(SpotRequest dto)
    {
        if (!Enum.TryParse<BreakType>(dto.BreakType, ignoreCase: true, out var breakType))
            return BadRequest($"BreakType invalide. Valeurs acceptées : {string.Join(", ", Enum.GetNames<BreakType>())}");

        var spot = new Spot
        {
            Name = dto.Name,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            BreakType = breakType,
            IdealOrientations = dto.IdealOrientations
        };

        _db.Spots.Add(spot);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = spot.Id }, ToResponse(spot));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, SpotRequest dto)
    {
        var spot = await _db.Spots.FindAsync(id);
        if (spot is null) return NotFound();

        if (!Enum.TryParse<BreakType>(dto.BreakType, ignoreCase: true, out var breakType))
            return BadRequest($"BreakType invalide. Valeurs acceptées : {string.Join(", ", Enum.GetNames<BreakType>())}");

        spot.Name = dto.Name;
        spot.Latitude = dto.Latitude;
        spot.Longitude = dto.Longitude;
        spot.BreakType = breakType;
        spot.IdealOrientations = dto.IdealOrientations;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(spot));
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var spot = await _db.Spots.FindAsync(id);
        if (spot is null) return NotFound();

        _db.Spots.Remove(spot);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static SpotResponse ToResponse(Spot s) =>
        new(s.Id, s.Name, s.City, s.Latitude, s.Longitude, s.BreakType.ToString(), s.IdealOrientations);
}
