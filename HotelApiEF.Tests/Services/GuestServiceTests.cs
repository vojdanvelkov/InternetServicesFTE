using HotelApiEF.BLL.DTOs;
using HotelApiEF.BLL.Services;
using HotelApiEF.DAL.Entities;
using HotelApiEF.DAL.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace HotelApiEF.Tests.Services
{
    public class GuestServiceTests
    {
        private readonly Mock<IGuestRepository> _mockGuestRepo;
        private readonly Mock<IRoomRepository> _mockRoomRepo;
        private readonly GuestService _service;

        public GuestServiceTests()
        {
            _mockGuestRepo = new Mock<IGuestRepository>();
            _mockRoomRepo = new Mock<IRoomRepository>();
            _service = new GuestService(_mockGuestRepo.Object, _mockRoomRepo.Object);
        }

        [Fact]
        public async Task Create_WithValidRequest_ReturnsCreated()
        {
            var request = new GuestRequest { FirstName = "Alice", LastName = "Brown", DOB = DateTime.Now, Address = "Main St", Nationality = "USA", CheckInDate = DateTime.Today, CheckOutDate = DateTime.Today.AddDays(2), RoomId = 1 };
            _mockRoomRepo.Setup(r => r.GetRoomByIdAsync(1)).ReturnsAsync(new Room { Id = 1 });
            _mockGuestRepo.Setup(r => r.AddGuestAsync(It.IsAny<Guest>())).ReturnsAsync((Guest g) => g);

            var result = await _service.CreateAsync(request);

            Assert.True(result.IsSuccess);
            Assert.Equal(201, result.StatusCode);
        }

        [Fact]
        public async Task GetById_WhenNotFound_Returns404()
        {
            _mockGuestRepo.Setup(r => r.GetGuestByIdAsync(999)).ReturnsAsync((Guest?)null);
            var result = await _service.GetByIdAsync(999);
            Assert.False(result.IsSuccess);
            Assert.Equal(404, result.StatusCode);
        }

        [Fact]
        public async Task Delete_WhenGuestExists_ReturnsNoContent()
        {
            var guest = new Guest { Id = 1 };
            _mockGuestRepo.Setup(r => r.GetGuestByIdAsync(1)).ReturnsAsync(guest);
            _mockGuestRepo.Setup(r => r.DeleteGuestAsync(guest)).Returns(Task.CompletedTask);

            var result = await _service.DeleteAsync(1);
            Assert.True(result.IsSuccess);
            Assert.Equal(204, result.StatusCode);
        }

        [Fact]
        public async Task Update_WhenGuestDoesNotExist_ReturnsNotFound()
        {
            var request = new GuestRequest { FirstName = "Ghost", LastName = "User", DOB = DateTime.Today, Address = "Nowhere", Nationality = "None", CheckInDate = DateTime.Today, CheckOutDate = DateTime.Today.AddDays(1), RoomId = 1 };
            _mockGuestRepo.Setup(r => r.GetGuestByIdAsync(999)).ReturnsAsync((Guest?)null);

            var result = await _service.UpdateAsync(999, request);

            Assert.False(result.IsSuccess);
            Assert.Equal(404, result.StatusCode);
        }
    }
}
