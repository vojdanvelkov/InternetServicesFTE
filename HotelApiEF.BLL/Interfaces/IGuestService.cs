using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApiEF.BLL.Common;
using HotelApiEF.BLL.DTOs;

namespace HotelApiEF.BLL.Interfaces
{
    public interface IGuestService
    {
        Task<IEnumerable<GuestResponse>> GetAllAsync();
        Task<ServiceResult<GuestResponse>> GetByIdAsync(int id);
        Task<ServiceResult<GuestResponse>> CreateAsync(GuestRequest request);
        Task<ServiceResult<GuestResponse>> UpdateAsync(int id, GuestRequest request);
        Task<ServiceResult<bool>> DeleteAsync(int id);
    }
}
