namespace IncredibleIndia.API.Contracts.Trips;

public class UpsertTripRequest
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty;
    public int DurationInDays { get; set; }
    public decimal PricePerPerson { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
}
