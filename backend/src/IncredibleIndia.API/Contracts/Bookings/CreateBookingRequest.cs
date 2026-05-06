namespace IncredibleIndia.API.Contracts.Bookings;

public class CreateBookingRequest
{
    public Guid TripId { get; set; }
    public int TravelersCount { get; set; }
    public DateTime TravelDateUtc { get; set; }
}
