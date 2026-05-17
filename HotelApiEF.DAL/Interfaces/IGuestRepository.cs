using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApiEF.DAL.Entities;

namespace HotelApiEF.DAL.Interfaces
{
    public interface IGuestRepository
    {
        Task<IEnumerable<Guest>> GetAllGuestsAsync();
        Task<Guest?> GetGuestByIdAsync(int id);
        Task<Guest> AddGuestAsync(Guest guest);
        Task<Guest> UpdateGuestAsync(Guest guest);
        Task DeleteGuestAsync(Guest guest);
    }
}
