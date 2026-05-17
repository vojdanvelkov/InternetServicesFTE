using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelApiEF.BLL.DTOs
{
    public class RoomResponse
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public int Floor { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
