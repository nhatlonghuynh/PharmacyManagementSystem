using Microsoft.AspNet.Identity;
using PayOS;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;
using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.Models.DTOs; 
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions; 
using System.Web.Http;
using Microsoft.AspNet.WebHooks;

namespace QuanLyNhaThuoc.Controllers
{
    public static class OrderConst
    {
        public const string PaymentCOD = "COD";
        public const string PaymentPayOS = "PAYOS";

        public const string StatusChoThanhToan = "Chờ thanh toán";
        public const string StatusChoDuyet = "Chờ xử lý";
        public const string StatusDangGiao = "Đang giao";
        public const string StatusDaGiao = "Đã giao";
        public const string StatusDaHuy = "Đã hủy";
        public const string StatusYeuCauHuy = "Đang yêu cầu hủy";

        public const string PayStatusChuaTT = "Chưa thanh toán";
        public const string PayStatusDaTT = "Đã thanh toán";
    }

    [Authorize]
    [RoutePrefix("api/order")]
    public class HoaDonController : ApiController
    {
        private readonly AppDbContext _db = new AppDbContext();
        private readonly PayOSClient _payOS; // Dùng class PayOS chuẩn từ thư viện

        private const int POINT_VALUE_REDEEM = 10;     // 1 điểm = 10 VND
        private const int VND_PER_POINT_REWARD = 1000; // 1000 VND = 1 điểm

        public HoaDonController()
        {
            _payOS = new PayOSClient(
                ConfigurationManager.AppSettings["PayOS_ClientId"],
                ConfigurationManager.AppSettings["PayOS_ApiKey"],
                ConfigurationManager.AppSettings["PayOS_ChecksumKey"]
            );
        }

        // ==========================================
        // 1. TẠO ĐƠN HÀNG
        // ==========================================
        [HttpPost]
        [Route("tao-don-tam")]
        public async Task<IHttpActionResult> TaoDonHangTam([FromBody] TaoDonHangRequest req)
        {
            if (req?.SanPhams == null || !req.SanPhams.Any()) return BadRequest("Đơn hàng rỗng.");

            // A. LẤY THÔNG TIN KHÁCH HÀNG TỪ TOKEN
            string accountId = User.Identity.GetUserId();
            var customer = await _db.KhachHang.FirstOrDefaultAsync(c => c.AccountId == accountId);

            if (customer == null) return BadRequest("Không tìm thấy thông tin khách hàng.");

            // B. Validate tồn kho
            foreach (var sp in req.SanPhams)
            {
                var totalTon = await _db.TonKho.Where(t => t.MaThuoc == sp.MaSP).SumAsync(t => (int?)t.SoLuongTon) ?? 0;
                if (totalTon < sp.SoLuong) return BadRequest($"Sản phẩm {sp.MaSP} không đủ hàng (còn {totalTon}).");
            }

            // C. Tính toán tiền & Validate điểm
            decimal tongTienHang = req.SanPhams.Sum(s => (decimal)s.GiaThucTe * s.SoLuong);

            if (req.DiemSuDung > customer.DiemTichLuy)
                return BadRequest("Điểm tích lũy không đủ.");

            decimal tienGiam = (decimal)req.DiemSuDung * POINT_VALUE_REDEEM;
            decimal tongTienSauGiam = Math.Max(tongTienHang - tienGiam, 0);

            // D. Tạo Object Order (HoaDon)
            string trangThaiBanDau = (req.PaymentMethod == OrderConst.PaymentCOD)
                                     ? OrderConst.StatusChoDuyet
                                     : OrderConst.StatusChoThanhToan;

            var order = new Order // Tên Entity khớp với DBContext
            {
                MaKH = customer.MaKH,
                NgayDat = DateTime.Now,
                TongTien = tongTienSauGiam,
                DiaChiNhanHang = req.DiaChiNhanHang,
                TrangThai = trangThaiBanDau,
                GhiChu = req.GhiChu,
                TrangThaiThanhToan = OrderConst.PayStatusChuaTT,
                DiemDaDung = req.DiemSuDung, // [QUAN TRỌNG] Lưu số điểm đã dùng vào DB

                // Map chi tiết
                OrderDetails = req.SanPhams.Select(sp => new OrderDetail
                {
                    MaSP = sp.MaSP,
                    SoLuong = sp.SoLuong,
                    DonGia = (decimal)sp.GiaThucTe
                }).ToList()
            };

            // E. TRANSACTION: TẠO ĐƠN -> TRỪ ĐIỂM -> XỬ LÝ THANH TOÁN
            using (var tran = _db.Database.BeginTransaction())
            {
                try
                {
                    _db.HoaDon.Add(order);

                    // 1. Trừ điểm tích lũy ngay lập tức (để tránh hack điểm)
                    if (req.DiemSuDung > 0)
                    {
                        customer.DiemTichLuy -= req.DiemSuDung;
                    }

                    await _db.SaveChangesAsync(); // Đã có MaHD sau lệnh này

                    // CASE 1: ĐƠN 0 ĐỒNG -> Hoàn tất luôn
                    if (order.TongTien == 0)
                    {
                        await ProcessOrderSuccessAsync(order); // Trừ kho, cộng điểm thưởng (0đ thì thưởng 0 điểm)
                        tran.Commit();
                        return Ok(new { Message = "Thanh toán bằng điểm thành công.", MaHD = order.MaHD, TongTien = 0 });
                    }

                    // CASE 2: COD -> Trừ kho ngay, chờ giao hàng
                    if (req.PaymentMethod == OrderConst.PaymentCOD)
                    {
                        await DeductInventoryAsync(order);
                        await _db.SaveChangesAsync();
                        tran.Commit();
                        return Ok(new { Message = "Đặt hàng COD thành công.", MaHD = order.MaHD, TongTien = order.TongTien });
                    }

                    // CASE 3: PAYOS -> Tạo Link, chưa trừ kho
                    long orderCode = GenerateOrderCode();
                    var linkResponse = await CreatePayOSLink(order, orderCode);

                    order.PayOSOrderCode = orderCode.ToString();
                    await _db.SaveChangesAsync();
                    tran.Commit();

                    return Ok(new
                    {
                        Message = "Tạo link thành công",
                        MaHD = order.MaHD,
                        CheckoutUrl = linkResponse.CheckoutUrl,
                        PayOSOrderCode = orderCode
                    });
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return InternalServerError(ex);
                }
            }
        }

