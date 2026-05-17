using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApiEF.BLL.Common;
using HotelApiEF.BLL.DTOs;

namespace HotelApiEF.BLL.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomResponse>> GetAllAsync();
        Task<ServiceResult<RoomResponse>> GetByIdAsync(int id);
        Task<ServiceResult<RoomResponse>> CreateAsync(RoomRequest request);
        Task<ServiceResult<RoomResponse>> UpdateAsync(int id, RoomRequest request);
        Task<ServiceResult<bool>> DeleteAsync(int id);
    }
}
