using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyNhaThuoc.Models;


namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class EmployeesController : Controller
    {
        // GET: Admin/Employees
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            using (var db = new AppDbContext())
            {
                // Lấy role Id của Manager và Seller
                var roleIds = db.Roles
                                .Where(r => r.Name == "Manager" || r.Name == "Seller")
                                .Select(r => r.Id)
                                .ToList();

                // Bước 1: Lấy danh sách user thỏa điều kiện (chưa xử lý Roles)
                var users = db.Users
                    .Where(u => u.Roles.Any(ur => roleIds.Contains(ur.RoleId)))
                    .ToList(); // chạy SQL trước, đưa dữ liệu về bộ nhớ

                // Bước 2: Xử lý Roles bằng LINQ trên bộ nhớ
                var employees = users.Select(u => new UserViewModel
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Address = u.Address,
                    City = u.City,
                    BirthDay = u.Birthday,
                    PhoneNumber = u.PhoneNumber,
                    Roles = u.Roles
                              .Join(db.Roles,
                                    ur => ur.RoleId,
                                    r => r.Id,
                                    (ur, r) => r.Name)
                              .Distinct()   // ✅ bây giờ có thể dùng Distinct an toàn
                              .ToList()
                }).ToList();

                return View(employees);
            }

        }
    }
}