        // ==========================================
        // 2. KHÁCH HỦY ĐƠN & ADMIN HOÀN TIỀN
        // ==========================================
        [HttpPost]
        [Route("yeu-cau-huy")]
        public async Task<IHttpActionResult> YeuCauHuy([FromBody] HuyDonRequest req)
        {
            if (req == null || req.MaHD <= 0) return BadRequest("Mã hóa đơn không hợp lệ.");

            using (var tran = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = await _db.HoaDon.Include(x => x.OrderDetails)
                                                .FirstOrDefaultAsync(x => x.MaHD == req.MaHD);

                    if (order == null) return NotFound();
                    if (order.TrangThai == OrderConst.StatusDaHuy)
                        return BadRequest("Đơn hàng này đã bị hủy trước đó.");

                    // === A. ĐƠN CHƯA THANH TOÁN (Hủy ngay) ===
                    if (order.TrangThaiThanhToan == OrderConst.PayStatusChuaTT)
                    {
                        // 1. Hoàn điểm (Dựa trên cột DiemDaDung vừa thêm vào DB)
                        if (order.DiemDaDung > 0)
                        {
                            var customer = await _db.KhachHang.FirstOrDefaultAsync(c => c.MaKH == order.MaKH);
                            if (customer != null)
                            {
                                customer.DiemTichLuy += (int)order.DiemDaDung;
                            }
                        }

                        // 2. Hoàn kho (Chỉ hoàn nếu kho ĐÃ BỊ TRỪ: là COD hoặc Đơn 0đ)
                        // Nếu là PayOS chưa thanh toán thì chưa trừ kho nên không cần hoàn
                        bool daTruKho = (order.PayOSOrderCode == null) || (order.TongTien == 0);

                        if (daTruKho)
                        {
                            await RestoreInventoryAsync(order);
                        }

                        order.TrangThai = OrderConst.StatusDaHuy;
                        order.GhiChu = (order.GhiChu ?? "") + " | Khách hủy (chưa TT)";

                        await _db.SaveChangesAsync();
                        tran.Commit();
                        return Ok(new { Message = "Đã hủy đơn hàng thành công." });
                    }

                    // === B. ĐÃ THANH TOÁN (Gửi yêu cầu) ===
                    else
                    {
                        order.TrangThai = OrderConst.StatusYeuCauHuy;
                        order.GhiChu = (order.GhiChu ?? "") + " | Khách yêu cầu hủy";

                        await _db.SaveChangesAsync();
                        tran.Commit();
                        return Ok(new { Message = "Yêu cầu hủy đã được gửi. Vui lòng chờ Admin phê duyệt." });
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return InternalServerError(ex);
                }
            }
        }

