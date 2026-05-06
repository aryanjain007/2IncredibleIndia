using IncredibleIndia.API.Contracts.Payments;
using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Domain.Enums;
using IncredibleIndia.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;

namespace IncredibleIndia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController(IConfiguration configuration, ApplicationDbContext context) : ControllerBase
{
    [HttpPost("create-intent")]
    [Authorize]
    public async Task<ActionResult<object>> CreateIntent(CreatePaymentIntentRequest request)
    {
        string? stripeSecretKey = configuration["Stripe:SecretKey"];
        if (string.IsNullOrWhiteSpace(stripeSecretKey))
        {
            return BadRequest("Stripe:SecretKey is not configured.");
        }

        Booking? booking = await context.Bookings
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == request.BookingId);

        if (booking is null)
        {
            return NotFound("Booking not found.");
        }

        StripeConfiguration.ApiKey = stripeSecretKey;
        var paymentIntentService = new PaymentIntentService();
        var paymentIntent = await paymentIntentService.CreateAsync(new PaymentIntentCreateOptions
        {
            Amount = (long)Math.Round(booking.TotalAmount * 100m),
            Currency = request.Currency.ToLowerInvariant(),
            Metadata = new Dictionary<string, string>
            {
                ["bookingId"] = booking.Id.ToString()
            },
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
            {
                Enabled = true
            }
        });

        Payment? payment = await context.Payments.FirstOrDefaultAsync(x => x.BookingId == booking.Id);
        if (payment is null)
        {
            payment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalAmount,
                Currency = request.Currency.ToUpperInvariant(),
                StripePaymentIntentId = paymentIntent.Id,
                Status = PaymentStatus.Initiated
            };
            context.Payments.Add(payment);
        }
        else
        {
            payment.StripePaymentIntentId = paymentIntent.Id;
            payment.Currency = request.Currency.ToUpperInvariant();
            payment.Status = PaymentStatus.Initiated;
            payment.UpdatedAtUtc = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();

        return Ok(new
        {
            paymentIntent.ClientSecret,
            PaymentIntentId = paymentIntent.Id
        });
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        string json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        string? signatureHeader = Request.Headers["Stripe-Signature"];
        string? webhookSecret = configuration["Stripe:WebhookSecret"];

        Event stripeEvent;
        try
        {
            stripeEvent = !string.IsNullOrWhiteSpace(webhookSecret)
                ? EventUtility.ConstructEvent(json, signatureHeader, webhookSecret)
                : EventUtility.ParseEvent(json);
        }
        catch
        {
            return BadRequest();
        }

        if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent is null)
            {
                return Ok();
            }

            Payment? payment = await context.Payments
                .Include(x => x.Booking)
                .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.StripePaymentIntentId == paymentIntent.Id);

            if (payment is null)
            {
                return Ok();
            }

            payment.Status = PaymentStatus.Succeeded;
            payment.PaidAtUtc = DateTime.UtcNow;
            payment.UpdatedAtUtc = DateTime.UtcNow;
            payment.Booking.Status = BookingStatus.Confirmed;
            payment.Booking.UpdatedAtUtc = DateTime.UtcNow;

            await DistributeReferralCommissions(payment.Booking);
            await context.SaveChangesAsync();
        }

        return Ok();
    }

    private async Task DistributeReferralCommissions(Booking booking)
    {
        decimal[] percentages = [0.10m, 0.05m, 0.03m, 0.02m];
        User? currentReferrer = await context.Users.FirstOrDefaultAsync(x => x.Id == booking.User.ReferredByUserId);

        for (int level = 1; level <= 4 && currentReferrer is not null; level++)
        {
            decimal commissionAmount = Math.Round(booking.TotalAmount * percentages[level - 1], 2);
            if (commissionAmount > 0)
            {
                Wallet wallet = await GetOrCreateWallet(currentReferrer.Id);
                wallet.Balance += commissionAmount;
                wallet.UpdatedAtUtc = DateTime.UtcNow;

                context.ReferralCommissions.Add(new ReferralCommission
                {
                    BookingId = booking.Id,
                    BeneficiaryUserId = currentReferrer.Id,
                    Level = level,
                    Amount = commissionAmount
                });

                context.WalletTransactions.Add(new WalletTransaction
                {
                    WalletId = wallet.Id,
                    Amount = commissionAmount,
                    Type = WalletTransactionType.Credit,
                    Description = $"Level {level} referral commission from booking {booking.Id}"
                });
            }

            currentReferrer = await context.Users.FirstOrDefaultAsync(x => x.Id == currentReferrer.ReferredByUserId);
        }
    }

    private async Task<Wallet> GetOrCreateWallet(Guid userId)
    {
        Wallet? wallet = await context.Wallets.FirstOrDefaultAsync(x => x.UserId == userId);
        if (wallet is not null)
        {
            return wallet;
        }

        wallet = new Wallet
        {
            UserId = userId,
            Balance = 0
        };
        context.Wallets.Add(wallet);
        return wallet;
    }
}
