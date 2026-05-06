using IncredibleIndia.Domain.Common;
using IncredibleIndia.Domain.Enums;

namespace IncredibleIndia.Domain.Entities;

public class Booking : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    public int TravelersCount { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime TravelDateUtc { get; set; }
    public Payment? Payment { get; set; }
    public ICollection<ReferralCommission> ReferralCommissions { get; set; } = new List<ReferralCommission>();
}
