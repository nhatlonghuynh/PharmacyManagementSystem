using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Seller_Staff.Controllers
{
    [Authorize(Roles = "Seller_Staff")]
    public class AccountController : Controller
    {
        // GET: Seller/Account/CreateCustomer
        [HttpGet]
        public ActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCustomer(RegisterVM rvm)
        {
            if (ModelState.IsValid)
            {
                var appDbContext = new AppDbContext();
                var userStore = new UserStore<AppUser>(appDbContext);
                var userManager = new AppUserManager(userStore);

                // --- 1. Kiểm tra trùng lặp ---
                var existingEmailUser = userManager.FindByEmail(rvm.Email);
                if (existingEmailUser != null)
                {
                    ModelState.AddModelError("", "Email này đã được sử dụng.");
                    return View(rvm);
                }

                var existingUserNameUser = userManager.FindByName(rvm.Username);
                if (existingUserNameUser != null)
                {
                    ModelState.AddModelError("", "Tên đăng nhập đã tồn tại.");
                    return View(rvm);
                }

                // --- 2. TẠO TÀI KHOẢN (IDENTITY) ---
                // Lưu mật khẩu gốc để gửi mail
                string plainPassword = rvm.Password;

                var user = new AppUser()
                {
                    UserName = rvm.Username,
                    Email = rvm.Email,
                    TenNguoiDung = rvm.Name_Customer, // Tên hiển thị
                    PhoneNumber = rvm.PhoneNumber
                };

                // Tạo user (Identity tự động Hash password)
                IdentityResult identityResult = userManager.Create(user, plainPassword);

                if (identityResult.Succeeded)
                {
                    // Gán quyền Customer
                    userManager.AddToRole(user.Id, "Customer");

                    // --- 3. TẠO HỒ SƠ KHÁCH HÀNG (CUSTOMER) ---
                    var newCustomer = new Customer
                    {
                        AccountId = user.Id, // LIÊN KẾT KHÓA NGOẠI
                        HoTen = rvm.Name_Customer,
                        SoDienThoai = rvm.PhoneNumber,
                        DiaChi = rvm.Address + (string.IsNullOrEmpty(rvm.City) ? "" : ", " + rvm.City),
                        NgaySinh = rvm.DateOfBirth,
                        GioiTinh = rvm.Gender,
                        DiemTichLuy = 0,
                        CapDothanhVien = "Mới"
                    };

                    appDbContext.KhachHang.Add(newCustomer);
                    appDbContext.SaveChanges(); // Lưu vào DB

                    // --- 4. Gửi Email thông báo ---
                    string subject = "Thông tin tài khoản - Nhà Thuốc";
                    string body = $@"
                        <h3>Chào {rvm.Name_Customer},</h3>
                        <p>Tài khoản khách hàng của bạn đã được tạo thành công.</p>
                        <p>Thông tin đăng nhập:</p>
                        <ul>
                            <li><b>Tên đăng nhập:</b> {rvm.Username}</li>
                            <li><b>Mật khẩu:</b> {plainPassword}</li>
                        </ul>
                        <p>Vui lòng đăng nhập và đổi mật khẩu để bảo mật.</p>
                        <p>Cảm ơn bạn đã tin tưởng Nhà Thuốc!</p>
                    ";

                    try
                    {
                        SendMail(rvm.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Lỗi gửi email: {ex.Message}");
                    }

                    TempData["SuccessMessage"] = "Tạo tài khoản khách hàng thành công!";
                    return RedirectToAction("Index", "Home", new { area = "Seller_Staff" });
                }
                else
                {
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                    return View(rvm);
                }
            }

            return View(rvm);
        }

        [Authorize(Roles = "Seller_Staff")]
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home", new { area = "" }); // Về trang chủ chung
        }

        private void SendMail(string toEmail, string subject, string body)
        {
            string fromEmail = ConfigurationManager.AppSettings["MailAccount"];
            string fromPassword = ConfigurationManager.AppSettings["MailPassword"];

            if (string.IsNullOrEmpty(fromEmail)) return; // Tránh lỗi nếu chưa config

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