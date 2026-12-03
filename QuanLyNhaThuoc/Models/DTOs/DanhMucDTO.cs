using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyNhaThuoc.DTO
{
    public class DanhMucDTO
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }

    // DTO cho Loại danh mục cha (Level 1: Thuốc, Thực phẩm chức năng)
    public class LoaiDanhMucDTO
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public List<DanhMucDTO> DanhMucCon { get; set; } // Chứa danh sách con
    }
}