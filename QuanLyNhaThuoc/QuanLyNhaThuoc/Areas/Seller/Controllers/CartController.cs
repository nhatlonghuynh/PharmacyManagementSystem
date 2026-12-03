using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Tesseract;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    [Authorize(Roles = "Seller")]
    public class CartController : Controller
    {
        // GET: Seller/Cart
        AppDbContext db = new AppDbContext();
        
        public ActionResult OrderIndex()
        {
            List<Order> orders = db.HoaDon.Where(m => m.TrangThai == "Chờ xử lý").ToList();
            return View(orders);
        }
        public ActionResult OrderApproval(int id)
        {
            var order = db.HoaDon.Find(id);
            if (order == null)
                return HttpNotFound();


            order.TrangThai = "Đơn hàng của bạn đã được duyệt! Vui lòng chờ vận chuyển";
            db.SaveChanges();

            return RedirectToAction("OrderIndex");
        }
        public ActionResult OrderReject(int id)
        {
            var order = db.HoaDon.Find(id);
            if (order == null)
                return HttpNotFound();
            return View(order);
        }

        [HttpPost]
        public ActionResult OrderReject(int id, string GhiChu)
        {
            var order = db.HoaDon.Find(id);
            if (order == null)
                return HttpNotFound();

            order.TrangThai = "Đơn hàng đã bị từ chối.";
            order.GhiChu = GhiChu; 
            db.SaveChanges();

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

            foreach (var id in selectedOrders)
            {
                var order = db.HoaDon.Find(id);
                if (order != null && actionType == "confirm")
                {
                    order.TrangThai = "Đơn hàng của bạn đã được duyệt! Vui lòng chờ vận chuyển";
                }
            }

            db.SaveChanges();

            TempData["Success"] = $"Đã duyệt {selectedOrders.Length} đơn hàng thành công!";
            return RedirectToAction("OrderIndex");
        }

        // GET: Hiển thị form nhập lý do hủy hàng loạt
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

        // POST: Xử lý hủy hàng loạt sau khi nhập lý do
        [HttpPost]
        public ActionResult BulkRejectConfirm(int[] selectedOrders, string reason)
        {
            if (selectedOrders == null || selectedOrders.Length == 0)
            {
                TempData["Error"] = "Không có đơn hàng nào được chọn!";
                return RedirectToAction("OrderIndex");
            }

            foreach (var id in selectedOrders)
            {
                var order = db.HoaDon.Find(id);
                if (order != null)
                {
                    order.TrangThai = "Đơn hàng đã bị từ chối.";
                    order.GhiChu = reason;
                }
            }

            db.SaveChanges();
            TempData["Success"] = $"Đã hủy {selectedOrders.Length} đơn hàng thành công!";
            return RedirectToAction("OrderIndex");
        }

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

        private (decimal DonGiaCoSo, int TotalStock, DateTime? NearExpiry) GetProductPricingAndInventory(int maSP, AppDbContext db)
        {
            var now = DateTime.Now;

            // 1. Lấy Giá Bán Cơ Sở mới nhất (từ bảng Price)
            var latestPrice = db.GiaBan
                .Where(p => p.MaThuoc == maSP && p.NgayApDung <= now)
                .OrderByDescending(p => p.NgayApDung)
                .Select(p => p.GiaBan)
                .FirstOrDefault();

            // 2. Lấy Tổng Tồn Kho (từ bảng Inventory)
            var totalStock = db.TonKho
                .Where(tk => tk.MaThuoc == maSP)
                .Sum(tk => (int?)tk.SoLuongTon) ?? 0;

            // 3. Lấy HSD Cận Nhất (từ bảng Inventory)
            var nearExpiry = db.TonKho
                .Where(tk => tk.MaThuoc == maSP && tk.SoLuongTon > 0)
                .OrderBy(tk => tk.HanSD)
                .Select(tk => tk.HanSD)
                .FirstOrDefault();

            return (latestPrice, totalStock, nearExpiry);
        }

        [Authorize]
        public ActionResult AddToCart(int maSP, int soluong)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Product");
            }

            var now = DateTime.Now;

            // LẤY DỮ LIỆU TỪ BẢNG MỚI
            var (donGiaCoSo, totalStock, nearExpiry) = GetProductPricingAndInventory(maSP, db);

            // --- Tính Khuyến Mãi ---
            var activePromotions = db.KhuyenMai
                .Where(km => km.NgayBatDau <= now && km.NgayKetThuc >= now) // Giả định KhuyenMai là KM chung toàn hệ thống
                .ToList();

            decimal totalDiscount = activePromotions.Sum(km => (decimal?)km.GiaTri) ?? 0;

            // Giảm thêm 20% nếu sắp hết hạn (<= 60 ngày)
            if (nearExpiry.HasValue && (nearExpiry.Value - now).TotalDays <= 60)
            {
                totalDiscount += 20;
            }

            if (totalDiscount > 90) totalDiscount = 90;

            // Giá sau khuyến mãi (Sử dụng donGiaCoSo)
            double giaSauKM = (double)(donGiaCoSo * (1 - totalDiscount / 100));

            // --- Kiểm tra Tồn Kho (Sử dụng totalStock) ---
            if (totalStock <= 0)
            {
                TempData["Error"] = $"Sản phẩm {sp.tenSP} đã hết hàng!";
                return RedirectToAction("Details", "Product", new { id = sp.maSP });
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            // Giới hạn số lượng theo tổng tồn kho
            if (soluong > totalStock)
            {
                soluong = totalStock;
                TempData["Warning"] = $"Sản phẩm {sp.tenSP} chỉ còn {totalStock} trong kho. Đã điều chỉnh số lượng.";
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
                TempData["Success"] = $"Đã thêm {sp.tenSP} vào giỏ hàng ({soluong} sản phẩm).";
            }
            else
            {
                // Kiểm tra tổng số lượng sau khi cộng
                if (item.SoLuong + soluong > totalStock)
                {
                    item.SoLuong = totalStock;
                    item.Gia = giaSauKM; // cập nhật giá
                    TempData["Warning"] = $"Số lượng {sp.tenSP} trong giỏ đã được giới hạn còn {totalStock} (vượt tồn kho).";
                }
                else
                {
                    item.SoLuong += soluong;
                    item.Gia = giaSauKM; // cập nhật giá
                    TempData["Success"] = $"Đã cập nhật {sp.tenSP} trong giỏ hàng (x{item.SoLuong}).";
                }
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult RemoveFromCart(int maSP)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null)
                cart.Remove(item);

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult UpdateCartItem(int maSP, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            var sp = db.SanPham.Find(maSP);

            if (item == null || sp == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm trong giỏ hàng!";
                return RedirectToAction("Index");
            }

            var now = DateTime.Now;

            // LẤY DỮ LIỆU TỪ BẢNG MỚI
            var (donGiaCoSo, totalStock, nearExpiry) = GetProductPricingAndInventory(maSP, db);

            // --- Tính Khuyến Mãi ---
            var activePromotions = db.KhuyenMai
                .Where(km => km.TrangThai == true && km.NgayBatDau <= now && km.NgayKetThuc >= now)
                .ToList();

            decimal totalDiscount = activePromotions.Sum(km => (decimal?)km.GiaTri) ?? 0;

            // Giảm thêm 20% nếu sắp hết hạn
            if (nearExpiry.HasValue && (nearExpiry.Value - now).TotalDays <= 60)
                totalDiscount += 20;

            if (totalDiscount > 90) totalDiscount = 90;

            // Giá sau KM
            double giaSauKM = (double)(donGiaCoSo * (1 - totalDiscount / 100));

            // Giới hạn số lượng theo totalStock
            if (soLuong > totalStock)
            {
                item.SoLuong = totalStock;
                item.Gia = giaSauKM;
                TempData["Warning"] = $"Số lượng vượt quá tồn kho! Chỉ còn {totalStock} sản phẩm.";
            }
            else
            {
                item.SoLuong = soLuong;
                item.Gia = giaSauKM;
                TempData["Success"] = $"Cập nhật số lượng {sp.tenSP} thành công.";
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult DeleteAllCart()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }

        public ActionResult UploadPrescription()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadPrescription(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                TempData["Error"] = "Vui lòng chọn file toa thuốc.";
                return RedirectToAction("UploadPrescription", "Cart", new {area = "Seller"});
            }

            // Thêm .docx và .pdf vào danh sách cho phép
            var allowedExtensions = new[] { ".jpg", ".png", ".jpeg", ".docx", ".pdf" };
            var ext = System.IO.Path.GetExtension(file.FileName)?.ToLower();

            if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
            {
                TempData["Error"] = "Chỉ chấp nhận file ảnh JPG, PNG, hoặc tài liệu Word (.docx), PDF.";
                return RedirectToAction("UploadPrescription", "Cart", new {area = "Seller"});
            }

            // --- 1. Lưu file tạm ---
            var fileName = Guid.NewGuid() + ext;
            // Đảm bảo thư mục "Uploads/ToaThuoc" tồn tại
            var uploadPath = Server.MapPath("~/Uploads/ToaThuoc");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var path = System.IO.Path.Combine(uploadPath, fileName);
            file.SaveAs(path);

            // --- 2. Đọc text từ file ---
            string textFromToa = "";

            // Xử lý Ảnh (Sử dụng hàm ReadImageText đã có của bạn)
            if (new[] { ".jpg", ".png", ".jpeg" }.Contains(ext))
            {
                // Hàm này giả định đã có. Nếu chưa, bạn cần tích hợp thư viện OCR (ví dụ: Tesseract).
                textFromToa = ReadImageText(path);
            }
            // Xử lý Văn bản (Word/PDF)
            else if (new[] { ".docx", ".pdf" }.Contains(ext))
            {
                textFromToa = ReadDocumentText(path, ext);
            }

            // --- 3. Tìm thuốc trong cơ sở dữ liệu và thêm vào giỏ ---
            // Khởi tạo DbContext bên trong using scope nếu có thể
            using (AppDbContext db = new AppDbContext())
            {
                var sanPhams = db.SanPham.ToList();

                // Xử lý văn bản trích xuất được để tìm tên sản phẩm
                if (!string.IsNullOrEmpty(textFromToa))
                {
                    foreach (var sp in sanPhams)
                    {
                        if (!string.IsNullOrEmpty(sp.tenSP) &&
                            textFromToa.IndexOf(sp.tenSP, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Hàm AddToCart() cần được định nghĩa trong Controller này
                            AddToCart(sp.maSP, 1);
                        }
                    }
                }
            }


            TempData["Success"] = "Đã thêm các sản phẩm từ toa thuốc vào giỏ hàng!";
            return RedirectToAction("Index", "Cart", new {area = "Seller"});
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
            catch (Exception ex)
            {
                // Log nếu muốn
                return "";
            }
        }

        private string ReadDocumentText(string path, string extension)
        {
            string text = "";

            // --- A. Xử lý PDF (.pdf) ---
            if (extension.ToLower() == ".pdf")
            {
                try
                {
                    StringBuilder pdfText = new StringBuilder();

                    // Dùng FileStream và using để đảm bảo file được mở/đóng an toàn
                    using (System.IO.FileStream fileStream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                    {
                        using (PdfReader reader = new PdfReader(fileStream))
                        {
                            for (int i = 1; i <= reader.NumberOfPages; i++)
                            {
                                // SỬA ĐỔI: Chuyển sang LocationTextExtractionStrategy
                                pdfText.Append(PdfTextExtractor.GetTextFromPage(reader, i, new LocationTextExtractionStrategy()));
                                pdfText.Append(" ");
                            }
                        }
                    }

                    text = pdfText.ToString();
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi, thông báo lỗi cụ thể để kiểm tra
                    System.Diagnostics.Debug.WriteLine($"Lỗi đọc PDF iTextSharp: {ex.Message}");
                    text = "";
                }
            }

            // --- B. Xử lý Word (.docx) ---
            else if (extension.ToLower() == ".docx")
            {
                try
                {
                    // Mở tài liệu Word chỉ để đọc (false)
                    using (WordprocessingDocument wordDocument = WordprocessingDocument.Open(path, false))
                    {
                        // Trích xuất toàn bộ văn bản từ Main Document Part
                        text = wordDocument.MainDocumentPart.Document.Body.InnerText;
                    }
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi đọc DOCX nếu cần
                    System.Diagnostics.Debug.WriteLine($"Lỗi đọc DOCX: {ex.Message}");
                    text = "";
                }
            }

            // Thường dọn dẹp thêm các ký tự thừa
            return text.Trim();
        }

        [HttpGet]
        public ActionResult CheckOut()
        {
            // Lấy giỏ hàng từ Session
            var cart = GetCart();
            

            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng rỗng, vui lòng thêm sản phẩm.";
                return RedirectToAction("Index");
            }

            // --- BỔ SUNG: Lọc Khách hàng theo Role "Customer" ---
            var roleIds = db.Roles
                                .Where(r => r.Name == "Customer").FirstOrDefault();

            if (roleIds != null)
            {
                var customerRoleId = roleIds.Id;

                var customerUsers = db.Users
                    .Where(u => u.Roles.Any(r => r.RoleId == customerRoleId))
                    .ToList();

                // 2. Select thông tin cần thiết: Id (MaKH) và Tên hiển thị
                // Thay u.UserName bằng u.Name nếu bạn có trường Tên riêng
                ViewBag.Customers = customerUsers
                    .Select(u => new
                    {
                        Id = u.Id,
                        Name = u.Name
                    })
                    .OrderBy(u => u.Name)
                    .ToList();
            }
            else
            {
                ViewBag.Customers = new List<object>();
            }
            // --- KẾT THÚC BỔ SUNG ---


            // Khởi tạo ViewModel
            var model = new CartCheckOutViewModel
            {
                CartItems = cart
            };

            return View(model);
        }
    }
}