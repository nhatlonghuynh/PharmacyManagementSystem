using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Seller.Controllers
{
    public class AccountController : Controller
    {
        // GET: Seller/Account
        [Authorize(Roles = "Seller")]
        [HttpGet]
        public ActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_Customer(RegisterVM rvm) 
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

                // **1. Lưu mật khẩu gốc trước khi Hash**
                string plainPassword = rvm.Password;

                var pwdHash = Crypto.HashPassword(rvm.Password);

                // **2. Kiểm tra xem người dùng đã tồn tại chưa (Tùy chọn)**
                // Thêm kiểm tra trùng lặp Email/Username nếu cần thiết, 
                // nhưng tôi sẽ tập trung vào việc gửi mail.

                var user = new AppUser()
                {
                    Name = rvm.Name_Customer,
                    Email = rvm.Email,
                    UserName = rvm.Username,
                    PasswordHash = pwdHash, // Lưu giá trị đã hash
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

                    // **3. Tạo nội dung email và gọi hàm SendMail**
                    string subject = "Chào mừng bạn đến với Nhà Thuốc HUIT - Thông tin tài khoản";
                    string body = $@"
                <p>Chào **{rvm.Name_Customer}**,</p>
                <p>Tài khoản khách hàng của bạn đã được tạo thành công bởi nhân viên Nhà Thuốc HUIT.</p>
                <p>Thông tin đăng nhập của bạn là:</p>
                <ul>
                    <li>**Tên đăng nhập (Username):** **{rvm.Username}**</li>
                    <li>**Mật khẩu (Password):** **{plainPassword}**</li>
                </ul>
                <p>Vui lòng đăng nhập và thay đổi mật khẩu của bạn.</p>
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

                    return RedirectToAction("Index", "Home", new { area = "Seller" });
                }
                else
                {
                    // Xử lý khi tạo user thất bại (ví dụ: username/email đã tồn tại)
                    ModelState.AddModelError("Identity Error", identityResult.Errors.FirstOrDefault());
                    return View(rvm); // Trả lại view với dữ liệu đã nhập
                }
            }
            else
            {
                ModelState.AddModelError("New Error", "Dữ liệu không hợp lệ.");
                return View(rvm); // Trả lại view với dữ liệu đã nhập
            }
        }
        [Authorize(Roles = "Seller")]
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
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