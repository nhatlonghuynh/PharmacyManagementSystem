using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    public class CartCheckOutViewModel
    {
        // Thông tin giao dịch
        [Required(ErrorMessage = "Vui lòng chọn khách hàng.")]
        public string MaKH { get; set; } // Khóa chính của AppUser

        // ID của CouponManager (bản ghi mà khách hàng sở hữu)
        public int? MaCouponManager { get; set; }

        public List<CartItem> CartItems { get; set; } // Giỏ hàng từ Session
    }
}