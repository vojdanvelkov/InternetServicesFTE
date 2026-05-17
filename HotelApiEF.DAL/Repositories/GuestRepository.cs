using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using HotelApiEF.DAL.Context;
using HotelApiEF.DAL.Entities;
using HotelApiEF.DAL.Interfaces;

namespace HotelApiEF.DAL.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly AppDbContext _context;
        public GuestRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Guest>> GetAllGuestsAsync() =>
            await _context.Guests.Include(g => g.Room).ToListAsync();

        public async Task<Guest?> GetGuestByIdAsync(int id) =>
            await _context.Guests.Include(g => g.Room).FirstOrDefaultAsync(g => g.Id == id);

        public async Task<Guest> AddGuestAsync(Guest guest)
        {
            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();
            return guest;
        }

        public async Task<Guest> UpdateGuestAsync(Guest guest)
        {
            _context.Guests.Update(guest);
            await _context.SaveChangesAsync();
            return guest;
        }

        public async Task DeleteGuestAsync(Guest guest)
        {
            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
        }
    }
}
