using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApiEF.DAL.Entities;

namespace HotelApiEF.DAL.Context
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (context.Rooms.Any()) return;

            var rooms = new List<Room>
            {
                new() { Number = "101", Floor = 1, Type = "Single" },
                new() { Number = "102", Floor = 1, Type = "Double" },
                new() { Number = "201", Floor = 2, Type = "Suite" }
            };
            await context.Rooms.AddRangeAsync(rooms);
            await context.SaveChangesAsync();

            if (context.Guests.Any()) return;

            var guests = new List<Guest>
            {
                new() { FirstName = "Alice", LastName = "Brown", DOB = new DateTime(1990,1,1), Address="Main St", Nationality="Macedonian", CheckInDate=DateTime.Today, CheckOutDate=DateTime.Today.AddDays(3), RoomId=rooms[0].Id },
                new() { FirstName = "Bob", LastName = "Smith", DOB = new DateTime(1985,5,5), Address="Broadway", Nationality="Macedonian", CheckInDate=DateTime.Today, CheckOutDate=DateTime.Today.AddDays(2), RoomId=rooms[1].Id }
            };
            await context.Guests.AddRangeAsync(guests);
            await context.SaveChangesAsync();
        }
    }
}