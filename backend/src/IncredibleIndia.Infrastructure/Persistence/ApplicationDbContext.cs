using IncredibleIndia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IncredibleIndia.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<ReferralCommission> ReferralCommissions => Set<ReferralCommission>();
    public DbSet<BookingInquiry> BookingInquiries => Set<BookingInquiry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(x => x.ReferralCode)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(x => x.ReferredByUser)
            .WithMany(x => x.Referrals)
            .HasForeignKey(x => x.ReferredByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trip>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        modelBuilder.Entity<Booking>()
            .HasOne(x => x.Payment)
            .WithOne(x => x.Booking)
            .HasForeignKey<Payment>(x => x.BookingId);

        modelBuilder.Entity<Wallet>()
            .HasOne(x => x.User)
            .WithOne(x => x.Wallet)
            .HasForeignKey<Wallet>(x => x.UserId);

        modelBuilder.Entity<ReferralCommission>()
            .HasOne(x => x.BeneficiaryUser)
            .WithMany()
            .HasForeignKey(x => x.BeneficiaryUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Booking>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Trip>()
            .Property(x => x.PricePerPerson)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Wallet>()
            .Property(x => x.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<WalletTransaction>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ReferralCommission>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);
    }
}
