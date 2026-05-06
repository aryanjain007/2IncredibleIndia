using System.Security.Claims;
using IncredibleIndia.API.Contracts.Bookings;
using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Domain.Enums;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(ApplicationDbContext context) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Booking>> Create(CreateBookingRequest request)
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out Guid userId))
        {
            return Unauthorized();
        }

        Trip? trip = await context.Trips.FirstOrDefaultAsync(x => x.Id == request.TripId && x.IsPublished);
        if (trip is null)
        {
            return BadRequest("Invalid trip.");
        }

        decimal total = trip.PricePerPerson * request.TravelersCount;
        var booking = new Booking
        {
            UserId = userId,
            TripId = trip.Id,
            TravelersCount = request.TravelersCount,
            TotalAmount = total,
            TravelDateUtc = request.TravelDateUtc,
            Status = BookingStatus.Pending
        };

        context.Bookings.Add(booking);
        await context.SaveChangesAsync();

        return Ok(booking);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<object>>> MyBookings()
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out Guid userId))
        {
            return Unauthorized();
        }

        var items = await context.Bookings
            .Where(x => x.UserId == userId)
            .Include(x => x.Trip)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.TravelersCount,
                x.TotalAmount,
                x.Status,
                x.TravelDateUtc,
                Trip = x.Trip.Title
            })
            .ToListAsync();

        return Ok(items);
    }
}
