using IncredibleIndia.Domain.Entities;
using IncredibleIndia.Domain.Enums;
using IncredibleIndia.Infrastructure.Persistence;

namespace IncredibleIndia.API.Common;

public static class SeederExtensions
{
    public static void SeedInitialData(this WebApplication app)
    {
        using IServiceScope scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (!context.Users.Any(x => x.Email == "admin@incredibleindia.com"))
        {
            context.Users.Add(new User
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@incredibleindia.com",
                Country = "India",
                Role = UserRole.Admin,
                PasswordHash = PasswordHasher.Hash("Admin@123"),
                ReferralCode = "ADMIN001"
            });
        }

        if (!context.Trips.Any())
        {
            context.Trips.AddRange(
                new Trip
                {
                    Title = "Golden Triangle Signature",
                    Slug = "golden-triangle-signature",
                    Destination = "Delhi - Agra - Jaipur",
                    Summary = "Luxury first-time India experience with iconic landmarks.",
                    Highlights = "Private guide, Sunrise Taj Mahal, Boutique stays",
                    DurationInDays = 7,
                    PricePerPerson = 1390,
                    CoverImageUrl = "https://images.unsplash.com/photo-1564507592333-c60657eea523?auto=format&fit=crop&w=1200&q=80",
                    IsPublished = true
                },
                new Trip
                {
                    Title = "Kerala Wellness Escape",
                    Slug = "kerala-wellness-escape",
                    Destination = "Cochin - Munnar - Alleppey",
                    Summary = "Backwaters, tea hills, and Ayurveda in a premium itinerary.",
                    Highlights = "Houseboat stay, Spa retreat, Tea valley trail",
                    DurationInDays = 8,
                    PricePerPerson = 1620,
                    CoverImageUrl = "https://images.unsplash.com/photo-1602216056096-3b40cc0c9944?auto=format&fit=crop&w=1200&q=80",
                    IsPublished = true
                });
        }

        context.SaveChanges();
    }
}
