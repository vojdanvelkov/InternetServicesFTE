using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelApiEF.BLL.Common
{
    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
        public string? Error { get; set; }
        public int StatusCode { get; set; }

        public static ServiceResult<T> Ok(T data) =>
            new() { Data = data, IsSuccess = true, StatusCode = 200 };

        public static ServiceResult<T> Created(T data) =>
            new() { Data = data, IsSuccess = true, StatusCode = 201 };

        public static ServiceResult<T> NoContent() =>
            new() { IsSuccess = true, StatusCode = 204 };

        public static ServiceResult<T> NotFound(string error) =>
            new() { IsSuccess = false, Error = error, StatusCode = 404 };

        public static ServiceResult<T> Conflict(string error) =>
            new() { IsSuccess = false, Error = error, StatusCode = 409 };

        public static ServiceResult<T> BadRequest(string error) =>
            new() { IsSuccess = false, Error = error, StatusCode = 400 };
    }
}
