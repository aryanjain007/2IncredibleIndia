namespace IncredibleIndia.API.Contracts.BookingInquiries;

public class BookingInquiryRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? TravelersCount { get; set; }
    public string? PreferredDatesOrDuration { get; set; }
    public string? TripInterest { get; set; }
    public string? Message { get; set; }
}
