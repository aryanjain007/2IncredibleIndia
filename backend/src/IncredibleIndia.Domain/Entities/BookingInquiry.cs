using IncredibleIndia.Domain.Common;

namespace IncredibleIndia.Domain.Entities;

/// <summary>
/// Lead / inquiry submitted before a confirmed booking (e.g. from the website form).
/// </summary>
public class BookingInquiry : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? TravelersCount { get; set; }
    public string? PreferredDatesOrDuration { get; set; }
    public string? TripInterest { get; set; }
    public string? Message { get; set; }
}
