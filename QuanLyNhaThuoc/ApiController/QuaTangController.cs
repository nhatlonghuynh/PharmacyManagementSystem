using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace QuanLyNhaThuoc.Controllers
{
    [Authorize]
    [RoutePrefix("api/reward")]
    public class RewardController : ApiController
    {
        private readonly AppDbContext _db = new AppDbContext();

        // ============================
        // 1. LẤY DANH SÁCH QUÀ TẶNG
        // ============================
        [HttpGet]
        [Route("list")]
        public async Task<IHttpActionResult> GetDanhSachQua()
        {
            var listQua = new List<QuaTangDTO>();

            // Lấy tất cả quà trong bảng QuaThuong
            var rewards = await _db.QuaThuong
                                .Where(q => q.SoLuong > 0)
                                .ToListAsync();

            foreach (var v in rewards)
            {
                listQua.Add(new QuaTangDTO
                {
                    Id = v.Id,
                    TenQua = v.TenQua,
                    DiemCanDoi = v.DiemYeuCau,
                    // Xử lý đường dẫn ảnh
                    AnhMinhHoa = string.IsNullOrEmpty(v.HinhAnh)
                                 ? "assets/images/default.png"
                                 : $"images/promotion/{v.HinhAnh}",
                    // Trả về số lượng để App hiển thị "Hết hàng" nếu = 0
                     SoLuongTon= v.SoLuong
                });
            }
            return Ok(listQua);
        }

        // ============================
        // 2. ĐỔI QUÀ
        // ============================
        [HttpPost]
        [Route("redeem")]
        public async Task<IHttpActionResult> RedeemReward(YeuCauDoiQuaDTO req)
        {
            if (req == null) return BadRequest("Dữ liệu không hợp lệ.");
            var customer = await _db.KhachHang.FindAsync(req.MaKH);
            if (customer == null)
                return BadRequest("Không tìm thấy thông tin khách hàng.");
            using (var transaction = _db.Database.BeginTransaction())
            {
                try
                {
                    var rewardItem = await _db.QuaThuong.FindAsync(req.MaQua);

                    if (rewardItem == null)
                        return BadRequest("Quà tặng không tồn tại.");

                    // Kiểm tra tồn kho quan trọng nhất ở đây
                    if (rewardItem.SoLuong <= 0)
                        return BadRequest("Rất tiếc, món quà này đã hết hàng.");

                    var userPoints = customer.DiemTichLuy;


                    // So sánh điểm khách đang có với giá của món quà trong DB
                    if (userPoints < rewardItem.DiemYeuCau)
                        return BadRequest($"Bạn không đủ điểm. Món này cần {rewardItem.DiemYeuCau} điểm.");


                    // 3.1 Trừ tồn kho
                    rewardItem.SoLuong = rewardItem.SoLuong - 1;

                    // 3.2 Trừ điểm khách hàng
                    userPoints = userPoints - rewardItem.DiemYeuCau;

                    

                    // 3.3 Ghi lịch sử đổi quà
                    var lichSu = new RewardHistory
                    {
                        MaKH = customer.MaKH,
                        MaQua = req.MaQua, 
                        NgayDoi = DateTime.Now,
                        SoDiemDaDoi = rewardItem.DiemYeuCau
                    };
                    _db.LichSuDoiThuong.Add(lichSu);
                    await _db.SaveChangesAsync();
                    transaction.Commit();

                    return Ok(new
                    {
                        Message = "Đổi quà thành công!",
                        TenQua = rewardItem.TenQua,
                        DiemConLai = userPoints
                    });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return InternalServerError(ex);
                }
            }
        }
    }
}
