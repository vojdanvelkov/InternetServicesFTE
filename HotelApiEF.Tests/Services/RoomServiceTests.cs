using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Moq;
using HotelApiEF.BLL.DTOs;
using HotelApiEF.BLL.Services;
using HotelApiEF.DAL.Entities;
using HotelApiEF.DAL.Interfaces;

namespace HotelApiEF.Tests.Services
{
    public class RoomServiceTests
    {
        private readonly Mock<IRoomRepository> _mockRoomRepo;
        private readonly RoomService _service;

        public RoomServiceTests()
        {
            _mockRoomRepo = new Mock<IRoomRepository>();
            _service = new RoomService(_mockRoomRepo.Object);
        }

        [Fact]
        public async Task Create_WithValidRequest_ReturnsCreated()
        {
            var request = new RoomRequest { Number = "101", Floor = 1, Type = "Single" };
            _mockRoomRepo.Setup(r => r.AddRoomAsync(It.IsAny<Room>())).ReturnsAsync((Room r) => r);

            var result = await _service.CreateAsync(request);

            Assert.True(result.IsSuccess);
            Assert.Equal(201, result.StatusCode);
        }

        [Fact]
        public async Task GetById_WhenNotFound_Returns404()
        {
            _mockRoomRepo.Setup(r => r.GetRoomByIdAsync(999)).ReturnsAsync((Room?)null);
            var result = await _service.GetByIdAsync(999);
            Assert.False(result.IsSuccess);
            Assert.Equal(404, result.StatusCode);
        }

        [Fact]
        public async Task Delete_WhenRoomExists_ReturnsNoContent()
        {
            var room = new Room { Id = 1 };
            _mockRoomRepo.Setup(r => r.GetRoomByIdAsync(1)).ReturnsAsync(room);
            _mockRoomRepo.Setup(r => r.DeleteRoomAsync(room)).Returns(Task.CompletedTask);

            var result = await _service.DeleteAsync(1);
            Assert.True(result.IsSuccess);
            Assert.Equal(204, result.StatusCode);
        }

        [Fact]
        public async Task Update_WhenRoomDoesNotExist_ReturnsNotFound()
        {
            var request = new RoomRequest { Number = "999", Floor = 9, Type = "Ghost" };
            _mockRoomRepo.Setup(r => r.GetRoomByIdAsync(999)).ReturnsAsync((Room?)null);

            var result = await _service.UpdateAsync(999, request);

            Assert.False(result.IsSuccess);
            Assert.Equal(404, result.StatusCode);
        }
    }
}
