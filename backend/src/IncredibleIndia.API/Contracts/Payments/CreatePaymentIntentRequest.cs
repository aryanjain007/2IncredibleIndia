namespace IncredibleIndia.API.Contracts.Payments;

public class CreatePaymentIntentRequest
{
    public Guid BookingId { get; set; }
    public string Currency { get; set; } = "usd";
}
