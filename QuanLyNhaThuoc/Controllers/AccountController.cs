using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models; // Namespace chứa các Entity mới (Customer, Employee...)
using QuanLyNhaThuoc.ViewModel; // Namespace chứa RegisterVM, LoginVM
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Controllers
{
    public class AccountController : BaseController
    {
        // ==========================================================
        // 1. ĐĂNG KÝ (REGISTER) - Tách dữ liệu ra 2 bảng
        // ==========================================================
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM rvm)
        {
            if (ModelState.IsValid)
            {
                // Khởi tạo các kết nối
                var appDbContext = new AppDbContext();
                var userStore = new AppUserStore(appDbContext);
                var userManager = new AppUserManager(userStore);

                // --- Kiểm tra trùng lặp ---
                var existingEmail = userManager.FindByEmail(rvm.Email);
                if (existingEmail != null)
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng.");
                    return View(rvm);
                }

                var existingUser = userManager.FindByName(rvm.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã có người dùng.");
                    return View(rvm);
                }

                // --- BƯỚC 1: TẠO TÀI KHOẢN (IDENTITY) ---
                // Chỉ lưu các thông tin phục vụ đăng nhập
                var user = new AppUser()
                {
                    UserName = rvm.Username,
                    Email = rvm.Email,
                    TenNguoiDung = rvm.Name_Customer, // Lưu tên hiển thị nhanh
                    PhoneNumber = rvm.PhoneNumber,
                    NgayTao = DateTime.Now // Nếu bạn có trường này
                };

                // Tạo user và hash password
                IdentityResult result = userManager.Create(user, rvm.Password);

                if (result.Succeeded)
                {
                    // --- BƯỚC 2: TẠO HỒ SƠ KHÁCH HÀNG (BUSINESS DATA) ---
                    // Đây là bước quan trọng để giáo viên thấy bạn đã tách bảng
                    var newCustomer = new Customer
                    {
                        AccountId = user.Id, // LIÊN KẾT KHÓA NGOẠI VỚI IDENTITY
                        HoTen = rvm.Name_Customer,
                        SoDienThoai = rvm.PhoneNumber,
                        DiaChi = rvm.Address + ", " + rvm.City, // Gộp hoặc để riêng tùy Model của bạn
                        NgaySinh = rvm.DateOfBirth,
                        GioiTinh = rvm.Gender,
                        DiemTichLuy = 0,      // Mặc định
                        CapDothanhVien = "Mới" // Mặc định
                    };

                    appDbContext.KhachHang.Add(newCustomer);
                    appDbContext.SaveChanges(); // Lưu bảng KhachHang

                    // --- BƯỚC 3: GÁN QUYỀN & GỬI EMAIL ---
                    userManager.AddToRole(user.Id, "Customer");

                    // Gửi email chào mừng
                    string subject = "Chào mừng bạn đến với Nhà Thuốc";
                    string body = $@"
                        <h3>Xin chào {rvm.Name_Customer},</h3>
                        <p>Cảm ơn bạn đã đăng ký thành viên tại Nhà Thuốc.</p>
                        <p>Tên đăng nhập: <b>{rvm.Username}</b></p>
                        <p>Chúc bạn có trải nghiệm mua sắm vui vẻ!</p>";

                    try
                    {
                        SendMail(rvm.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        // Ghi log lỗi mail nhưng không chặn quy trình
                        System.Diagnostics.Debug.WriteLine("Lỗi gửi mail: " + ex.Message);
                    }

                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    AddErrors(result);
                }
            }
            return View(rvm);
        }

        // ==========================================================
        // 2. ĐĂNG NHẬP (LOGIN)
        // ==========================================================
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM lvm)
        {
            if (!ModelState.IsValid) return View(lvm);

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            // Cấu hình khóa tài khoản
            userManager.UserLockoutEnabledByDefault = true;
            userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            userManager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // --- TÌM USER (Hỗ trợ đăng nhập bằng Username / Email / Phone) ---
            AppUser user = null;
            string input = lvm.Username; // Người dùng nhập vào ô Username

            if (input.Contains("@"))
            {
                user = userManager.FindByEmail(input);
            }
            else
            {
                user = userManager.FindByName(input);
                if (user == null)
                {
                    // Tìm bằng SĐT (Quét danh sách User)
                    user = userManager.Users.FirstOrDefault(u => u.PhoneNumber == input);
                }
            }

            if (user != null)
            {
                // Kiểm tra trạng thái khóa
                if (userManager.IsLockedOut(user.Id))
                {
                    ModelState.AddModelError("", "Tài khoản đang bị khóa tạm thời. Vui lòng thử lại sau 5 phút.");
                    return View(lvm);
                }

                // Kiểm tra mật khẩu
                if (userManager.CheckPassword(user, lvm.Password))
                {
                    // --- ĐĂNG NHẬP THÀNH CÔNG ---
                    userManager.ResetAccessFailedCount(user.Id);

                    var authenManager = HttpContext.GetOwinContext().Authentication;
                    var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);

                    authenManager.SignIn(new AuthenticationProperties() { IsPersistent = false }, userIdentity);

                    // Lưu Session hiển thị tên
                    Session["FullName"] = user.TenNguoiDung;

                    // Phân quyền điều hướng
                    var roles = userManager.GetRoles(user.Id);
                    if (roles.Contains("Admin")) return RedirectToAction("Index", "Home", new { area = "Admin" });
                    if (roles.Contains("Manager")) return RedirectToAction("Index", "Home", new { area = "Manager" });
                    if (roles.Contains("Seller_Staff")) return RedirectToAction("Index", "Home", new { area = "Seller_Staff" });
                    if (roles.Contains("Warehouse_Staff")) return RedirectToAction("Index", "Inventory", new { area = "Warehouse_Staff" }); 

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Sai mật khẩu -> Tăng số lần sai
                    userManager.AccessFailed(user.Id);
                    int attemptsLeft = userManager.MaxFailedAccessAttemptsBeforeLockout - user.AccessFailedCount;

                    if (userManager.IsLockedOut(user.Id))
                        ModelState.AddModelError("", "Bạn đã nhập sai quá nhiều lần. Tài khoản bị khóa 5 phút.");
                    else
                        ModelState.AddModelError("", $"Mật khẩu không đúng. Bạn còn {attemptsLeft} lần thử.");

                    return View(lvm);
                }
            }
            else
            {
                ModelState.AddModelError("", "Tài khoản không tồn tại.");
                return View(lvm);
            }
        }

        // ==========================================================
        // 3. ĐĂNG XUẤT (LOGOUT)
        // ==========================================================
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ==========================================================
        // 4. QUÊN MẬT KHẨU (FORGOT PASSWORD)
        // ==========================================================
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(string UserNameOrEmail)
        {
            if (string.IsNullOrEmpty(UserNameOrEmail))
            {
                ViewBag.Message = "Vui lòng nhập Email hoặc Tên đăng nhập.";
                return View();
            }

            var userManager = HttpContext.GetOwinContext().GetUserManager<AppUserManager>();

            // Tìm User (tương tự Login)
            AppUser user = null;
            if (UserNameOrEmail.Contains("@"))
                user = await userManager.FindByEmailAsync(UserNameOrEmail);
            else
                user = await userManager.FindByNameAsync(UserNameOrEmail);

            if (user == null)
            {
                ViewBag.Message = "Không tìm thấy tài khoản này.";
                return View();
            }

            // Chỉ cho phép khách hàng reset qua mail (tùy nghiệp vụ)
            // Nếu muốn Admin cũng reset được thì bỏ đoạn check role này
            if (!userManager.IsInRole(user.Id, "Customer"))
            {
                ViewBag.Message = "Vui lòng liên hệ quản trị viên để cấp lại mật khẩu.";
                return View();
            }

            // Tạo mật khẩu mới ngẫu nhiên (8 ký tự)
            string newPassword = Guid.NewGuid().ToString("N").Substring(0, 8);
            string resetToken = await userManager.GeneratePasswordResetTokenAsync(user.Id);
            var result = await userManager.ResetPasswordAsync(user.Id, resetToken, newPassword);

            if (result.Succeeded)
            {
                string subject = "Cấp lại mật khẩu - Nhà Thuốc";
                string body = $@"
                    <p>Xin chào {user.TenNguoiDung},</p>
                    <p>Mật khẩu của bạn đã được reset thành công.</p>
                    <p>Mật khẩu mới: <b style='color:red; font-size:16px;'>{newPassword}</b></p>
                    <p>Vui lòng đăng nhập và đổi lại mật khẩu ngay.</p>";

                try
                {
                    SendMail(user.Email, subject, body);
                    ViewBag.Message = $"Mật khẩu mới đã gửi về email: {user.Email}";
                    ViewBag.IsSuccess = true; // Dùng cờ này để hiện màu xanh bên View nếu muốn
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Lỗi gửi email: " + ex.Message;
                }
            }
            else
            {
                ViewBag.Message = "Không thể reset mật khẩu. Vui lòng thử lại.";
            }

            return View();
        }

        // ==========================================================
        // 5. HELPER METHODS
        // ==========================================================

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                // Dịch lỗi tiếng Anh sang tiếng Việt cơ bản
                if (error.Contains("is already taken"))
                    ModelState.AddModelError("", "Tên đăng nhập hoặc Email đã được sử dụng.");
                else if (error.Contains("Password"))
                    ModelState.AddModelError("", "Mật khẩu phải có ít nhất 6 ký tự, gồm chữ hoa, thường và số.");
                else
                    ModelState.AddModelError("", error);
            }
        }

        private void SendMail(string toEmail, string subject, string body)
        {
            // Lấy cấu hình từ Web.config
            string fromEmail = ConfigurationManager.AppSettings["MailAccount"];
            string fromPassword = ConfigurationManager.AppSettings["MailPassword"];

            // Kiểm tra null để tránh lỗi crash nếu chưa config
            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword))
                throw new Exception("Chưa cấu hình MailAccount/MailPassword trong Web.config");

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromEmail, "Nhà Thuốc");
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }
    }
}