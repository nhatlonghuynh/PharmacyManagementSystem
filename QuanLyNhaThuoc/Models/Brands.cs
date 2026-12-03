using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.Models
{
    [Table("NhaCungCap")]
    public class Brands
    {
        [Key]
        public int maNCC { get; set; }
        [Required(ErrorMessage = "Vui lòng điền tên nhà cung cấp")]
        public string tenNCC {  get; set; }
        [Required(ErrorMessage = "Vui lòng cho biết địa chỉ nhà cung cấp")]
        public string diaChi { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập Email nhà cung cấp")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string email {  get; set; }  
        public string QuocGia { get; set; }
        [Required(ErrorMessage = "Vui lòng điền vào số điện thoại của nhà cung cấp")]
        public string SDT {  get; set; }
    }
}