using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{
    public class ThanhToanDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Flutter gửi chuỗi "1000", ta có thể nhận là int để tự động convert
        // hoặc nhận string rồi parse. Để đơn giản nhận int.
        public int Price { get; set; }

        public string ReturnUrl { get; set; } = string.Empty;
        public string CancelUrl { get; set; } = string.Empty;
    }
    public class BaseResponse<T>
    {
        public int Error { get; set; } // 0 là thành công, khác 0 là lỗi
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }

        public BaseResponse(int error, string message, T data)
        {
            Error = error;
            Message = message;
            Data = data;
        }
    }
}