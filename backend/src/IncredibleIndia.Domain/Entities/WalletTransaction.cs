using IncredibleIndia.Domain.Common;
using IncredibleIndia.Domain.Enums;

namespace IncredibleIndia.Domain.Entities;

public class WalletTransaction : AuditableEntity
{
    public Guid WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;
    public decimal Amount { get; set; }
    public WalletTransactionType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}
