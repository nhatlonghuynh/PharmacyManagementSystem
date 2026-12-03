using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{
    using System.ComponentModel.DataAnnotations;

    namespace QuanLyNhaThuoc.Models.DTOs
    {
        // 1. DTO Cập nhật thông tin
        public class UpdateProfileDTO
        {
            public string Name_Customer { get; set; }
            public string Address { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string PhoneNumber { get; set; }
            public string Gender { get; set; }
            public string Email { get; set; } // Nên bổ sung Email để phục vụ quên mật khẩu sau này
        }

        // 2. DTO Đổi mật khẩu (Khi đang đăng nhập)
        public class ChangePasswordDTO
        {
            [Required]
            public string OldPassword { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "{0} phải dài ít nhất {2} ký tự.", MinimumLength = 6)]
            public string NewPassword { get; set; }

            [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
            public string ConfirmPassword { get; set; }
        }

        // 3. DTO Yêu cầu cấp Token quên mật khẩu
        public class ForgotPasswordDTO
        {
            [Required]
            public string Username { get; set; } // Tìm user bằng Username (vì code cũ bạn dùng Username)
        }

        // 4. DTO Thực hiện Reset mật khẩu
        public class ResetPasswordDTO
        {
            [Required]
            public string Username { get; set; }

            [Required]
            public string Token { get; set; } // Token nhận được từ bước ForgotPassword

            [Required]
            [StringLength(100, ErrorMessage = "{0} phải dài ít nhất {2} ký tự.", MinimumLength = 6)]
            public string NewPassword { get; set; }

            [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
            public string ConfirmPassword { get; set; }
        }
    }
}