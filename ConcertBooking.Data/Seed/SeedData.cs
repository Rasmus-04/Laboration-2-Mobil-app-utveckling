using ConcertBooking.Data.Context;
using ConcertBooking.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.Data.Seed;

public static class SeedData
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Kontrollera om databasen redan innehåller konserter.
        if (await context.Concerts.AnyAsync())
            return;

        var concerts = new List<Concert>
        {
            new Concert
            {
                Title = "The Weeknd - After Hours Tour",
                Description = "A live concert featuring music from After Hours and Dawn FM.",
                Performances = new List<Performance>
                {
                    new Performance
                    {
                        DateTime = DateTime.Today.AddDays(14).AddHours(19),
                        Location = "Stockholm, Avicii Arena"
                    },
                    new Performance
                    {
                        DateTime = DateTime.Today.AddDays(15).AddHours(19),
                        Location = "Gothenburg, Scandinavium"
                    }
                }
            },

            new Concert
            {
                Title = "Coldplay - Music of the Spheres",
                Description = "An immersive live music experience with Coldplay.",
                Performances = new List<Performance>
                {
                    new Performance
                    {
                        DateTime = DateTime.Today.AddDays(30).AddHours(20),
                        Location = "Stockholm, Friends Arena"
                    },
                    new Performance
                    {
                        DateTime = DateTime.Today.AddDays(31).AddHours(20),
                        Location = "Copenhagen, Parken"
                    }
                }
            },

            new Concert
            {
                Title = "Imagine Dragons - Live",
                Description = "A live performance featuring the band's greatest hits.",
                Performances = new List<Performance>
                {
                    new Performance
                    {
                        DateTime = DateTime.Today.AddDays(45).AddHours(18),
                        Location = "Malmö Arena"
                    }
                }
            }
        };

        await context.Concerts.AddRangeAsync(concerts);

        await context.SaveChangesAsync();
    }
}
