using IncredibleIndia.Domain.Common;
using IncredibleIndia.Domain.Enums;

namespace IncredibleIndia.Domain.Entities;

public class Payment : AuditableEntity
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string StripePaymentIntentId { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.Initiated;
    public DateTime? PaidAtUtc { get; set; }
}
