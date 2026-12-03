using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel; // Đảm bảo bạn đã tạo Class này
using Rotativa;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Warehouse_Staff.Controllers
{
    [Authorize(Roles = "Admin, Manager, Warehouse_Staff")]
    public class PurchaseRequestController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private readonly UserManager<AppUser> _userManager;

        public PurchaseRequestController()
        {
            var userStore = new UserStore<AppUser>(new AppDbContext());
            _userManager = new UserManager<AppUser>(userStore);
        }

        // --- HELPER: Lấy tên nhân viên từ bảng NhanVien ---
        private string GetCurrentEmployeeName()
        {
            var userId = User.Identity.GetUserId();
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == userId);
            // Nếu tìm thấy nhân viên thì lấy HoTen, không thì lấy Username đăng nhập
            return employee != null ? employee.HoTen : User.Identity.GetUserName();
        }

        // GET: Index
        public ActionResult Index()
        {
            var query = db.PhieuDeXuat.Include(p => p.NhaCungCap).AsQueryable();

            // 1. Lấy tên người dùng hiện tại
            string currentUser = GetCurrentEmployeeName();

            // 2. Phân quyền dữ liệu
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                // --- QUẢN LÝ / ADMIN: XEM HẾT ---
                // Ưu tiên đơn Chờ duyệt lên đầu
                query = query.OrderByDescending(x => x.TrangThai == "Chờ duyệt")
                             .ThenByDescending(x => x.NgayLap);
            }
            else
            {
                // --- NHÂN VIÊN KHO: XEM CỦA MÌNH + CỦA MANAGER ---

                // Bước A: Tìm danh sách các tên hiển thị (NguoiLap) của phe Manager
                var managerRole = db.Roles.FirstOrDefault(r => r.Name == "Manager");
                var listManagerNames = new List<string>();

                if (managerRole != null)
                {
                    // Lấy tất cả ID của User có role Manager
                    var managerIds = managerRole.Users.Select(u => u.UserId).ToList();

                    // Lấy Họ tên từ bảng NhanVien (nếu Manager có hồ sơ nhân viên)
                    var namesFromEmployee = db.NhanVien
                                              .Where(nv => managerIds.Contains(nv.AccountId))
                                              .Select(nv => nv.HoTen)
                                              .ToList();

                    // Lấy UserName từ bảng AspNetUsers (đề phòng Manager chưa có hồ sơ nhân viên)
                    var namesFromIdentity = db.Users
                                              .Where(u => managerIds.Contains(u.Id))
                                              .Select(u => u.UserName)
                                              .ToList();

                    // Gộp lại thành danh sách các tên có thể xuất hiện trong cột NguoiLap
                    listManagerNames = namesFromEmployee.Union(namesFromIdentity).ToList();
                }

                // Bước B: Lọc dữ liệu
                // Điều kiện: (Người lập là Tôi) HOẶC (Người lập nằm trong danh sách tên Manager)
                query = query.Where(x => x.NguoiLap == currentUser || listManagerNames.Contains(x.NguoiLap));

                // Ưu tiên xem đơn đã duyệt để nhập kho
                query = query.OrderByDescending(x => x.TrangThai == "Đã duyệt")
                             .ThenByDescending(x => x.NgayLap);
            }

            return View(query.ToList());
        }

        // API lấy sản phẩm theo NCC (Dùng cho AJAX)
        [HttpPost]
        public ActionResult GetProductsByNCC(int nccId)
        {
            // 1. Kiểm tra quyền: Logic tương tự hàm Create
            bool isManager = User.IsInRole("Manager");

            // 2. Khởi tạo Query lọc theo Nhà cung cấp trước
            var query = db.SanPham.Where(p => p.maNCC == nccId);

            // 3. Áp dụng bộ lọc trạng thái: 
            // Nếu KHÔNG PHẢI Manager thì chỉ được lấy sản phẩm "Đang bán"
            if (!isManager)
            {
                query = query.Where(p => p.TrangThai == "Đang bán");
            }

            // 4. Select dữ liệu trả về JSON
            var products = query.Select(p => new
            {
                p.maSP,
                p.tenSP,
                p.maNCC,
                TenNCC = p.Brand.tenNCC,
                p.TrangThai, // Bổ sung để Frontend biết SP nào ngừng bán (hiện màu đỏ/vàng)

                // Lấy giá nhập gần nhất (Xử lý null an toàn)
                GiaNhap = db.ChiTietPhieuNhap.Where(ct => ct.maSP == p.maSP)
                            .OrderByDescending(ct => ct.Id) // Hoặc theo ngày nhập
                            .Select(ct => ct.GiaNhap)
                            .FirstOrDefault()
            }).ToList();

            return Json(products);
        }


        // GET: Create - Giao diện tạo phiếu
        public ActionResult Create()
        {
            using (var db = new AppDbContext())
            {
                // --- SỬA LỖI TẠI ĐÂY ---
                // Thêm .ToList() để tải dữ liệu NCC vào RAM trước khi db bị dispose
                var listNCC = db.NhaCungCap.ToList();
                ViewBag.MaNCC = new SelectList(listNCC, "maNCC", "TenNCC");
                // -----------------------

                // 1. Xác định quyền hạn (Role)
                bool isManager = User.IsInRole("Manager");

                // 2. Khởi tạo Query lấy sản phẩm
                var productQuery = db.SanPham.AsQueryable();

                // 3. Áp dụng bộ lọc: Nếu KHÔNG PHẢI Manager thì chỉ lấy "Đang bán"
                if (!isManager)
                {
                    productQuery = productQuery.Where(p => p.TrangThai == "Đang bán");
                }

                // 4. Thực thi Query và Map sang ViewModel
                // Lưu ý: Đã dùng .ToList() ở cuối để ngắt kết nối database an toàn
                var products = productQuery.Select(p => new ProductSelectionViewModel
                {
                    maSP = p.maSP,
                    tenSP = p.tenSP,
                    MaNCC = p.maNCC,
                    TenNCC = p.Brand.tenNCC,
                    TrangThai = p.TrangThai,

                    // Lấy giá nhập gần nhất
                    GiaNhap = db.ChiTietPhieuNhap.Where(ct => ct.maSP == p.maSP)
                                                .OrderByDescending(ct => ct.Id)
                                                .Select(ct => ct.GiaNhap)
                                                .FirstOrDefault()
                }).ToList();

                ViewBag.AllProducts = products;

                // ==========================================================
                // 5. LOGIC GỢI Ý TỰ ĐỘNG (Auto Suggestion)
                // ==========================================================
                var model = new PurchaseRequest();
                model.ChiTietDeXuats = new List<PurchaseRequestDetail>();

                var now = DateTime.Now;
                var warningDate = now.AddDays(90);
                int minStock = 10;

                // A. Tìm ID sản phẩm có Tồn kho thấp
                var lowStockIds = db.TonKho.GroupBy(t => t.MaThuoc)
                    .Select(g => new { MaSP = g.Key, TongTon = g.Sum(x => x.SoLuongTon) })
                    .Where(x => x.TongTon <= minStock)
                    .Select(x => x.MaSP).ToList();

                // B. Tìm ID sản phẩm sắp hết hạn
                var expiryIds = db.TonKho.Where(t => t.HanSD <= warningDate && t.SoLuongTon > 0)
                    .Select(t => t.MaThuoc).ToList();

                // C. Gộp 2 danh sách ID lại
                var suggestIds = lowStockIds.Union(expiryIds).Distinct().ToList();

                // D. Tạo chi tiết đề xuất
                // Chỉ gợi ý những sản phẩm nằm trong danh sách 'products' (đã lọc quyền)
                var suggestionList = products.Where(p => suggestIds.Contains(p.maSP)).ToList();

                foreach (var item in suggestionList)
                {
                    model.ChiTietDeXuats.Add(new PurchaseRequestDetail
                    {
                        MaSP = item.maSP,
                        SanPham = new Products
                        {
                            tenSP = item.tenSP,
                            maNCC = item.MaNCC,
                            Brand = new Brands { tenNCC = item.TenNCC }
                        },
                        SoLuongDeXuat = 50,
                        GiaDuKien = item.GiaNhap > 0 ? item.GiaNhap : 0,
                        ThanhTienDuKien = 50 * (item.GiaNhap > 0 ? item.GiaNhap : 0)
                    });
                }

                return View(model);
            }
        }

        // POST: Create - Xử lý lưu và tách phiếu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string GhiChu, int[] maSP, int[] soLuong, decimal[] donGia, int[] maNCCs)
        {
            // 1. Lấy tên nhân viên
            string currentUser = GetCurrentEmployeeName();

            // 2. Kiểm tra quyền Manager
            bool isManager = User.IsInRole("Manager");

            // Kiểm tra dữ liệu đầu vào
            if (maSP != null && maSP.Length > 0 && maNCCs != null)
            {
                // Tạo danh sách tạm
                var listItems = new List<TempItem>();
                for (int i = 0; i < maSP.Length; i++)
                {
                    listItems.Add(new TempItem
                    {
                        MaSP = maSP[i],
                        SoLuong = soLuong[i],
                        DonGia = donGia[i],
                        MaNCC = maNCCs[i]
                    });
                }

                // Gom nhóm theo Nhà Cung Cấp
                var groups = listItems.GroupBy(x => x.MaNCC);
                int countPhieu = 0;

                foreach (var group in groups)
                {
                    // --- TẠO HEADER PHIẾU ---
                    var phieu = new PurchaseRequest();
                    phieu.maNCC = group.Key;
                    phieu.NgayLap = DateTime.Now;
                    phieu.NguoiLap = currentUser; // Lưu tên nhân viên
                    phieu.TongTienDuKien = 0;

                    // Xử lý duyệt tự động nếu là Manager
                    if (isManager)
                    {
                        phieu.TrangThai = "Đã duyệt";
                        phieu.NguoiDuyet = currentUser;
                        phieu.NgayDuyet = DateTime.Now;
                        phieu.GhiChu = string.IsNullOrEmpty(GhiChu)
                                       ? $"Tách tự động (Manager) - NCC #{group.Key}"
                                       : GhiChu + $" (Tách tự động - NCC #{group.Key})";
                    }
                    else
                    {
                        phieu.TrangThai = "Chờ duyệt";
                        phieu.NguoiDuyet = null;
                        phieu.NgayDuyet = null;
                        phieu.GhiChu = string.IsNullOrEmpty(GhiChu)
                                       ? $"Tách tự động - NCC #{group.Key}"
                                       : GhiChu + $" (Tách tự động - NCC #{group.Key})";
                    }

                    db.PhieuDeXuat.Add(phieu);
                    db.SaveChanges(); // Lưu để lấy ID

                    // --- LƯU CHI TIẾT ---
                    foreach (var item in group)
                    {
                        var detail = new PurchaseRequestDetail
                        {
                            MaPhieuDeXuat = phieu.MaPhieuDeXuat,
                            MaSP = item.MaSP,
                            SoLuongDeXuat = item.SoLuong,
                            GiaDuKien = item.DonGia,
                            ThanhTienDuKien = item.SoLuong * item.DonGia,
                            // Nếu Manager tạo thì duyệt luôn số lượng đề xuất
                            SoLuongDuyet = isManager ? item.SoLuong : 0
                        };

                        phieu.TongTienDuKien += detail.ThanhTienDuKien;
                        db.ChiTietPhieuDeXuat.Add(detail);
                    }

                    db.Entry(phieu).State = EntityState.Modified;
                    countPhieu++;
                }

                db.SaveChanges();
                TempData["Success"] = isManager
                    ? $"Đã tạo và tự động duyệt {countPhieu} phiếu đề xuất."
                    : $"Đã tạo thành công {countPhieu} phiếu đề xuất (chờ duyệt).";

                return RedirectToAction("Index");
            }

            TempData["Error"] = "Vui lòng chọn ít nhất 1 sản phẩm.";
            return RedirectToAction("Create");
        }

        // GET: Details
        public ActionResult Details(int id)
        {
            var phieu = db.PhieuDeXuat.Include(p => p.NhaCungCap)
                                      .Include(p => p.ChiTietDeXuats.Select(c => c.SanPham))
                                      .FirstOrDefault(p => p.MaPhieuDeXuat == id);
            if (phieu == null) return HttpNotFound();
            return View(phieu);
        }

        // POST: Approve (Chỉ Manager)
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public ActionResult Approve(int id, string status, string note, int[] detailId, int[] approvedQty)
        {
            var phieu = db.PhieuDeXuat.Find(id);
            if (phieu != null)
            {
                phieu.TrangThai = status; // "Đã duyệt" hoặc "Từ chối"
                phieu.GhiChu = note;
                phieu.NgayDuyet = DateTime.Now;

                // Lưu tên người duyệt theo logic mới
                phieu.NguoiDuyet = GetCurrentEmployeeName();

                // Cập nhật số lượng duyệt cho từng sản phẩm
                if (detailId != null && approvedQty != null)
                {
                    decimal newTotal = 0;
                    for (int i = 0; i < detailId.Length; i++)
                    {
                        var dt = db.ChiTietPhieuDeXuat.Find(detailId[i]);
                        if (dt != null)
                        {
                            // Nếu từ chối thì SL duyệt = 0
                            dt.SoLuongDuyet = (status == "Từ chối") ? 0 : approvedQty[i];
                            newTotal += dt.SoLuongDuyet * dt.GiaDuKien;
                        }
                    }
                    phieu.TongTienDuKien = newTotal;
                }

                db.SaveChanges();
                TempData["Success"] = $"Đã cập nhật trạng thái phiếu #{id}: {status}";
            }
            return RedirectToAction("Index");
        }

        // 1. Action để View PDF (Dùng cho Rotativa render)
        [AllowAnonymous]
        public ActionResult PurchaseOrderPDF(int id, bool isEnglish)
        {
            var phieu = db.PhieuDeXuat.Include(p => p.NhaCungCap)
                                      .Include(p => p.ChiTietDeXuats.Select(c => c.SanPham))
                                      .FirstOrDefault(p => p.MaPhieuDeXuat == id);

            ViewBag.IsEnglish = isEnglish;
            return View(phieu);
        }

        // 2. Action Gửi Email (Chính)
        [HttpPost]
        [Authorize(Roles = "Warehouse_Staff")]
        public ActionResult SendMailToSupplier(int id)
        {
            try
            {
                // A. Lấy thông tin phiếu
                var phieu = db.PhieuDeXuat.Include(p => p.NhaCungCap).FirstOrDefault(p => p.MaPhieuDeXuat == id);
                if (phieu == null) return HttpNotFound();

                // Kiểm tra điều kiện
                if (phieu.TrangThai != "Đã duyệt")
                {
                    TempData["Error"] = "Chỉ được gửi email cho phiếu đã duyệt!";
                    return RedirectToAction("Details", new { id = id });
                }
                if (string.IsNullOrEmpty(phieu.NhaCungCap.email))
                {
                    TempData["Error"] = "Nhà cung cấp này chưa cập nhật địa chỉ Email!";
                    return RedirectToAction("Details", new { id = id });
                }

                // B. Xác định Ngôn ngữ (Logic: Nếu khác 'Việt Nam' -> Tiếng Anh)
                string quocGia = phieu.NhaCungCap.QuocGia ?? "";
                bool isEnglish = !quocGia.Trim().Equals("Việt Nam", StringComparison.OrdinalIgnoreCase)
                              && !quocGia.Trim().Equals("Viet Nam", StringComparison.OrdinalIgnoreCase);

                // C. Tạo PDF (Lưu vào MemoryStream)
                var pdfResult = new ActionAsPdf("PurchaseOrderPDF", new { id = id, isEnglish = isEnglish })
                {
                    FileName = $"PO_{phieu.MaPhieuDeXuat}.pdf"
                };
                var pdfBytes = pdfResult.BuildPdf(ControllerContext);
                var pdfStream = new MemoryStream(pdfBytes);

                // D. Cấu hình nội dung Email (Trang trọng)
                string subject = "";
                string body = "";

                if (isEnglish)
                {
                    subject = $"[Pharmacy] Purchase Order #{phieu.MaPhieuDeXuat}";
                    body = $@"
                        <p>Dear <b>{phieu.NhaCungCap.tenNCC}</b>,</p>
                        <p>We would like to place an order as detailed in the attached PDF file.</p>
                        <p><b>PO Number:</b> {phieu.MaPhieuDeXuat}<br />
                        <b>Date:</b> {phieu.NgayLap:dd/MM/yyyy}<br />
                        <b>Total Amount:</b> {phieu.TongTienDuKien:N0} VND</p>
                        <p>Please confirm the receipt of this order and let us know the estimated delivery date.</p>
                        <p>Sincerely,<br />Import Department<br /> Pharmacy</p>";
                }
                else
                {
                    subject = $"[Nhà Thuốc] Đơn Đặt Hàng #{phieu.MaPhieuDeXuat}";
                    body = $@"
                        <p>Kính gửi <b>{phieu.NhaCungCap.tenNCC}</b>,</p>
                        <p>Dựa trên nhu cầu nhập hàng, chúng tôi xin gửi đơn đặt hàng chi tiết trong file PDF đính kèm.</p>
                        <p><b>Mã phiếu:</b> {phieu.MaPhieuDeXuat}<br />
                        <b>Ngày lập:</b> {phieu.NgayLap:dd/MM/yyyy}<br />
                        <b>Tổng giá trị:</b> {phieu.TongTienDuKien:N0} VNĐ</p>
                        <p>Quý đối tác vui lòng xác nhận đơn hàng và phản hồi thời gian giao hàng dự kiến.</p>
                        <p>Trân trọng,<br />Phòng Nhập Hàng<br />Hệ thống Nhà thuốc </p>";
                }

                // E. Gửi Email (SMTP)
                SendEmail(phieu.NhaCungCap.email, subject, body, pdfStream, $"PO_{phieu.MaPhieuDeXuat}.pdf");

                TempData["Success"] = $"Đã gửi email thành công đến: {phieu.NhaCungCap.email}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi gửi mail: " + ex.Message;
            }

            return RedirectToAction("Details", new { id = id });
        }

        // Helper: Hàm cấu hình SMTP (Bạn thay Email/Pass của bạn vào đây)
        private void SendEmail(string toEmail, string subject, string body, Stream attachmentStream, string attachmentName)
        {
            // Cấu hình Gmail (Ví dụ)
            var fromEmail = ConfigurationManager.AppSettings["MailAccount"];
            var fromPassword = ConfigurationManager.AppSettings["MailPassword"]; // Mật khẩu ứng dụng (App Password)

            var mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "Quan Ly Nha Thuoc System");
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            // Đính kèm file PDF
            if (attachmentStream != null)
            {
                attachmentStream.Position = 0; // Reset stream về đầu
                mail.Attachments.Add(new Attachment(attachmentStream, attachmentName, "application/pdf"));
            }

            var smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        // Class tạm dùng trong Controller
        public class TempItem
        {
            public int MaSP { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public int MaNCC { get; set; }
        }
    }
}