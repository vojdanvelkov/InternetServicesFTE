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
    public class GuestService : IGuestService
    {
        private readonly IGuestRepository _guestRepo;
        private readonly IRoomRepository _roomRepo;

        public GuestService(IGuestRepository guestRepo, IRoomRepository roomRepo)
        {
            _guestRepo = guestRepo;
            _roomRepo = roomRepo;
        }

        public async Task<IEnumerable<GuestResponse>> GetAllAsync()
        {
            var guests = await _guestRepo.GetAllGuestsAsync();
            return guests.Select(MapToResponse);
        }

        public async Task<ServiceResult<GuestResponse>> GetByIdAsync(int id)
        {
            var guest = await _guestRepo.GetGuestByIdAsync(id);
            if (guest is null)
                return ServiceResult<GuestResponse>.NotFound($"Guest with id '{id}' not found.");
            return ServiceResult<GuestResponse>.Ok(MapToResponse(guest));
        }

        public async Task<ServiceResult<GuestResponse>> CreateAsync(GuestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName) ||
                string.IsNullOrWhiteSpace(request.Address) ||
                string.IsNullOrWhiteSpace(request.Nationality))
                return ServiceResult<GuestResponse>.BadRequest("All fields are required.");

            if (await _roomRepo.GetRoomByIdAsync(request.RoomId) is null)
                return ServiceResult<GuestResponse>.BadRequest($"Room with id '{request.RoomId}' does not exist.");

            var guest = new Guest
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DOB = request.DOB,
                Address = request.Address,
                Nationality = request.Nationality,
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckOutDate,
                RoomId = request.RoomId
            };

            await _guestRepo.AddGuestAsync(guest);
            return ServiceResult<GuestResponse>.Created(MapToResponse(guest));
        }

        public async Task<ServiceResult<GuestResponse>> UpdateAsync(int id, GuestRequest request)
        {
            var existing = await _guestRepo.GetGuestByIdAsync(id);
            if (existing is null)
                return ServiceResult<GuestResponse>.NotFound($"Guest with id '{id}' not found.");

            if (await _roomRepo.GetRoomByIdAsync(request.RoomId) is null)
                return ServiceResult<GuestResponse>.BadRequest($"Room with id '{request.RoomId}' does not exist.");

            existing.FirstName = request.FirstName;
            existing.LastName = request.LastName;
            existing.DOB = request.DOB;
            existing.Address = request.Address;
            existing.Nationality = request.Nationality;
            existing.CheckInDate = request.CheckInDate;
            existing.CheckOutDate = request.CheckOutDate;
            existing.RoomId = request.RoomId;

            await _guestRepo.UpdateGuestAsync(existing);
            return ServiceResult<GuestResponse>.Ok(MapToResponse(existing));
        }

        public async Task<ServiceResult<bool>> DeleteAsync(int id)
        {
            var guest = await _guestRepo.GetGuestByIdAsync(id);
            if (guest is null)
                return ServiceResult<bool>.NotFound($"Guest with id '{id}' not found.");

            await _guestRepo.DeleteGuestAsync(guest);
            return ServiceResult<bool>.NoContent();
        }

        private static GuestResponse MapToResponse(Guest g) => new()
        {
            Id = g.Id,
            FirstName = g.FirstName,
            LastName = g.LastName,
            DOB = g.DOB,
            Address = g.Address,
            Nationality = g.Nationality,
            CheckInDate = g.CheckInDate,
            CheckOutDate = g.CheckOutDate,
            RoomId = g.RoomId,
            RoomDisplay = g.Room is not null ? $"{g.Room.Number} ({g.Room.Type})" : null
        };
    }
}
