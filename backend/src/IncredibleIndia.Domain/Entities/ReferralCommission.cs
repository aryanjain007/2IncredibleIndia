using IncredibleIndia.Domain.Common;

namespace IncredibleIndia.Domain.Entities;

public class ReferralCommission : AuditableEntity
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public Guid BeneficiaryUserId { get; set; }
    public User BeneficiaryUser { get; set; } = null!;
    public int Level { get; set; }
    public decimal Amount { get; set; }
}
