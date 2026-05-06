using IncredibleIndia.API.Contracts.Trips;
using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Trip>>> GetPublishedTrips()
    {
        List<Trip> trips = await context.Trips
            .Where(x => x.IsPublished)
            .OrderBy(x => x.PricePerPerson)
            .ToListAsync();

        return Ok(trips);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Trip>> GetById(Guid id)
    {
        Trip? trip = await context.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }

        return Ok(trip);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Trip>> Create(UpsertTripRequest request)
    {
        var trip = new Trip
        {
            Title = request.Title,
            Slug = request.Slug,
            Destination = request.Destination,
            Summary = request.Summary,
            Highlights = request.Highlights,
            DurationInDays = request.DurationInDays,
            PricePerPerson = request.PricePerPerson,
            CoverImageUrl = request.CoverImageUrl,
            IsPublished = request.IsPublished
        };

        context.Trips.Add(trip);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = trip.Id }, trip);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Trip>> Update(Guid id, UpsertTripRequest request)
    {
        Trip? trip = await context.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }

        trip.Title = request.Title;
        trip.Slug = request.Slug;
        trip.Destination = request.Destination;
        trip.Summary = request.Summary;
        trip.Highlights = request.Highlights;
        trip.DurationInDays = request.DurationInDays;
        trip.PricePerPerson = request.PricePerPerson;
        trip.CoverImageUrl = request.CoverImageUrl;
        trip.IsPublished = request.IsPublished;
        trip.UpdatedAtUtc = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return Ok(trip);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        Trip? trip = await context.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }

        context.Trips.Remove(trip);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
