// DTO danh sách đơn hàng (hiển thị nhanh)
using System;
using System.Collections.Generic;

public class OrderSummaryDTO
{
    public int MaHD { get; set; }
    public DateTime NgayTao { get; set; }
    public string TrangThai { get; set; }
    public string HinhThucNhan { get; set; }
    public decimal TongTien { get; set; }

    // Thuốc đầu tiên
    public OrderItemSummaryDTO ThuocDauTien { get; set; }
}

public class OrderItemSummaryDTO
{
    public string TenThuoc { get; set; }
    public int SoLuong { get; set; }
    public decimal Tien { get; set; }
}

// DTO chi tiết đơn hàng
public class OrderDetailDTO
{
    public int MaHD { get; set; }
    public DateTime NgayTao { get; set; }
    public string TrangThai { get; set; }
    public string HinhThucNhan { get; set; }
    public decimal TongTien { get; set; }
    public string DiaChiNhanHang { get; set; }
    public CustomerInfoDTO ThongTinNguoiNhan { get; set; }
    public List<OrderItemDTO> ChiTiet { get; set; }
}

public class CustomerInfoDTO
{
    public string HoTen { get; set; }
    public string SDT { get; set; }
    public string DiaChi { get; set; }
}

public class OrderItemDTO
{
    public int MaThuoc { get; set; }
    public string TenThuoc { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal Tien { get; set; }
}