        // ==========================================
        // 3. WEBHOOK (PayOS gọi vào khi TT thành công)
        // ==========================================
        [HttpPost]
        [Route("webhook")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> PayOSWebhook([FromBody] Webhook webhook)
        {
            try
            {
                var webhookData = await _payOS.Webhooks.VerifyAsync(webhook);
                if (webhookData.Code != "00") return Ok("Payment failed/pending");

                string orderCodeStr = webhookData.OrderCode.ToString();

                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var order = await _db.HoaDon.Include(o => o.OrderDetails)
                                                .FirstOrDefaultAsync(o => o.PayOSOrderCode == orderCodeStr);

                    if (order == null) return NotFound();
                    if (order.TrangThaiThanhToan == OrderConst.PayStatusDaTT) return Ok("Already Processed");

                    try
                    {
                        // PayOS thành công -> Trừ kho, cộng điểm tích lũy
                        await ProcessOrderSuccessAsync(order);
                        scope.Complete();
                    }
                    catch (Exception)
                    {
                        return Ok("Error processing internal logic");
                    }
                }
                return Ok("Success");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        // ==========================================
        // 4. KHÁCH HÀNG XÁC NHẬN ĐÃ NHẬN HÀNG
        // ==========================================
        [HttpPost]
        [Route("xac-nhan-nhan-hang")]
        public async Task<IHttpActionResult> XacNhanNhanHang([FromBody] XacNhanDonHangRequest req)
        {
            if (req == null || req.MaHD <= 0) return BadRequest("Mã hóa đơn không hợp lệ.");

            // Lấy ID khách hàng từ Token đăng nhập để đảm bảo chính chủ
            string accountId = User.Identity.GetUserId();
            var customer = await _db.KhachHang.FirstOrDefaultAsync(c => c.AccountId == accountId);
            if (customer == null) return BadRequest("Không xác định được khách hàng.");

            using (var tran = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = await _db.HoaDon.FirstOrDefaultAsync(x => x.MaHD == req.MaHD && x.MaKH == customer.MaKH);

                    if (order == null) return NotFound();
                    if (order.TrangThai != OrderConst.StatusDangGiao)
                    {
                        return BadRequest($"Đơn hàng đang ở trạng thái '{order.TrangThai}', không thể xác nhận đã nhận.");
                    }
                    order.TrangThai = OrderConst.StatusDaGiao;
                    if (order.TrangThaiThanhToan == OrderConst.PayStatusChuaTT)
                    {
                        order.TrangThaiThanhToan = OrderConst.PayStatusDaTT; 
                        int pointsEarned = (int)(order.TongTien / VND_PER_POINT_REWARD);
                        if (pointsEarned > 0)
                        {
                            customer.DiemTichLuy += pointsEarned;
                        }
                    }

                    await _db.SaveChangesAsync();
                    tran.Commit();

                    return Ok(new
                    {
                        Message = "Xác nhận nhận hàng thành công!",
                        MaHD = order.MaHD,
                        TrangThai = order.TrangThai,
                        DiemTichLuyHienTai = customer.DiemTichLuy
                    });
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return InternalServerError(ex);
                }
            }
        }

        // ==========================================
        // 5. HELPER METHODS (CLEAN CODE)
        // ==========================================

        private async Task ProcessOrderSuccessAsync(Order order)
        {
            // 1. Trừ tồn kho
            await DeductInventoryAsync(order);

            // 2. Cộng điểm thưởng
            int pointsEarned = (int)(order.TongTien / VND_PER_POINT_REWARD);

            if (pointsEarned > 0)
            {
                var customer = await _db.KhachHang.FirstOrDefaultAsync(c => c.MaKH == order.MaKH);
                if (customer != null)
                {
                    customer.DiemTichLuy += pointsEarned;
                    // Có thể thêm hàm UpdateLevel(customer) ở đây
                }
            }

            // 3. Cập nhật trạng thái
            order.TrangThaiThanhToan = OrderConst.PayStatusDaTT;
            order.TrangThai = OrderConst.StatusChoDuyet;
            // order.NgayThanhToan = DateTime.Now; // Uncomment nếu có cột này

            await _db.SaveChangesAsync();
        }

        // Hàm trừ kho (FIFO)
        private async Task DeductInventoryAsync(Order order)
        {
            foreach (var detail in order.OrderDetails)
            {
                var loHangList = await _db.TonKho.Where(t => t.MaThuoc == detail.MaSP && t.SoLuongTon > 0)
                                                 .OrderBy(t => t.NgayNhap).ToListAsync();

                int currentStock = loHangList.Sum(x => (int?)x.SoLuongTon) ?? 0;
                if (currentStock < detail.SoLuong) throw new Exception($"Hết hàng SP: {detail.MaSP}");

                int remain = detail.SoLuong;
                foreach (var lo in loHangList)
                {
                    if (remain <= 0) break;
                    int deduction = Math.Min((int)lo.SoLuongTon, remain);
                    lo.SoLuongTon -= deduction;
                    remain -= deduction;
                }
            }
        }

        // Hàm hoàn kho (LIFO - Nhập sau trả trước để dễ quản lý date)
        private async Task RestoreInventoryAsync(Order order)
        {
            foreach (var detail in order.OrderDetails)
            {
                var lo = await _db.TonKho.OrderByDescending(t => t.NgayNhap)
                                         .FirstOrDefaultAsync(t => t.MaThuoc == detail.MaSP);
                if (lo != null)
                {
                    lo.SoLuongTon += detail.SoLuong;
                }
                else
                {
                    _db.TonKho.Add(new Inventory
                    {
                        MaThuoc = detail.MaSP,
                        SoLuongTon = detail.SoLuong,
                        NgayNhap = DateTime.Now,
                        GiaNhap = 0,
                        HanSD = DateTime.Now.AddYears(1)
                    });
                }
            }
        }

        // [QUAN TRỌNG] Hàm hoàn tiền xử lý logic trả điểm dựa trên cột DiemDaDung
        private async Task ProcessRefundAsync(Order order)
        {
            var customer = await _db.KhachHang.FirstOrDefaultAsync(c => c.MaKH == order.MaKH);

            // 1. Khôi phục điểm đã dùng (Dựa trên DB, không cần tính ngược)
            if (customer != null && order.DiemDaDung > 0)
            {
                customer.DiemTichLuy += (int)order.DiemDaDung;
            }

            // 2. Thu hồi điểm đã thưởng (Nếu đơn đã thanh toán & được cộng điểm trước đó)
            if (order.TrangThaiThanhToan == OrderConst.PayStatusDaTT && customer != null)
            {
                int pointsEarned = (int)(order.TongTien / VND_PER_POINT_REWARD);
                if (pointsEarned > 0)
                {
                    // Trừ điểm thưởng, đảm bảo không âm
                    customer.DiemTichLuy = Math.Max(0, customer.DiemTichLuy - pointsEarned);
                }
            }

            // 3. Khôi phục tồn kho
            await RestoreInventoryAsync(order);

            await _db.SaveChangesAsync();
        }

        // Hàm sinh mã đơn hàng cho PayOS
        private long GenerateOrderCode()
        {
            long code;
            do
            {
                string str = DateTime.Now.ToString("yyMMdd") + new Random().Next(1000, 9999);
                code = long.Parse(str);
            } while (_db.HoaDon.Any(x => x.PayOSOrderCode == code.ToString()));
            return code;
        }

        // Hàm tạo link thanh toán PayOS
        private async Task<CreatePaymentLinkResponse> CreatePayOSLink(Order order, long code)

        {

            int amountToPay = (int)order.TongTien;
            var req = new CreatePaymentLinkRequest

            {

                OrderCode = code,

                Amount = amountToPay,

                Description = $"Don Hang #{order.MaHD}",

                ReturnUrl = "nhathuoc://payment-result",

                CancelUrl = "nhathuoc://payment-cancel"

            };

            return await _payOS.PaymentRequests.CreateAsync(req);

        }

    

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}