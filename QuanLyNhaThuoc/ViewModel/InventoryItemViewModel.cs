using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.ViewModel
{
    public class InventoryItemViewModel
    {
        public int Id { get; set; } // ID bản ghi TonKho (để update kiểm kê)
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string Anh { get; set; }
        public string SoLo { get; set; }
        public DateTime HanSD { get; set; }
        public int SoLuongTon { get; set; }
        public string DonVi { get; set; }
        public int SoNgayConLai { get; set; } // Để tính độ khẩn cấp
    }
}