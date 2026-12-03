using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using QuanLyNhaThuoc.DTO.QuanLyNhaThuoc.Models.DTOs;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.Models.DTOs;
using System;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace QuanLyNhaThuoc.ApiControllers
{
    [RoutePrefix("api/account")]
    public class AccountController : ApiController
    {
        private AppUserManager _userManager;
        private AppDbContext _db = new AppDbContext();
        public AppUserManager UserManager =>
            _userManager ?? Request.GetOwinContext().GetUserManager<AppUserManager>();

        protected override void Dispose(bool disposing)
        {
            if (disposing && _db != null) _db.Dispose();
            base.Dispose(disposing);
        }
        //Helper Methods

        private IHttpActionResult Error(string message)
            => Ok(new { success = false, message });

        private IHttpActionResult Success(string message, object data = null)
            => Ok(new { success = true, message, data });

        private string GenerateToken(AppUser user)
        {
            var identity = new ClaimsIdentity(OAuthDefaults.AuthenticationType);
            identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));

            if (!string.IsNullOrEmpty(user.TenNguoiDung))
                identity.AddClaim(new Claim("FullName", user.TenNguoiDung));

            var props = new AuthenticationProperties
            {
                IssuedUtc = DateTime.UtcNow,
                ExpiresUtc = DateTime.UtcNow.AddDays(14)
            };

            var ticket = new AuthenticationTicket(identity, props);
            return Startup.OAuthOptions.AccessTokenFormat.Protect(ticket);
        }

        // ============================================================
        // 1. 🔹 REGISTER — sạch hoàn toàn, không tạo điểm
        // ============================================================
        [HttpPost]
        [AllowAnonymous]
        [Route("register")]
        public async Task<IHttpActionResult> Register(RegisterDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errs = ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToArray();

                return Error(string.Join("; ", errs));
            }
            var user = new AppUser();
            if (await UserManager.FindByNameAsync(model.Username) != null)
                return Error("Số điện thoại đã được sử dụng");
            using (var transaction = _db.Database.BeginTransaction())
            {
                try
                {
                    user = new AppUser
                    {
                        TenNguoiDung = model.Name_Customer,
                        UserName = model.Username,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        NgayTao = DateTime.Now,
                    };

                    var result = await UserManager.CreateAsync(user, model.Password);
                    if (!result.Succeeded)
                        return Error(string.Join("; ", result.Errors));

                    await UserManager.AddToRoleAsync(user.Id, "Customer");


                    var customer = new Customer
                    {
                        AccountId = user.Id,
                        HoTen = model.Name_Customer,
                        SoDienThoai = model.PhoneNumber,
                        DiaChi = model.Address,
                        GioiTinh = model.Gender,
                        DiemTichLuy = 0,
                        CapDothanhVien = "new",
                        NgaySinh = model.DateOfBirth,
                    };
                    _db.KhachHang.Add(customer);
                    await _db.SaveChangesAsync();

                    // Nếu mọi thứ ok, commit transaction
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    // Nếu có lỗi, rollback transaction
                    transaction.Rollback();
                    return Error("Đăng ký thất bại: " + ex.Message);
                }
            }
            return Success("Đăng ký thành công.", new
            {
                userId =user.Id,
                username = user.UserName
            });
        }

        // ============================================================
        // 2. 🔹 LOGIN — tự phục hồi điểm thưởng
        // ============================================================
        [HttpPost]
        [AllowAnonymous]
        [Route("login")]
        public async Task<IHttpActionResult> Login(LoginDTO model)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ.");

            var user = await UserManager.FindByNameAsync(model.Username);
            if (user == null)
                return Error("Tài khoản không tồn tại.");

            if (!await UserManager.CheckPasswordAsync(user, model.Password))
                return Error("Mật khẩu không đúng.");

            var customer = _db.KhachHang.FirstOrDefault(x => x.AccountId == user.Id);

            string fullname = customer?.HoTen ?? user.TenNguoiDung;
            var token = GenerateToken(user);
            return Success("Đăng nhập thành công", new
                {
                    token,
                    maKH = customer?.MaKH,
                    maTK = user.Id,
                    hoten = fullname,
                    soDienThoai = customer?.SoDienThoai ?? user.PhoneNumber,
                    diaChi = customer?.DiaChi,
                    diemTichLuy = customer?.DiemTichLuy ?? 0,
                    capDo = customer?.CapDothanhVien,
                    gioiTinh = customer?.GioiTinh,
            }
            );
        }

        // ============================================================
        // 3. 🔹 UPDATE PROFILE
        // ============================================================
        [HttpPost]
        [Authorize]
        [Route("update-profile")]
        public async Task<IHttpActionResult> UpdateProfile(UpdateProfileDTO model)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ");

            var userId = User.Identity.GetUserId();
            var user = await UserManager.FindByIdAsync(userId);
            if (user == null)
                return Error("Không tìm thấy người dùng.");
            if (user!= null)
            {
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                await UserManager.UpdateAsync(user);
            }

            var customer = _db.KhachHang.FirstOrDefault(x => x.AccountId == userId);
            if (customer != null)
            {
                customer.HoTen = model.Name_Customer;
                customer.DiaChi = model.Address;
                customer.SoDienThoai = model.PhoneNumber;
                customer.GioiTinh = model.Gender;
                customer.NgaySinh = model.DateOfBirth;

                await _db.SaveChangesAsync();
                return Success("Cập nhật hồ sơ thành công.");
            }

            if (!string.IsNullOrEmpty(model.Email))
                user.Email = model.Email;

            var result = await UserManager.UpdateAsync(user);
            if (!result.Succeeded)
                return Error(string.Join("; ", result.Errors));

            return Success("Cập nhật thông tin thành công.");
        }

        // ============================================================
        // 4. 🔹 CHANGE PASSWORD
        // ============================================================
        [HttpPost]
        [Authorize] // Bắt buộc phải có Token hợp lệ
        [Route("change-password")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordDTO model)
        {
            // 1. Validate Model (Pass cũ, pass mới, confirm pass)
            if (!ModelState.IsValid)
            {
                // Lấy lỗi chi tiết từ ModelState để trả về client dễ debug
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Error(string.Join("; ", errors));
            }

            try
            {
                // 2. Lấy User ID từ Token hiện tại
                var userId = User.Identity.GetUserId();

                if (string.IsNullOrEmpty(userId))
                    return Error("Token không hợp lệ hoặc không tìm thấy danh tính.");

                // 3. (Quan trọng) Kiểm tra User có còn tồn tại trong DB không
                // Đề phòng trường hợp Token còn hạn nhưng User đã bị admin xóa
                var user = await UserManager.FindByIdAsync(userId);
                if (user == null)
                    return Error("Tài khoản không tồn tại.");

                // 4. Thực hiện đổi mật khẩu
                // Identity sẽ tự động mã hóa mật khẩu mới và so sánh mật khẩu cũ
                var result = await UserManager.ChangePasswordAsync(userId, model.OldPassword, model.NewPassword);

                if (!result.Succeeded)
                {
                    // Identity thường trả lỗi tiếng Anh (VD: "Incorrect password").
                    // Bạn có thể xử lý để dịch sang tiếng Việt nếu muốn.
                    var errorMsg = string.Join("; ", result.Errors);

                    if (errorMsg.Contains("Incorrect password"))
                        return Error("Mật khẩu cũ không chính xác.");

                    return Error(errorMsg);
                }

                return Success("Đổi mật khẩu thành công.");
            }
            catch (Exception ex)
            {
                return Error("Lỗi hệ thống: " + ex.Message);
            }
        }

        // ============================================================
        // 5. 🔹 FORGOT PASSWORD
        // ============================================================
        [HttpPost]
        [AllowAnonymous]
        [Route("forgot-password")]
        public async Task<IHttpActionResult> ForgotPassword(ForgotPasswordDTO model)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ.");

            var user = await UserManager.FindByNameAsync(model.Username);
            if (user == null)
                return Error("Không tìm thấy tài khoản.");

            var token = await UserManager.GeneratePasswordResetTokenAsync(user.Id);

            return Success("Token tạo thành công.", new
            {
                resetToken = token,
                userId = user.Id
            });
        }

        // ============================================================
        // 6. 🔹 RESET PASSWORD
        // ============================================================
        [HttpPost]
        [AllowAnonymous]
        [Route("reset-password")]
        public async Task<IHttpActionResult> ResetPassword(ResetPasswordDTO model)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ");

            var user = await UserManager.FindByNameAsync(model.Username);
            if (user == null)
                return Error("Người dùng không tồn tại.");

            var result = await UserManager.ResetPasswordAsync(user.Id, model.Token, model.NewPassword);
            if (!result.Succeeded)
                return Error(string.Join("; ", result.Errors));

            return Success("Mật khẩu đã được đặt lại.");
        }
    }
}
