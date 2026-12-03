using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace QuanLyNhaThuoc.ViewModel
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Vui lòng điền vào tên đăng nhập !")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào mật khẩu")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Xác nhận mật khẩu không được bỏ trống !")]
        [Compare("Password", ErrorMessage = "Không hợp lệ !")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào họ và tên khách hàng")]
        public string Name_Customer { get; set; }
        [EmailAddress(ErrorMessage = "Email không hợp lệ !")]
        public string Email {  get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào số điện thoại")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "Vui lòng cung cấp thông tin ngày tháng năm sinh")]
        public DateTime? DateOfBirth { get; set; }
        [Required(ErrorMessage = "Vui lòng cung cấp thông tin địa chỉ nhà")]
        public string Address { get; set; }
        [Display(Name = "Tỉnh / Thành phố")]
        [Required(ErrorMessage = "Vui lòng chọn Tỉnh / Thành phố")]
        public string City { get; set; }
      
        public string RoleType { get; set; }
        public string Gender { get; set; }
    }
}