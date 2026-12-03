using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{
    public class QuaTangDTO
    {
       
        public int Id { get; set; }
        public string TenQua { get; set; }
        public int DiemCanDoi { get; set; }
        public string LoaiQua { get; set; } // "Voucher" hoặc "HienVat"
        public string AnhMinhHoa { get; set; } // Tên file ảnh hoặc URL
        public int SoLuongTon { get; set; } // Nếu là voucher
        

        // DTO gửi lên để đổi quà (Cho API Post)
        
    }
    public class YeuCauDoiQuaDTO
    {
        public string MaKH { get; set; }
        public int MaQua { get; set; } // ID của món quà/voucher trong DB
        public string LoaiQua { get; set; } // "Voucher" hoặc "HienVat"
        public string TenQua { get; set; } // Gửi lên để lưu log cho nhanh
        public int DiemTieuTon { get; set; }
    }
}