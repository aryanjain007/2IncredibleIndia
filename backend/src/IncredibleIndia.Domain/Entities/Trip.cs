using IncredibleIndia.Domain.Common;

namespace IncredibleIndia.Domain.Entities;

public class Trip : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty;
    public int DurationInDays { get; set; }
    public decimal PricePerPerson { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
