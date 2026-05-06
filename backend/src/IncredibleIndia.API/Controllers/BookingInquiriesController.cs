using IncredibleIndia.API.Contracts.BookingInquiries;
using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingInquiriesController(ApplicationDbContext context) : ControllerBase
{
    /// <summary>Public form submit — no auth required.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] BookingInquiryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest("Full name and email are required.");
        }

        var inquiry = new BookingInquiry
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            TravelersCount = request.TravelersCount is > 0 ? request.TravelersCount : null,
            PreferredDatesOrDuration = string.IsNullOrWhiteSpace(request.PreferredDatesOrDuration)
                ? null
                : request.PreferredDatesOrDuration.Trim(),
            TripInterest = string.IsNullOrWhiteSpace(request.TripInterest) ? null : request.TripInterest.Trim(),
            Message = string.IsNullOrWhiteSpace(request.Message) ? null : request.Message.Trim()
        };

        context.BookingInquiries.Add(inquiry);
        await context.SaveChangesAsync();

        return Created($"/api/bookinginquiries/{inquiry.Id}", new { inquiry.Id });
    }
}
