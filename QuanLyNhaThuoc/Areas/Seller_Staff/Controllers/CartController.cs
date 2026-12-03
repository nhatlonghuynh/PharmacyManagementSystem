using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel; // Đảm bảo có namespace này cho CartCheckOutViewModel
using System;
using System.Collections.Generic;
using System.IO; // QUAN TRỌNG: Để dùng MemoryStream, StreamReader, Path...
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Tesseract;
using System.Net;
using System.Net.Mail;
using System.Configuration;

namespace QuanLyNhaThuoc.Areas.Seller_Staff.Controllers
{
    [Authorize(Roles = "Seller_Staff, Manager, Admin")]
    public class CartController : Controller
    {
        AppDbContext db = new AppDbContext();

        // =========================================================================
        // 1. QUẢN LÝ ĐƠN HÀNG ONLINE (DUYỆT/HỦY)
        // =========================================================================

        public ActionResult OrderIndex()
        {
            // Lấy các đơn hàng chờ xử lý
            // Include Customer để hiển thị tên khách hàng nếu cần
            List<Order> orders = db.HoaDon
                                   .Include("Customer")
                                   .Where(m => m.TrangThai == "Chờ xử lý")
                                   .OrderByDescending(m => m.NgayDat)
                                   .ToList();
            return View(orders);
        }

        public ActionResult OrderApproval(int id)
        {
            // 1. Tìm đơn hàng kèm thông tin chi tiết và khách hàng (để lấy Email)
            var order = db.HoaDon.Include("Customer") // Lấy thông tin khách hàng
                                 .Include("OrderDetails.Product") // Lấy thông tin sản phẩm để in vào mail
                                 .FirstOrDefault(o => o.MaHD == id);

            if (order == null) return HttpNotFound();

            // 2. Cập nhật trạng thái
            order.TrangThai = "Đã duyệt";
            order.NgayDuyet = DateTime.Now;

            // 3. Lưu vết người duyệt (Giữ nguyên logic của bạn)
            string currentUserId = User.Identity.GetUserId();
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == currentUserId);
            order.NguoiDuyet = employee != null ? employee.HoTen : User.Identity.GetUserName();

            db.SaveChanges(); // Lưu vào DB trước

            // 4. GỬI EMAIL THÔNG BÁO (Mới thêm)
            if (order.Customer != null && !string.IsNullOrEmpty(order.Customer.Account.Email))
            {
                // Chạy bất đồng bộ hoặc chạy nền để không làm user phải chờ lâu
                // Nhưng trong đồ án, gọi trực tiếp cho đơn giản cũng được
                SendOrderConfirmationEmail(order, order.Customer.Account.Email);
            }

            TempData["Success"] = $"Đã duyệt đơn hàng #{id} và gửi email thông báo.";
            return RedirectToAction("OrderIndex");
        }

        public ActionResult OrderReject(int id)
        {
            var order = db.HoaDon.Find(id);
            if (order == null) return HttpNotFound();
            return View(order);
        }

        [HttpPost]
        public ActionResult OrderReject(int id, string GhiChu)
        {
            var order = db.HoaDon.Find(id);
            if (order == null) return HttpNotFound();

            order.TrangThai = "Đã hủy"; // Chuẩn hóa trạng thái
            order.GhiChu = GhiChu;

            // Lưu người hủy
            string currentUserId = User.Identity.GetUserId();
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == currentUserId);
            order.NguoiDuyet = employee != null ? employee.HoTen : User.Identity.GetUserName();

            db.SaveChanges();

