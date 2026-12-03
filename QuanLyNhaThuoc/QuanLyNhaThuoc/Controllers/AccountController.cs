using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security.DataProtection;

namespace QuanLyNhaThuoc.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(RegisterVM rvm)
        {
            if (ModelState.IsValid)
            {
                var appDbContext = new AppDbContext();
                var userStore = new AppUserStore(appDbContext);
                var userManager = new AppUserManager(userStore);

                var existingEmailUser = userManager.FindByEmail(rvm.Email);
                if (existingEmailUser != null)
                {
                    ModelState.AddModelError("", "Địa chỉ email này đã được đăng ký. Vui lòng sử dụng email khác.");
                    return View(rvm);
                }

                // 2. Kiểm tra Tên đăng nhập trùng lặp (Tùy chọn, vì Create() thường tự kiểm tra)
                var existingUserNameUser = userManager.FindByName(rvm.Username);
                if (existingUserNameUser != null)
                {
                    ModelState.AddModelError("", $"Tên đăng nhập '{rvm.Username}' đã được sử dụng. Vui lòng chọn tên khác.");
                    return View(rvm);
                }

                var pwdHash = Crypto.HashPassword(rvm.Password);
                var user = new AppUser()
                {
                    Name = rvm.Name_Customer,
                    Email = rvm.Email,
                    UserName = rvm.Username,
                    PasswordHash = pwdHash,
                    City = rvm.City,
                    Birthday = rvm.DateOfBirth,
                    Address = rvm.Address,
                    PhoneNumber = rvm.PhoneNumber,
                    Gender = rvm.Gender
                };
                IdentityResult identityResult = userManager.Create(user);
                if (identityResult.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Customer");
                    string subject = "Chào mừng bạn đến với Nhà Thuốc HUIT";
                    string body = $@"
                        <p>Chào mừng khách hàng **{rvm.Name_Customer}** đã đến với Nhà Thuốc HUIT,</p>
                        <p>Chúc bạn có thời gian mua sắm thật vui vẻ!</p>
                        <p>Xin cảm ơn!</p>
                    ";

                    // Hàm SendMail phải được định nghĩa trong cùng class hoặc là một phương thức public/static
                    // có thể truy cập được.
                    try
                    {
                        // Giả sử hàm SendMail nằm trong cùng Controller
                        SendMail(rvm.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        // Ghi log lỗi gửi mail (nếu có) nhưng vẫn tiếp tục chuyển hướng
                        System.Diagnostics.Debug.WriteLine($"Lỗi gửi email: {ex.Message}");
                    }
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    // **Xử lý lỗi trùng lặp (Identity Errors)**
                    foreach (var error in identityResult.Errors)
                    {
                        string vietnameseError = error; // Mặc định giữ nguyên lỗi

                        // Dịch lỗi Tên đăng nhập đã tồn tại
                        if (error.Contains("is already taken"))
                        {
                            // Lấy ra tên đăng nhập từ chuỗi lỗi (ví dụ: "Name phanbinhminh04 is already taken.")
                            int nameEndIndex = error.IndexOf(" is already taken");
                            if (nameEndIndex > 0)
                            {
                                string username = error.Substring(5, nameEndIndex - 5).Trim(); // Cắt bỏ "Name " và phần còn lại
                                vietnameseError = $"Tên đăng nhập '{username}' đã được sử dụng. Vui lòng chọn tên khác.";
                            }
                            else
                            {
                                vietnameseError = "Tên đăng nhập đã được sử dụng. Vui lòng chọn tên khác.";
                            }
                        }
                        // Thêm các lỗi khác nếu cần (ví dụ: lỗi trùng Email)
                        else if (error.Contains("is already registered"))
                        {
                            vietnameseError = "Địa chỉ email này đã được đăng ký. Vui lòng sử dụng địa chỉ email khác.";
                        }

                        // Thêm lỗi đã dịch hoặc lỗi gốc vào ModelState
                        ModelState.AddModelError("", vietnameseError);
                    }
                    return View(rvm); // Trả lại View với dữ liệu đã nhập và thông báo lỗi
                }
            }
            else
            {
                ModelState.AddModelError("New Error", "Dữ liệu không hợp lệ");
                return View();
            }

        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginVM lvm)
        {
            // 1. Khởi tạo các Manager
            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            // 2. CẤU HÌNH LUẬT KHÓA (Áp dụng cho phiên làm việc này)
            userManager.UserLockoutEnabledByDefault = true;
            userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(1); // Khóa 1 phút
            userManager.MaxFailedAccessAttemptsBeforeLockout = 5; // Sai 5 lần là khóa

            if (!ModelState.IsValid)
            {
                return View(lvm);
            }

            // 3. Tìm user theo Username
            var user = userManager.FindByName(lvm.Username);

            if (user != null)
            {
                // === [QUAN TRỌNG] BƯỚC SỬA LỖI USER CŨ ===
                // Nếu tài khoản này chưa được bật tính năng khóa, ta BẮT BUỘC bật nó lên ngay tại đây.
                if (!user.LockoutEnabled)
                {
                    userManager.SetLockoutEnabled(user.Id, true);
                    user = userManager.FindById(user.Id); // Cập nhật lại biến user
                }
                // ==========================================

                // 4. KIỂM TRA TRẠNG THÁI KHÓA TRƯỚC
                if (userManager.IsLockedOut(user.Id))
                {
                    ModelState.AddModelError("", "Tài khoản đã bị KHÓA tạm thời (1 phút) do nhập sai nhiều lần. Vui lòng thử lại sau.");
                    return View(lvm);
                }

                // 5. KIỂM TRA MẬT KHẨU
                if (userManager.CheckPassword(user, lvm.Password))
                {
                    // === ĐĂNG NHẬP THÀNH CÔNG ===

                    // A. Reset số lần nhập sai về 0 (Rất quan trọng)
                    userManager.ResetAccessFailedCount(user.Id);

                    // B. Thực hiện đăng nhập (Tạo Cookie)
                    var authenManager = HttpContext.GetOwinContext().Authentication;
                    var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                    authenManager.SignIn(new AuthenticationProperties(), userIdentity);

                    // C. Điều hướng theo Role
                    var roles = userManager.GetRoles(user.Id);
                    Session["FullName"] = user.Name;

                    if (roles.Contains("Admin"))
                    {
                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }
                    else if (roles.Contains("Manager"))
                    {
                        return RedirectToAction("Index", "Home", new { area = "Manager" });
                    }
                    else if (roles.Contains("Seller"))
                    {
                        return RedirectToAction("Index", "Home", new { area = "Seller" });
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    // === MẬT KHẨU SAI ===

                    // A. Tăng biến đếm số lần sai lên 1
                    // (Nếu đếm đủ 5 lần, Identity sẽ tự động set ngày khóa cho user này)
                    userManager.AccessFailed(user.Id);

                    // B. Kiểm tra lại ngay lập tức xem vừa rồi có bị khóa luôn chưa
                    if (userManager.IsLockedOut(user.Id))
                    {
                        ModelState.AddModelError("", "Tài khoản vừa bị KHÓA (1 phút) do nhập sai quá 5 lần.");
                    }
                    else
                    {
                        // C. Nếu chưa bị khóa, tính số lần còn lại để báo cho người dùng sợ
                        int soLanConLai = userManager.MaxFailedAccessAttemptsBeforeLockout - user.AccessFailedCount;
                        ModelState.AddModelError("myError", $"Mật khẩu không đúng! Bạn còn {soLanConLai} lần thử trước khi bị khóa 1 phút.");
                    }

                    return View(lvm);
                }
            }
            else
            {
                // Không tìm thấy username
                ModelState.AddModelError("myError", "Tài khoản không tồn tại!");
                return View(lvm);
            }
        }

        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            Session.Clear();
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ForgotPassword(string UserName)
        {
            if (string.IsNullOrEmpty(UserName))
            {
                ViewBag.Message = "Vui lòng nhập tên đăng nhập!";
                return View();
            }

            // Lấy UserManager qua OWIN context
            var userManager = HttpContext.GetOwinContext().GetUserManager<AppUserManager>();

            // Tìm user theo username
            var user = await userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                ViewBag.Message = "Không tìm thấy tài khoản có tên đăng nhập này!";
                return View();
            }

            // Kiểm tra role có phải Customer không
            var roles = await userManager.GetRolesAsync(user.Id);
            if (!roles.Contains("Customer"))
            {
                ViewBag.Message = "Chức năng này chỉ áp dụng cho tài khoản khách hàng.";
                return View();
            }

            // Tạo mật khẩu mới ngẫu nhiên (8 ký tự)
            string newPassword = Guid.NewGuid().ToString("N").Substring(0, 8);

            // Generate token và reset password
            string resetToken = await userManager.GeneratePasswordResetTokenAsync(user.Id);
            var result = await userManager.ResetPasswordAsync(user.Id, resetToken, newPassword);

            if (result.Succeeded)
            {
                try
                {
                    SendMail(user.Email, "Khôi phục mật khẩu - Nhà Thuốc HUIT",
                        $@"Xin chào <b>{user.UserName}</b>,<br><br>
                Hệ thống đã đặt lại mật khẩu cho bạn.<br>
                Mật khẩu mới là: <b style='color:red'>{newPassword}</b><br><br>
                Vui lòng đăng nhập và đổi lại mật khẩu sau khi vào hệ thống.<br><br>
                Trân trọng,<br>Nhà Thuốc HUIT.");
                    ViewBag.Message = $"Mật khẩu mới đã được gửi đến email: <b>{user.Email}</b>";
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Lỗi khi gửi email: " + ex.Message;
                }
            }
            else
            {
                ViewBag.Message = "Không thể đặt lại mật khẩu. Hãy thử lại!";
            }

            return View();
        }

        private void SendMail(string toEmail, string subject, string body)
        {
            string fromEmail = ConfigurationManager.AppSettings["MailAccount"];
            string fromPassword = ConfigurationManager.AppSettings["MailPassword"];

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromEmail, "Nhà Thuốc HUIT");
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