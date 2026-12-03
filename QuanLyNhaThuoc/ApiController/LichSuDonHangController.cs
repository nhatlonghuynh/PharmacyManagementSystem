using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace QuanLyNhaThuoc.ApiControllers
{
    [Authorize] // Bắt buộc phải có token mới vào được đây
    [RoutePrefix("api/history")]
    public class LichSuDonHangController : ApiController
    {
        private AppDbContext db = new AppDbContext();

        // Helper để lấy UserManager nhanh gọn
        private AppUserManager UserManager
        {
            get { return Request.GetOwinContext().GetUserManager<AppUserManager>(); }
        }

        [HttpGet]
        [Route("list")] 
        public async Task<IHttpActionResult> GetOrderHistory(string status)
        {
            var userId = User.Identity.GetUserId();

            var customer = await db.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);
            if (customer == null)
            {
                return Ok(new object[] { }); 
            }
            var query = db.HoaDon.Where(h => h.MaKH == customer.MaKH);

            // Filter trạng thái
            if (!string.IsNullOrEmpty(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(h => h.TrangThai == status);
            }

            var orders = await query
                .OrderByDescending(o => o.NgayDat) // Nên sắp xếp mới nhất lên đầu
                .Select(o => new OrderSummaryDTO
                {
                    MaHD = o.MaHD,
                    NgayTao = o.NgayDat,
                    TrangThai = o.TrangThai,
                    HinhThucNhan = o.HinhThucNhanHang,
                    TongTien = o.TongTien,
                    // Lấy sản phẩm đầu tiên làm ảnh đại diện
                    ThuocDauTien = o.OrderDetails
                        .OrderBy(ct => ct.MaSP)
                        .Select(ct => new OrderItemSummaryDTO
                        {
                            TenThuoc = ct.Product.tenSP,
                            SoLuong = ct.SoLuong,
                            Tien = ct.SoLuong * ct.DonGia
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet]
        [Route("detail/{maHD}")]
        public async Task<IHttpActionResult> GetOrderDetail(int maHD)
        {
            var userId = User.Identity.GetUserId();
            var customer = await db.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);
            if (customer == null) return BadRequest("Lỗi xác thực người dùng.");
            // 1. Query lấy đơn hàng trước (Chưa lấy User vội)
            // QUAN TRỌNG: Thêm điều kiện .Where(o => o.MaKH == userId) để cấm xem đơn của người khác
            var orderData = await db.HoaDon
                    .Where(o => o.MaHD == maHD && o.MaKH == customer.MaKH)
                    .Select(o => new
                    {
                        // Lấy các trường cần thiết ra object tạm (Anonymous Type)
                        o.MaHD,
                        o.NgayDat,
                        o.TrangThai,
                        o.HinhThucNhanHang,
                        o.TongTien,
                        o.DiaChiNhanHang,
                        ChiTiet = o.OrderDetails.Select(ct => new OrderItemDTO
                        {
                            MaThuoc = ct.MaSP,
                            TenThuoc = ct.Product.tenSP,
                            SoLuong = ct.SoLuong,
                            DonGia = ct.DonGia,
                            Tien = ct.SoLuong * ct.DonGia
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

            if (orderData == null)
                return NotFound(); // Không tìm thấy hoặc không phải đơn của mình

            // 2. Lấy thông tin User riêng
            var user = await UserManager.FindByIdAsync(userId);
            if (user == null) return Unauthorized();

            // 3. Ghép lại thành DTO hoàn chỉnh trả về Client
            var result = new OrderDetailDTO
            {
                MaHD = orderData.MaHD,
                NgayTao = orderData.NgayDat,
                TrangThai = orderData.TrangThai,
                HinhThucNhan = orderData.HinhThucNhanHang,
                TongTien = orderData.TongTien,
                DiaChiNhanHang = orderData.DiaChiNhanHang,
                ThongTinNguoiNhan = new CustomerInfoDTO
                {
                    HoTen = customer.HoTen, // Lấy từ bảng User
                    SDT = customer.SoDienThoai,
                    DiaChi = customer.DiaChi // Nếu User có trường Address
                },
                ChiTiet = orderData.ChiTiet
            };

            return Ok(result);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}