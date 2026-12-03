using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyNhaThuoc.ViewModel;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        // GET: Admin/Home
        private AppDbContext db = new AppDbContext();
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            var model = new AdminDashboardViewModel();

            // --- PHẦN 1: THỐNG KÊ TỔNG QUAN ---
            model.TongTaiKhoan = db.Users.Count();
            model.TongNhomQuyen = db.Roles.Count();

            // Đếm dữ liệu thuốc và đơn hàng (Kiểm tra xem bảng tên là Products hay Thuocs)
            // Giả sử tên bảng là Products và Orders
            model.TongSanPham = db.SanPham.Count();
            model.TongDonHang = db.HoaDon.Count();

            // --- PHẦN 2: LẤY 5 TÀI KHOẢN MỚI NHẤT ---
            // Lưu ý: Mặc định bảng AspNetUsers không có cột CreateDate. 
            // Nếu bạn chưa Custom User, ta sẽ lấy theo ID (thường ID tăng dần hoặc Guid ngẫu nhiên)
            // Ở đây mình demo lấy 5 user đầu tiên tìm thấy. 
            // *Để chuẩn nhất: Bạn nên thêm cột CreatedDate vào bảng User.

            var recentUsers = db.Users.OrderByDescending(u => u.UserName).Take(5).ToList();
            model.TaiKhoanMoi = new List<UserAccountViewModel>();

            foreach (var user in recentUsers)
            {
                // Lấy Role của User này (Logic hơi phức tạp vì Identity lưu Role trong bảng trung gian)
                var roleId = user.Roles.FirstOrDefault()?.RoleId;
                var roleName = "Chưa phân quyền";
                if (roleId != null)
                {
                    roleName = db.Roles.Find(roleId).Name;
                }

                model.TaiKhoanMoi.Add(new UserAccountViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Role = roleName
                    // NgayTao = user.CreatedDate // Bỏ comment nếu bạn đã thêm cột này
                });
            }

            // --- PHẦN 3: THỐNG KÊ SỐ LƯỢNG USER THEO ROLE (Cho biểu đồ) ---
            // Truy vấn: Join bảng UserRoles và Roles để đếm
            var roleStats = from role in db.Roles
                            join userRole in db.Set<Microsoft.AspNet.Identity.EntityFramework.IdentityUserRole>()
                            on role.Id equals userRole.RoleId into ur
                            select new RoleStatistic
                            {
                                TenQuyen = role.Name,
                                SoLuongUser = ur.Count()
                            };

            model.ThongKeQuyen = roleStats.ToList();

            return View(model);
        }
    }
}