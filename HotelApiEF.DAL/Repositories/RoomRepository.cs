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
    public class RoomRepository : IRoomRepository
    {
        private readonly AppDbContext _context;
        public RoomRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Room>> GetAllRoomsAsync() =>
            await _context.Rooms.Include(r => r.Guests).ToListAsync();

        public async Task<Room?> GetRoomByIdAsync(int id) =>
            await _context.Rooms.Include(r => r.Guests).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<Room> AddRoomAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<Room> UpdateRoomAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task DeleteRoomAsync(Room room)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }
    }
}
