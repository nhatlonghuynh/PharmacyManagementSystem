using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.ViewModel; // Đảm bảo có namespace này chứa UserViewModel
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần cái này để dùng .Include
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly AppUserManager _userManager;
        private readonly AppDbContext _db;

        public CustomerController()
        {
            _db = new AppDbContext();
            _userManager = new AppUserManager(new UserStore<AppUser>(_db));

            // Cấu hình Lockout
            _userManager.UserLockoutEnabledByDefault = true;
            _userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(30); // Khóa 30 phút hoặc tùy bạn
            _userManager.MaxFailedAccessAttemptsBeforeLockout = 5;
        }

        // GET: Admin/Customer
        public async Task<ActionResult> Index()
        {
            // 1. LẤY DỮ LIỆU TỪ BẢNG KHACHHANG (Thay vì bảng Users)
            // Include("Account") để lấy kèm thông tin đăng nhập (Email, Username...)
            var customers = _db.KhachHang.Include(c => c.Account).ToList();

            var viewModels = new List<UserViewModel>();

            foreach (var item in customers)
            {
                // Mặc định các giá trị từ bảng KhachHang
                var vm = new UserViewModel
                {
                    // Lưu ý: ID ở đây dùng AccountId để phục vụ chức năng Khóa/Mở khóa
                    Id = item.AccountId,

                    // Lấy từ bảng KhachHang
                    Name = item.HoTen,
                    PhoneNumber = item.SoDienThoai,
                    Address = item.DiaChi,
                    BirthDay = item.NgaySinh,
                    Gender = item.GioiTinh,

                    // Giá trị mặc định nếu không có tài khoản
                    UserName = "Chưa có tài khoản",
                    Email = "",
                    IsLocked = false,
                    Roles = new List<string> { "Customer" }
                };

                // Nếu khách hàng này có tài khoản Online (Account không null)
                if (item.Account != null)
                {
                    vm.UserName = item.Account.UserName;
                    vm.Email = item.Account.Email;

                    // Logic kiểm tra khóa
                    vm.IsLocked = item.Account.LockoutEnabled
                                  && item.Account.LockoutEndDateUtc.HasValue
                                  && item.Account.LockoutEndDateUtc.Value > DateTime.UtcNow;

                    vm.LockoutEndDate = item.Account.LockoutEndDateUtc;

                    // Lấy Role (Thường là Customer, nhưng cứ lấy cho chắc)
                    var roles = await _userManager.GetRolesAsync(item.Account.Id);
                    vm.Roles = roles.ToList();
                }

                viewModels.Add(vm);
            }

            return View(viewModels);
        }

        // HÀM KHÓA TÀI KHOẢN (Input là AccountId string)
        public async Task<ActionResult> LockAccount(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            // 1. Bật tính năng khóa
            await _userManager.SetLockoutEnabledAsync(id, true);

            // 2. Khóa vĩnh viễn (999 năm)
            await _userManager.SetLockoutEndDateAsync(id, DateTime.UtcNow.AddYears(999));

            return RedirectToAction("Index");
        }

        // HÀM MỞ KHÓA TÀI KHOẢN
        public async Task<ActionResult> UnlockAccount(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            // 1. Set ngày khóa về quá khứ -> Tự động mở
            await _userManager.SetLockoutEndDateAsync(id, DateTimeOffset.UtcNow.AddDays(-1));

            // 2. Reset số lần nhập sai về 0
            await _userManager.ResetAccessFailedCountAsync(id);

            return RedirectToAction("Index");
        }
    }
}