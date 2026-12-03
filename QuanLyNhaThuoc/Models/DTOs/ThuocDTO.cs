using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{

    public class KhuyenMaiDTO
    {
        public decimal GiaTri { get; set; }
        public string TenKM { get; set; }
        public DateTime? NgayBD { get; set; }
        public DateTime? NgayKT { get; set; }
        public decimal PhanTramKM { get; set; }
        public decimal TienGiam { get; set; }
    }

    public class ThuocDTO
    {
        public int Id { get; set; }
        public string TenThuoc { get; set; }
        public string DonVi { get; set; }   
        public decimal GiaBan { get; set; }
        public string Anh { get; set; }
        public string trangThai { get; set; }
        public int soLuong  { get; set; }
        public KhuyenMaiDTO KhuyenMai { get; set; }

        public string CachSD { get; set; }
        public string CongDung { get; set; }
        public string ThanhPhan { get; set; }
        public int MaDm { get; set; }
        public int MaLoai { get; set; }
        public int MaNCC { get; set; }
        // Các thông tin thêm về Loại và NCC nếu cần hiển thị tên
        public string TenLoai { get; set; }
        public string TenNCC { get; set; }

    }
}