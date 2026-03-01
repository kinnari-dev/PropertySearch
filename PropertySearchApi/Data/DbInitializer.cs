using PropertySearchApi.Models;

namespace PropertySearchApi.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Properties.Any())
        {
            return;   // DB has been seeded
        }

        var properties = new List<Property>();

        // Bangalore Properties
        for (int i = 1; i <= 10; i++)
        {
            properties.Add(new Property
            {
                Title = $"Luxury Apartment in Bangalore {i}",
                Description = "A beautiful apartment in the heart of the city with modern amenities.",
                Price = 5000000 + (i * 100000),
                City = "Bangalore",
                PropertyType = i % 2 == 0 ? "House" : "Flat",
                Type = i % 3 == 0 ? "Rent" : "Buy",
                ImageUrl = "https://placehold.co/600x400?text=Bangalore+Property",
                Area = $"{1000 + (i * 50)} sqft",
                Bedrooms = 2 + (i % 3),
                Bathrooms = 2 + (i % 2)
            });
        }

        // Mumbai Properties
        for (int i = 1; i <= 10; i++)
        {
            properties.Add(new Property
            {
                Title = $"Premium Flat in Mumbai {i}",
                Description = "Spacious flat with sea view and excellent connectivity.",
                Price = 10000000 + (i * 200000),
                City = "Mumbai",
                PropertyType = i % 2 != 0 ? "House" : "Flat",
                Type = i % 3 != 0 ? "Buy" : "Rent",
                ImageUrl = "https://placehold.co/600x400?text=Mumbai+Property",
                Area = $"{800 + (i * 40)} sqft",
                Bedrooms = 1 + (i % 3),
                Bathrooms = 1 + (i % 2)
            });
        }

        context.Properties.AddRange(properties);
        context.SaveChanges();
    }
}