            TempData["Success"] = $"Đã từ chối đơn hàng #{id}.";
            return RedirectToAction("OrderIndex");
        }

        [HttpPost]
        public ActionResult BulkAction(int[] selectedOrders, string actionType)
        {
            if (selectedOrders == null || selectedOrders.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một đơn hàng!";
                return RedirectToAction("OrderIndex");
            }

            string currentUserId = User.Identity.GetUserId();
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == currentUserId);
            string reviewerName = employee != null ? employee.HoTen : User.Identity.GetUserName();

            // Danh sách tạm để chứa các đơn hàng cần gửi mail
            var ordersToSendEmail = new List<Order>();

            // --- GIAI ĐOẠN 1: CẬP NHẬT DATABASE ---
            foreach (var id in selectedOrders)
            {
                // Phải Include Customer và OrderDetails để lát nữa có dữ liệu gửi mail
                var order = db.HoaDon.Include("Customer")
                                     .Include("OrderDetails.Product")
                                     .FirstOrDefault(o => o.MaHD == id);

                if (order != null && actionType == "confirm")
                {
                    // Chỉ xử lý nếu đơn đang chờ (tránh duyệt lại đơn đã duyệt)
                    if (order.TrangThai == "Chờ xử lý")
                    {
                        order.TrangThai = "Đã duyệt";
                        order.NgayDuyet = DateTime.Now;
                        order.NguoiDuyet = reviewerName;

                        // Thêm vào danh sách chờ gửi mail nếu có email khách hàng
                        if (order.Customer != null && !string.IsNullOrEmpty(order.Customer.Account.Email))
                        {
                            ordersToSendEmail.Add(order);
                        }
                    }
                }
            }

            // Lưu tất cả thay đổi xuống DB một lần
            db.SaveChanges();

            // --- GIAI ĐOẠN 2: GỬI EMAIL HÀNG LOẠT ---
            if (ordersToSendEmail.Count > 0)
            {
                // Cách tối ưu: Chạy tiến trình gửi mail ẩn (Background Task)
                // Giúp Admin không phải ngồi chờ web quay vòng vòng
                System.Threading.Tasks.Task.Run(() =>
                {
                    foreach (var order in ordersToSendEmail)
                    {
                        try
                        {
                            // Gọi hàm gửi mail bạn đã viết ở bước trước
                            SendOrderConfirmationEmail(order, order.Customer.Account.Email);
                        }
                        catch
                        {
                            // Nếu lỗi gửi mail thì bỏ qua, không làm ảnh hưởng luồng chính
                            // Có thể ghi log vào file text ở đây nếu cần
                        }
                    }
                });
            }

            TempData["Success"] = $"Đã duyệt thành công {selectedOrders.Length} đơn hàng. Email xác nhận đang được gửi đi.";
            return RedirectToAction("OrderIndex");
        }

        public ActionResult BulkReject(int[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                TempData["Error"] = "Không có đơn hàng nào được chọn!";
                return RedirectToAction("OrderIndex");
            }
            ViewBag.SelectedIds = ids;
            return View();
        }

        [HttpPost]
        public ActionResult BulkRejectConfirm(int[] selectedOrders, string reason)
        {
            if (selectedOrders == null || selectedOrders.Length == 0)
            {
                TempData["Error"] = "Không có đơn hàng nào được chọn!";
                return RedirectToAction("OrderIndex");
            }

            string currentUserId = User.Identity.GetUserId();
            var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == currentUserId);
            string reviewerName = employee != null ? employee.HoTen : User.Identity.GetUserName();

            foreach (var id in selectedOrders)
            {
                var order = db.HoaDon.Find(id);
                if (order != null)
                {
                    order.TrangThai = "Đã hủy";
                    order.GhiChu = reason;
                    order.NguoiDuyet = reviewerName;
                }
            }

            db.SaveChanges();
            TempData["Success"] = $"Đã hủy {selectedOrders.Length} đơn hàng thành công!";
            return RedirectToAction("OrderIndex");
        }

        private void SendOrderConfirmationEmail(Order order, string customerEmail)
        {
            try
            {
                // 1. Lấy thông tin cấu hình từ Web.config
                var fromEmail = ConfigurationManager.AppSettings["MailAccount"];
                var fromPassword = ConfigurationManager.AppSettings["MailPassword"];
                var displayName = "Nhà Thuốc";

                // 2. Tạo nội dung Email (HTML) chuyên nghiệp
                string subject = $"[Xác nhận đơn hàng #{order.MaHD}] Đơn hàng của bạn đã được duyệt!";

                string body = $@"
            <div style='font-family: Arial, sans-serif; color: #333; max-width: 600px; margin: 0 auto; border: 1px solid #ddd; padding: 20px;'>
                <h2 style='color: #28a745; text-align: center;'>ĐƠN HÀNG ĐÃ ĐƯỢC DUYỆT</h2>
                <p>Xin chào <strong>{order.Customer.HoTen}</strong>,</p>
                <p>Cảm ơn quý khách đã đặt hàng tại Nhà Thuốc. Đơn hàng của quý khách đã được duyệt.</p>
                
                <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                
                <h3 style='color: #0056b3;'>THÔNG TIN ĐƠN HÀNG #{order.MaHD}</h3>
                <p><strong>Ngày đặt:</strong> {order.NgayDat:dd/MM/yyyy HH:mm}</p>
                <p><strong>Trạng thái:</strong> <span style='color: #28a745; font-weight: bold;'>Đã duyệt</span></p>
                <p><strong>Vui lòng xác nhận thanh toán đơn hàng</p>
                
                <table style='width: 100%; border-collapse: collapse; margin-top: 15px;'>
                    <thead style='background-color: #f8f9fa;'>
                        <tr>
                            <th style='padding: 10px; border: 1px solid #ddd; text-align: left;'>Sản phẩm</th>
                            <th style='padding: 10px; border: 1px solid #ddd; text-align: center;'>SL</th>
                            <th style='padding: 10px; border: 1px solid #ddd; text-align: right;'>Thành tiền</th>
                        </tr>
                    </thead>
                    <tbody>";

                // Lặp qua chi tiết đơn hàng để thêm vào bảng
                foreach (var item in order.OrderDetails)
                {
                    body += $@"
                        <tr>
                            <td style='padding: 10px; border: 1px solid #ddd;'>{item.Product.tenSP}</td>
                            <td style='padding: 10px; border: 1px solid #ddd; text-align: center;'>{item.SoLuong}</td>
                            <td style='padding: 10px; border: 1px solid #ddd; text-align: right;'>{item.DonGia * item.SoLuong:N0} đ</td>
                        </tr>";
                }

                body += $@"
                    </tbody>
                    <tfoot>
                        <tr>
                            <td colspan='2' style='padding: 10px; border: 1px solid #ddd; text-align: right; font-weight: bold;'>TỔNG CỘNG</td>
                            <td style='padding: 10px; border: 1px solid #ddd; text-align: right; font-weight: bold; color: #dc3545;'>{order.TongTien:N0} đ</td>
                        </tr>
                    </tfoot>
                </table>

                <p style='margin-top: 20px;'>
                    Nếu có bất kỳ thắc mắc nào, vui lòng liên hệ hotline: <strong>1900 1234</strong>.<br>
                    Trân trọng,<br>
                    <strong>Đội ngũ Nhà Thuốc</strong>
                </p>
            </div>";

                // 3. Cấu hình gửi mail (SMTP)
                var mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, displayName);
                mail.To.Add(customerEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true; // Quan trọng để hiển thị HTML đẹp

                var smtp = new SmtpClient("smtp.gmail.com", 587); // Dùng Gmail làm ví dụ
                smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                smtp.EnableSsl = true;

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu gửi mail thất bại (nhưng không chặn luồng duyệt đơn)
                System.Diagnostics.Debug.WriteLine("Lỗi gửi mail: " + ex.Message);
            }
        }
        // =========================================================================
        // 2. QUẢN LÝ GIỎ HÀNG (Cart) - Dành cho Nhân viên tạo đơn tại quầy
        // =========================================================================

        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        public List<CartItem> GetCart()
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        private (decimal DonGiaCoSo, double GiaSauKM, int TotalStock) GetProductInfoAndPrice(int maSP)
        {
            var now = DateTime.Now;

            // 1. Lấy Giá Bán Cơ Sở mới nhất
            var latestPrice = db.GiaBan
                .Where(p => p.MaThuoc == maSP && p.NgayApDung <= now)
                .OrderByDescending(p => p.NgayApDung)
                .Select(p => p.GiaBan)
                .FirstOrDefault();

            decimal donGiaCoSo = latestPrice > 0 ? latestPrice : 0;

            // 2. Lấy Tổng Tồn Kho
            var totalStock = db.TonKho
                .Where(tk => tk.MaThuoc == maSP)
                .Sum(tk => (int?)tk.SoLuongTon) ?? 0;

            // 3. TÍNH KHUYẾN MÃI
            var activePromos = (from ct in db.ChiTietKhuyenMai
                                join km in db.KhuyenMai on ct.MaKM equals km.MaKM
                                where ct.maSP == maSP
                                     && km.TrangThai == true
                                     && km.NgayBatDau <= now
                                     && km.NgayKetThuc >= now
                                select new { km.PhanTramKM, km.TienGiam }).ToList();

            decimal totalPercent = activePromos.Sum(x => x.PhanTramKM);
            decimal totalMoney = activePromos.Sum(x => x.TienGiam);

            decimal giaSauKMDecimal = donGiaCoSo * (1 - totalPercent / 100) - totalMoney;
            if (giaSauKMDecimal < 0) giaSauKMDecimal = 0;

            return (donGiaCoSo, (double)giaSauKMDecimal, totalStock);
        }

        public ActionResult AddToCart(int maSP, int soluong)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Product"); // Hoặc trang tìm kiếm SP của Seller
            }

            var (donGiaCoSo, giaSauKM, totalStock) = GetProductInfoAndPrice(maSP);

            if (totalStock <= 0)
            {
                TempData["Error"] = $"Sản phẩm {sp.tenSP} đã hết hàng!";
                return RedirectToAction("Index"); // Quay lại giỏ hàng
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (soluong > totalStock)
            {
                soluong = totalStock;
                TempData["Warning"] = $"Sản phẩm {sp.tenSP} chỉ còn {totalStock} trong kho.";
            }

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.maSP,
                    TenSP = sp.tenSP,
                    Anh = sp.anh,
                    Gia = giaSauKM,
                    SoLuong = soluong
                });
                TempData["Success"] = $"Đã thêm {sp.tenSP}.";
            }
            else
            {
                if (item.SoLuong + soluong > totalStock)
                {
                    item.SoLuong = totalStock;
                    item.Gia = giaSauKM;
                    TempData["Warning"] = $"Số lượng tối đa là {totalStock}.";
                }
                else
                {
                    item.SoLuong += soluong;
                    item.Gia = giaSauKM;
                    TempData["Success"] = $"Đã cập nhật số lượng.";
                }
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult UpdateCartItem(int maSP, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null) return RedirectToAction("Index");

            var (_, giaSauKM, totalStock) = GetProductInfoAndPrice(maSP);

            if (soLuong > totalStock)
            {
                item.SoLuong = totalStock;
                item.Gia = giaSauKM;
                TempData["Warning"] = $"Tồn kho chỉ còn {totalStock}.";
            }
            else
            {
                item.SoLuong = soLuong;
                item.Gia = giaSauKM;
                TempData["Success"] = "Cập nhật thành công.";
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult RemoveFromCart(int maSP)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null) cart.Remove(item);
            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult DeleteAllCart()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }

        // =========================================================================
        // 3. XỬ LÝ TOA THUỐC (OCR)
        // =========================================================================

        public ActionResult UploadPrescription()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadPrescription(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                TempData["Error"] = "Vui lòng chọn file.";
                return RedirectToAction("UploadPrescription");
            }

            // SỬA LỖI: Dùng System.IO.Path
            var ext = System.IO.Path.GetExtension(file.FileName)?.ToLower();
            var allowed = new[] { ".jpg", ".png", ".jpeg", ".docx", ".pdf" };

            if (string.IsNullOrEmpty(ext) || !allowed.Contains(ext))
            {
                TempData["Error"] = "Định dạng file không hỗ trợ.";
                return RedirectToAction("UploadPrescription");
            }

            // SỬA LỖI: Guid + string
            var fileName = Guid.NewGuid().ToString() + ext;
            var uploadPath = Server.MapPath("~/Uploads/ToaThuoc");
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            var path = System.IO.Path.Combine(uploadPath, fileName);
            file.SaveAs(path);

            // Đọc Text
            string textFromToa = "";
            if (new[] { ".jpg", ".png", ".jpeg" }.Contains(ext))
            {
                textFromToa = ReadImageText(path);
            }
            else if (new[] { ".docx", ".pdf" }.Contains(ext))
            {
                textFromToa = ReadDocumentText(path, ext);
            }

            // Xử lý logic tìm thuốc
            using (var dbContext = new AppDbContext())
            {
                var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
                var sanPhams = dbContext.SanPham.Where(x => x.TrangThai == "Đang bán").ToList();

                List<string> foundProducts = new List<string>();
                List<string> outOfStockProducts = new List<string>();

                if (!string.IsNullOrEmpty(textFromToa))
                {
                    foreach (var sp in sanPhams)
                    {
                        if (!string.IsNullOrEmpty(sp.tenSP) &&
                            textFromToa.IndexOf(sp.tenSP, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Kiểm tra kho
                            var totalStock = dbContext.TonKho.Where(tk => tk.MaThuoc == sp.maSP).Sum(tk => (int?)tk.SoLuongTon) ?? 0;

                            if (totalStock <= 0)
                            {
                                outOfStockProducts.Add(sp.tenSP);
                            }
                            else
                            {
                                // Logic AddToCart rút gọn
                                var item = cart.FirstOrDefault(x => x.MaSP == sp.maSP);
                                var (_, giaKM, _) = GetProductInfoAndPrice(sp.maSP);

                                if (item == null)
                                {
                                    cart.Add(new CartItem { MaSP = sp.maSP, TenSP = sp.tenSP, Anh = sp.anh, Gia = giaKM, SoLuong = 1 });
                                }
                                else
                                {
                                    if (item.SoLuong < totalStock) item.SoLuong++;
                                }
                                foundProducts.Add(sp.tenSP);
                            }
                        }
                    }
                }

                Session["Cart"] = cart;

                // Thông báo
                if (foundProducts.Count == 0 && outOfStockProducts.Count == 0)
                {
                    TempData["Error"] = "Không tìm thấy sản phẩm nào từ toa thuốc.";
                }
                else
                {
                    if (foundProducts.Count > 0) TempData["Success"] = $"Đã thêm: {string.Join(", ", foundProducts)}";
                    if (outOfStockProducts.Count > 0) TempData["Warning"] = $"Hết hàng: {string.Join(", ", outOfStockProducts)}";
                }
            }

            return RedirectToAction("Index");
        }

        private string ReadImageText(string imagePath)
        {
            try
            {
                var tessDataPath = Server.MapPath("~/tessdata/tessdata-main");
                using (var engine = new TesseractEngine(tessDataPath, "vie", EngineMode.Default))
                using (var img = Pix.LoadFromFile(imagePath))
                using (var page = engine.Process(img))
                {
                    return page.GetText();
                }
            }
            catch { return ""; }
        }

        private string ReadDocumentText(string path, string extension)
        {
            try
            {
                if (extension == ".pdf")
                {
                    StringBuilder text = new StringBuilder();
                    // SỬA LỖI: Dùng System.IO.FileStream
                    using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                    using (var reader = new PdfReader(stream))
                    {
                        for (int i = 1; i <= reader.NumberOfPages; i++)
                        {
                            text.Append(PdfTextExtractor.GetTextFromPage(reader, i, new LocationTextExtractionStrategy()));
                        }
                    }
                    return text.ToString();
                }
                else if (extension == ".docx")
                {
                    using (var doc = WordprocessingDocument.Open(path, false))
                    {
                        return doc.MainDocumentPart.Document.Body.InnerText;
                    }
                }
            }
            catch { }
            return "";
        }

        // =========================================================================
        // 4. CHECKOUT (GIAO DIỆN TẠO ĐƠN)
        // =========================================================================

        [HttpGet]
        public ActionResult CheckOut()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng rỗng.";
                return RedirectToAction("Index");
            }

            // SỬA ĐỔI QUAN TRỌNG: LẤY DANH SÁCH TỪ BẢNG KHACHHANG (DATA NGHIỆP VỤ)
            // Thay vì lấy từ Identity Users như cũ
            var customers = db.KhachHang
                .Select(c => new
                {
                    MaKH = c.MaKH, // Int ID
                    Info = c.HoTen + " - " + c.SoDienThoai
                })
                .ToList();

            ViewBag.Customers = customers;

            // Truyền Cart vào View
            var model = new CartCheckOutViewModel
            {
                CartItems = cart,
                // MaKH sẽ được bind khi form submit
            };

            return View(model);
        }

        // Lưu ý: Action POST Checkout để xử lý đơn hàng POS thường nằm ở SalesController
        // Nếu bạn muốn xử lý tại đây thì cần thêm Action [HttpPost] CheckOutConfirm tương tự như CartController bên client
    }
}