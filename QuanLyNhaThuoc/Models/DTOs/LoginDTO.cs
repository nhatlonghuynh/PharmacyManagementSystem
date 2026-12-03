using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Vui lòng điền vào tên đăng nhập !")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào mật khẩu")]
        public string Password { get; set; }
    }
}