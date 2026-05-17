using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApiEF.BLL.Common;
using HotelApiEF.BLL.DTOs;
using HotelApiEF.BLL.Interfaces;
using HotelApiEF.DAL.Entities;
using HotelApiEF.DAL.Interfaces;

namespace HotelApiEF.BLL.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepo;

        public RoomService(IRoomRepository roomRepo) => _roomRepo = roomRepo;

        public async Task<IEnumerable<RoomResponse>> GetAllAsync()
        {
            var rooms = await _roomRepo.GetAllRoomsAsync();
            return rooms.Select(MapToResponse);
        }

        public async Task<ServiceResult<RoomResponse>> GetByIdAsync(int id)
        {
            var room = await _roomRepo.GetRoomByIdAsync(id);
            if (room is null)
                return ServiceResult<RoomResponse>.NotFound($"Room with id '{id}' not found.");
            return ServiceResult<RoomResponse>.Ok(MapToResponse(room));
        }

        public async Task<ServiceResult<RoomResponse>> CreateAsync(RoomRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Number) ||
                string.IsNullOrWhiteSpace(request.Type))
                return ServiceResult<RoomResponse>.BadRequest("Number, Floor, and Type are required.");

            var room = new Room
            {
                Number = request.Number,
                Floor = request.Floor,
                Type = request.Type
            };

            await _roomRepo.AddRoomAsync(room);
            return ServiceResult<RoomResponse>.Created(MapToResponse(room));
        }

        public async Task<ServiceResult<RoomResponse>> UpdateAsync(int id, RoomRequest request)
        {
            var existing = await _roomRepo.GetRoomByIdAsync(id);
            if (existing is null)
                return ServiceResult<RoomResponse>.NotFound($"Room with id '{id}' not found.");

            if (string.IsNullOrWhiteSpace(request.Number) ||
                string.IsNullOrWhiteSpace(request.Type))
                return ServiceResult<RoomResponse>.BadRequest("Number, Floor, and Type are required.");

            existing.Number = request.Number;
            existing.Floor = request.Floor;
            existing.Type = request.Type;

            await _roomRepo.UpdateRoomAsync(existing);
            return ServiceResult<RoomResponse>.Ok(MapToResponse(existing));
        }

        public async Task<ServiceResult<bool>> DeleteAsync(int id)
        {
            var room = await _roomRepo.GetRoomByIdAsync(id);
            if (room is null)
                return ServiceResult<bool>.NotFound($"Room with id '{id}' not found.");

            await _roomRepo.DeleteRoomAsync(room);
            return ServiceResult<bool>.NoContent();
        }

        private static RoomResponse MapToResponse(Room r) => new()
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            Type = r.Type
        };
    }
}
