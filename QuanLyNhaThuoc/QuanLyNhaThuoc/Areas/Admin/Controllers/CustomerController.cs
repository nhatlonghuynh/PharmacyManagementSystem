using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly AppUserManager _userManager;
        private readonly AppDbContext _db;



        // Khởi tạo: Đảm bảo bạn inject UserManager hoặc khởi tạo nó
        public CustomerController()
        {
            _db = new AppDbContext();
            _userManager = new AppUserManager(new UserStore<AppUser>(_db));

            _userManager.UserLockoutEnabledByDefault = true;
            _userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            _userManager.MaxFailedAccessAttemptsBeforeLockout = 5;
        }

        
        // GET: Admin/Customer
        public async Task<ActionResult> Index()
        {
            // 1. Lấy tất cả người dùng
            var allUsers = _userManager.Users.ToList();

            // Tạo một list để chứa kết quả
            var customerList = new List<UserViewModel>();

            // SỬA LỖI: Dùng vòng lặp foreach để xử lý tuần tự từng người dùng
            // Điều này đảm bảo DbContext không bị gọi song song gây lỗi "Second operation started..."
            foreach (var u in allUsers)
            {
                // Lệnh này sẽ chạy xong hoàn toàn rồi mới sang người tiếp theo
                var roles = await _userManager.GetRolesAsync(u.Id);

                // Logic kiểm tra khóa
                bool isLocked = u.LockoutEnabled
                                && u.LockoutEndDateUtc.HasValue
                                && u.LockoutEndDateUtc.Value > DateTime.UtcNow;

                var viewModel = new UserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Name = u.Name,
                    Gender = u.Gender,
                    Email = u.Email,
                    Address = u.Address,
                    City = u.City,
                    BirthDay = u.Birthday,
                    PhoneNumber = u.PhoneNumber,
                    Roles = roles.ToList(),

                    // Thuộc tính quản lý
                    IsLocked = isLocked,
                    LockoutEndDate = u.LockoutEndDateUtc
                };

                customerList.Add(viewModel);
            }

            // Lọc danh sách nếu cần (ví dụ chỉ lấy Customer)
            // var filteredList = customerList.Where(u => u.Roles.Contains("Customer")).ToList();
            var onlyCustomers = customerList
                        .Where(u => u.Roles.Contains("Customer"))
                        .ToList();

            return View(onlyCustomers);
        }

        // HÀM KHÓA TÀI KHOẢN (Dùng thẻ a - GET request)
        public async Task<ActionResult> LockAccount(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            // 1. Bắt buộc bật tính năng khóa
            await _userManager.SetLockoutEnabledAsync(id, true);

            // 2. Khóa vĩnh viễn
            await _userManager.SetLockoutEndDateAsync(id, DateTime.MaxValue);

            // 3. Tải lại trang danh sách
            return RedirectToAction("Index");
        }

        // HÀM MỞ KHÓA TÀI KHOẢN (Dùng thẻ a - GET request)
        public async Task<ActionResult> UnlockAccount(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            // 1. Mở khóa (Set ngày về quá khứ)
            await _userManager.SetLockoutEndDateAsync(id, DateTimeOffset.MinValue);

            // 2. Reset số lần sai về 0
            await _userManager.ResetAccessFailedCountAsync(id);

            // 3. Tải lại trang danh sách
            return RedirectToAction("Index");
        }
    }
}