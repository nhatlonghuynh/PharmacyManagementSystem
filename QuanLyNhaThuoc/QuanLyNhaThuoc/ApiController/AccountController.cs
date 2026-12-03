using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models.DTOs;
using System.Net.Http; // Cần cho Request.GetOwinContext()
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Http; // Đảm bảo chỉ dùng thư viện này

namespace QuanLyNhaThuoc.ApiControllers
{
    [RoutePrefix("api/account")]
    public class AccountController : ApiController
    {
        private AppUserManager _userManager;

        public AppUserManager UserManager
        {
            get
            {
                // Lấy UserManager từ OWIN Context
                return _userManager ?? Request.GetOwinContext().GetUserManager<AppUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        // Endpoint: POST /api/account/register
        [HttpPost]
        [System.Web.Http.AllowAnonymous] // <-- Khắc phục lỗi Ambiguous Reference
        [Route("register")]
        public async Task<IHttpActionResult> Register(RegisterDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var pwdHash = Crypto.HashPassword(model.Password);
            var user = new AppUser
            {
                Name = model.Name_Customer,
                Email = model.Email,
                UserName = model.Username,
                PasswordHash = pwdHash,
                City = model.City,
                Birthday = model.DateOfBirth,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                Gender = model.Gender// Lấy Tên người dùng để lưu
            };

            // 1. Tạo tài khoản mới
            IdentityResult result = await UserManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            // 2. Thêm Role mặc định "Customer"
            await UserManager.AddToRoleAsync(user.Id, "Customer");

            // Trả về thông báo thành công
            return Ok(new { message = "Đăng ký thành công.", userId = user.Id });
        }

        // --- HÀM LOGIN ĐƯỢC BỔ SUNG ---
        // Endpoint: POST /api/account/login
        [HttpPost]
        [System.Web.Http.AllowAnonymous]
        [Route("login")]
        public async Task<IHttpActionResult> Login(LoginDTO model) // Giả định có LoginDTO chứa Username và Password
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 1. Tìm người dùng
            AppUser user = await UserManager.FindByNameAsync(model.Username);

            if (user == null)
            {
                // Trả về lỗi chung, không tiết lộ người dùng có tồn tại hay không
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return BadRequest(ModelState);
            }

            // 2. Kiểm tra mật khẩu
            bool passwordCheck = await UserManager.CheckPasswordAsync(user, model.Password);

            if (!passwordCheck)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return BadRequest(ModelState);
            }

            // --- LƯU Ý QUAN TRỌNG: ---
            // Nếu bạn đang dùng OWIN/OAuth để cấp token, endpoint này (login) 
            // KHÔNG TRẢ VỀ TOKEN. Nó chỉ xác nhận người dùng.
            // Client (Flutter) sẽ gọi endpoint /token do OWIN tạo ra ngay sau đó.

            // Trả về thông báo xác thực thành công để Flutter gọi API /token
            return Ok(new
            {
                message = "Xác thực thành công. Tiến hành lấy Token.",
                userName = user.UserName
            });
        }
        // Helper để trả về lỗi Identity
        private IHttpActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null) return InternalServerError();
            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    // Thêm các lỗi vào ModelState
                    foreach (string error in result.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }

                // Trả về lỗi 400 Bad Request kèm chi tiết
                return BadRequest(ModelState);
            }
            return null; // Should not reach here
        }
    }
}