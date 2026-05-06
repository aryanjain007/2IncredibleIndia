using IncredibleIndia.Domain.Common;

namespace IncredibleIndia.Domain.Entities;

public class Wallet : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public decimal Balance { get; set; }
    public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
}
