using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{
    public class TaoDonHangRequest
    {
        public string MaKH { get; set; }
        public string DiaChiNhanHang { get; set; }
        public List<SanPhamDto> SanPhams { get; set; }
        public string GhiChu { get; set; }
        public int DiemSuDung { get; set; } // số điểm khách muốn dùng
        public string PaymentMethod { get; set; } // "COD" hoặc "PAYOS"
    }

    public class SanPhamDto
    {
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public double GiaThucTe { get; set; }
    }
    // DTO dùng cho API Admin duyệt hủy
    public class AdminDuyetHuyRequest
    {
        public int MaHD { get; set; }
        public bool Approve { get; set; }
    }
    public class HuyDonRequest
    {
        [Required]
        public int MaHD { get; set; }

        // (Tùy chọn) Lý do hủy để lưu log hoặc hiển thị cho Admin
        public string LyDo { get; set; }
    }
    public class XacNhanDonHangRequest
    {
        public int MaHD { get; set; }
    }
}