using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin, Manager")]
    public class AccountController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private AppUserManager _userManager;

        // Constructor để lấy UserManager từ Owin (Cấu hình chuẩn)
        public AccountController()
        {
        }

        public AccountController(AppUserManager userManager)
        {
            _userManager = userManager;
        }

        public AppUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<AppUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [HttpGet]
        public ActionResult Create_Employee()
        {
            // Truyền danh sách quyền (Roles) sang View để chọn
            ViewBag.Roles = new SelectList(db.Roles.Where(r => r.Name != "Customer"), "Name", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create_Employee(RegisterVM rvm)
        {
            // Load lại Role nếu validate fail để View không bị lỗi Dropdown
            ViewBag.Roles = new SelectList(db.Roles.Where(r => r.Name != "Customer" && r.Name != "User").ToList(), "Name", "Name", rvm.RoleType);

            if (ModelState.IsValid)
            {
                // --- BƯỚC 1: TẠO TÀI KHOẢN (IDENTITY) ---
                var user = new AppUser
                {
                    UserName = rvm.Username,
                    Email = rvm.Email,
                    TenNguoiDung = rvm.Name_Customer, // Tên hiển thị
                    PhoneNumber = rvm.PhoneNumber
                };

                // Tạo User trong bảng AspNetUsers
                var identityResult = await UserManager.CreateAsync(user, rvm.Password);

                if (identityResult.Succeeded)
                {
                    // Gán Role (Admin/Manager/Seller...)
                    if (!string.IsNullOrEmpty(rvm.RoleType))
                    {
                        await UserManager.AddToRoleAsync(user.Id, rvm.RoleType);
                    }

                    // --- BƯỚC 2: TẠO HỒ SƠ NHÂN VIÊN (BUSINESS DATA) ---

                    // Gọi hàm xác định ID chức vụ dựa trên Role (Hàm này viết ở dưới)
                    int maChucVu = DeterminePositionId(rvm.RoleType);

                    var newEmployee = new Employee
                    {
                        AccountId = user.Id, // LIÊN KẾT KHÓA NGOẠI VỚI BẢNG ASPNETUSERS
                        HoTen = rvm.Name_Customer,
                        DiaChi = rvm.Address + (string.IsNullOrEmpty(rvm.City) ? "" : ", " + rvm.City),
                        SDT = rvm.PhoneNumber,
                        // Xử lý ngày sinh: Chuyển từ string sang DateTime hoặc dùng trực tiếp nếu VM là DateTime
                        // Ở đây tôi giả định RegisterVM.DateOfBirth là string (từ thẻ input type="date")
                        NgaySinh = rvm.DateOfBirth ?? DateTime.Now,
                        MaChucVu = maChucVu // Đã có ID chính xác để tránh lỗi Foreign Key
                    };

                    db.NhanVien.Add(newEmployee);
                    db.SaveChanges(); // Lưu vào bảng NhanVien

                    TempData["SuccessMessage"] = "Tạo nhân viên thành công!";
                    return RedirectToAction("Index", "Employees", new {area = "Admin"}); // Chuyển hướng về trang chủ hoặc danh sách
                }
                else
                {
                    // Hiển thị lỗi từ Identity (vd: Mật khẩu thiếu ký tự đặc biệt, Email trùng...)
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
            }

            // Nếu thất bại, trả về View cùng dữ liệu cũ
            return View(rvm);
        }

        private int DeterminePositionId(string roleType)
        {
            // Cách 1: Tìm trong Database (An toàn nhất, dữ liệu động)
            var position = db.ChucVu.FirstOrDefault(p => p.TenChucVu == roleType);
            if (position != null)
            {
                return position.MaChucVu;
            }
            throw new Exception($"Không tìm thấy Chức vụ (Position) nào có tên là: {roleType} trong Database.");
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return HttpNotFound();

            var user = _userManager.FindById(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản.";
                return RedirectToAction("Index", "Employees");
            }

            // Bảo vệ: Không cho xóa Admin hoặc chính mình
            if (_userManager.IsInRole(user.Id, "Admin"))
            {
                TempData["Error"] = "Không thể xóa tài khoản Quản trị cấp cao.";
                return RedirectToAction("Index", "Employees");
            }

            try
            {
                // BƯỚC 1: XÓA HỒ SƠ NHÂN VIÊN TRƯỚC (Để tránh lỗi khóa ngoại)
                var employee = db.NhanVien.FirstOrDefault(e => e.AccountId == user.Id);
                if (employee != null)
                {
                    db.NhanVien.Remove(employee);
                    db.SaveChanges(); // Commit xóa nhân viên
                }

                // BƯỚC 2: XÓA TÀI KHOẢN IDENTITY
                IdentityResult result = _userManager.Delete(user);

                if (result.Succeeded)
                {
                    TempData["Success"] = "Đã xóa nhân viên thành công.";
                }
                else
                {
                    TempData["Error"] = "Lỗi khi xóa tài khoản Identity: " + string.Join(", ", result.Errors);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("Index", "Employees");
        }

        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home", new { area = "" }); // Về trang chủ Client
        }

        // GET: ChangePassword
        [HttpGet]
        public ActionResult ChangePassword(string id, bool isAdmin = false)
        {
            if (string.IsNullOrEmpty(id))
            {
                // Nếu không truyền ID -> Đổi pass cho chính mình
                id = User.Identity.GetUserId();
            }

            var user = _userManager.FindById(id);
            if (user == null) return HttpNotFound("Không tìm thấy user.");

            var model = new ChangePasswordViewModel
            {
                Id = user.Id,
                IsAdminChange = isAdmin // True nếu admin đổi cho người khác
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            // Bỏ qua validate OldPassword nếu là Admin đổi cho người khác
            if (model.IsAdminChange)
            {
                ModelState.Remove("OldPassword");
            }

            if (!ModelState.IsValid) return View(model);

            var user = _userManager.FindById(model.Id);
            if (user == null) return HttpNotFound();

            IdentityResult result;

            if (model.IsAdminChange)
            {
                // Admin đổi: Dùng token reset (không cần pass cũ)
                var token = _userManager.GeneratePasswordResetToken(model.Id);
                result = _userManager.ResetPassword(model.Id, token, model.NewPassword);
            }
            else
            {
                // Tự đổi: Cần pass cũ
                result = _userManager.ChangePassword(model.Id, model.OldPassword, model.NewPassword);
            }

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                if (model.IsAdminChange)
                    return RedirectToAction("Index", "Employees");
                else
                    return RedirectToAction("Index", "Home"); // Hoặc trang profile
            }
            else
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error);
                return View(model);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }
                if (db != null)
                {
                    db.Dispose();
                    db = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}