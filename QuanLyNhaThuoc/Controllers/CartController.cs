using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq; // QUAN TRỌNG: Để dùng .Contains(), .Sum()
using System.Web;
using System.Web.Mvc;
// Các thư viện xử lý file/OCR
using Tesseract;
using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System.Text;
using System.IO; // Để dùng MemoryStream, StreamReader...

namespace QuanLyNhaThuoc.Controllers
{
    [Authorize]
    public class CartController : BaseController
    {
        AppDbContext db = new AppDbContext();

        // GET: Cart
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

        [Authorize]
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

        [HttpGet]
        public ActionResult Payment(int id)
        {
            string userId = User.Identity.GetUserId();
            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == userId);

            // Tìm đơn hàng của khách đó, và phải là đơn "Đã duyệt" thì mới cho thanh toán
            var order = db.HoaDon.FirstOrDefault(o => o.MaHD == id && o.MaKH == customer.MaKH);

            if (order == null) return HttpNotFound();

            // Kiểm tra logic: Chỉ thanh toán khi đã duyệt và chưa thanh toán
            if (order.TrangThai != "Đã duyệt")
            {
                TempData["Error"] = "Đơn hàng chưa được duyệt hoặc đã hoàn thành.";
                return RedirectToAction("History");
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitPayment(int orderId, HttpPostedFileBase imageFile, bool? IsCash)
        {
            var order = db.HoaDon.Find(orderId);
            if (order == null) return HttpNotFound();

            // Cập nhật thông tin thanh toán
            order.TrangThaiThanhToan = (IsCash == true) ? "Thanh toán khi nhận hàng (COD)" : "Đã chuyển khoản (Chờ xác nhận)";

            // Nếu chọn chuyển khoản -> Lưu ảnh bill
            if (IsCash != true && imageFile != null && imageFile.ContentLength > 0)
            {
                var ext = System.IO.Path.GetExtension(imageFile.FileName).ToLower();
                var fileName = $"Bill_{order.MaHD}_{Guid.NewGuid()}{ext}";
                var path = System.IO.Path.Combine(Server.MapPath("~/Images/Bill"), fileName);
                imageFile.SaveAs(path);
                order.AnhChuyenKhoang = fileName;
            }

            // Cập nhật trạng thái đơn hàng sang bước tiếp theo (ví dụ: Đang giao hàng)
            // Hoặc giữ nguyên "Đã duyệt" chờ nhân viên xác nhận tiền về
            order.TrangThai = "Chờ vận chuyển";

            db.SaveChanges();

            TempData["Success"] = "Gửi thông tin thanh toán thành công!";
            return RedirectToAction("History");
        }


        public ActionResult CheckOutConfirm()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            string currentUserId = User.Identity.GetUserId();
            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == currentUserId);

            if (customer == null)
            {
                TempData["Error"] = "Vui lòng cập nhật thông tin cá nhân trước khi đặt hàng.";
                return RedirectToAction("Index", "Profile"); // Giả định có trang Profile
            }

            // 1. TẠO HÓA ĐƠN (Trạng thái: Chờ duyệt)
            var order = new Order
            {
                MaKH = customer.MaKH,
                MaNV = null, // Chưa có nhân viên xử lý
                NgayDat = DateTime.Now,
                TrangThai = "Chờ xử lý", // Quan trọng: Đơn hàng mới tạo phải chờ duyệt
                TongTien = cart.Sum(i => (decimal)(i.Gia * i.SoLuong)),
                TrangThaiThanhToan = "Chưa thanh toán", // Chưa thanh toán ngay
                AnhChuyenKhoang = ""
            };

            db.HoaDon.Add(order);
            db.SaveChanges();

            // 2. LƯU CHI TIẾT
            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    MaHD = order.MaHD,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong,
                    DonGia = (decimal)item.Gia
                };
                db.ChiTietHoaDon.Add(detail);
            }
            db.SaveChanges();

            // 3. DỌN DẸP & THÔNG BÁO
            Session["Cart"] = null;
            TempData["Success"] = "Đặt hàng thành công! Đơn hàng #" + order.MaHD + " đang chờ nhân viên duyệt.";

            // Chuyển hướng đến trang Lịch sử đơn hàng để xem trạng thái
            return RedirectToAction("History");
        }

        [Authorize]
        public ActionResult History()
        {
            string userId = User.Identity.GetUserId();
            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == userId);

            if (customer == null)
            {
                return View(new List<Order>());
            }

            // SỬA LỖI: So sánh Int == Int (o.MaKH là int, customer.MaKH là int)
            var orders = db.HoaDon
                .Where(o => o.MaKH == customer.MaKH)
                .OrderByDescending(o => o.NgayDat)
                .ToList();

            return View(orders);
        }

        [Authorize]
        public ActionResult OrderDetails(int id)
        {
            string userId = User.Identity.GetUserId();
            var customer = db.KhachHang.FirstOrDefault(c => c.AccountId == userId);

            var order = db.HoaDon
                .Include("OrderDetails.Product")
                .FirstOrDefault(o => o.MaHD == id);

            // SỬA LỖI: So sánh Int == Int
            if (order == null || (customer != null && order.MaKH != customer.MaKH))
            {
                return HttpNotFound();
            }

            return View(order);
        }

        public ActionResult Success()
        {
            return View();
        }

        // =============================================================
        // PHẦN XỬ LÝ TOA THUỐC
        // =============================================================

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
            var ext = System.IO.Path.GetExtension(file.FileName).ToLower();
            var allowed = new[] { ".jpg", ".png", ".jpeg", ".docx", ".pdf" };

            if (!allowed.Contains(ext))
            {
                TempData["Error"] = "Định dạng file không hỗ trợ.";
                return RedirectToAction("UploadPrescription");
            }

            // SỬA LỖI: Guid + String phải thêm .ToString()
            var fileName = Guid.NewGuid().ToString() + ext;
            var path = System.IO.Path.Combine(Server.MapPath("~/Uploads/ToaThuoc"), fileName);

            if (!Directory.Exists(Server.MapPath("~/Uploads/ToaThuoc")))
                Directory.CreateDirectory(Server.MapPath("~/Uploads/ToaThuoc"));

            file.SaveAs(path);

            string text = "";
            if (ext == ".pdf") text = ReadDocumentText(path, ".pdf");
            else if (ext == ".docx") text = ReadDocumentText(path, ".docx");
            else text = ReadImageText(path);

            if (!string.IsNullOrWhiteSpace(text))
            {
                var allProducts = db.SanPham.ToList();
                int countFound = 0;
                foreach (var p in allProducts)
                {
                    if (!string.IsNullOrEmpty(p.tenSP) && text.IndexOf(p.tenSP, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        AddToCart(p.maSP, 1);
                        countFound++;
                    }
                }

                if (countFound > 0) TempData["Success"] = $"Đã tìm thấy {countFound} sản phẩm từ toa thuốc.";
                else TempData["Warning"] = "Không tìm thấy tên thuốc nào khớp trong hệ thống.";
            }

            return RedirectToAction("Index");
        }

        private string ReadImageText(string imagePath)
        {
            try
            {
                var tessDataPath = Server.MapPath("~/tessdata/tessdata-main");
                using (var engine = new TesseractEngine(tessDataPath, "vie", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(imagePath))
                    {
                        using (var page = engine.Process(img))
                        {
                            return page.GetText();
                        }
                    }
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
                    // SỬA LỖI: Dùng System.IO.FileStream để tránh Ambiguity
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
    }
}