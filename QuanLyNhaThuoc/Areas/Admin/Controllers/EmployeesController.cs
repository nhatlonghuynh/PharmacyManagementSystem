using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    public class EmployeesController : Controller
    {
        // GET: Admin/Employees
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Index()
        {
            using (var db = new AppDbContext())
            {
                // --- BƯỚC 1: Xác định các Role cần hiển thị ---
                var targetRoleNames = new List<string> { "Seller_Staff", "Warehouse_Staff" };

                // Nếu là Admin thì được xem thêm Manager
                if (User.IsInRole("Admin"))
                {
                    targetRoleNames.Add("Manager");
                }

                // --- BƯỚC 2: Truy vấn dữ liệu từ bảng NHÂN VIÊN ---
                // Phải bắt đầu từ bảng NhanVien, kèm theo thông tin Tài khoản và Chức vụ
                var dbEmployees = db.NhanVien
                                    .Include(e => e.Account) // Lấy thông tin login
                                    .Include(e => e.ChucVu)  // Lấy tên chức vụ (Dược sĩ, kho...)
                                    .ToList();

                var userManager = new UserManager<AppUser>(new UserStore<AppUser>(db));
                var employeeList = new List<UserViewModel>();

                // --- BƯỚC 3: Lọc và Map dữ liệu ---
                foreach (var emp in dbEmployees)
                {
                    // Chỉ xử lý nhân viên đã có tài khoản liên kết
                    if (emp.Account != null)
                    {
                        // Lấy Role của tài khoản này
                        var userRoles = userManager.GetRoles(emp.Account.Id);

                        // Kiểm tra xem Role của nhân viên có nằm trong danh sách được phép xem không
                        // (Ví dụ: Manager chỉ xem được Seller/Warehouse, không xem được Admin khác)
                        // Intersect: Lấy phần giao nhau giữa 2 danh sách
                        if (userRoles.Intersect(targetRoleNames).Any())
                        {
                            var viewModel = new UserViewModel
                            {
                                // ID dùng AccountId để phục vụ các nút Khóa/Mở khóa (nếu dùng chung view)
                                Id = emp.AccountId,

                                // Các thông tin lấy từ bảng NHÂN VIÊN
                                Name = emp.HoTen,
                                Address = emp.DiaChi,
                                BirthDay = emp.NgaySinh,
                                PhoneNumber = emp.SDT, // Lấy SĐT từ hồ sơ nhân viên

                                // Các thông tin lấy từ bảng ACCOUNT
                                Email = emp.Account.Email,
                                UserName = emp.Account.UserName,

                                // City: Bảng nhân viên mới không có cột City riêng, 
                                // có thể để trống hoặc cắt từ địa chỉ nếu muốn.
                                City = "",

                                // Hiển thị Role (Quyền hệ thống)
                                Roles = userRoles.ToList(),

                                // Có thể thêm thuộc tính hiển thị Chức vụ (Vị trí công việc)
                                // Bạn có thể thêm prop "Position" vào UserViewModel nếu muốn hiển thị
                                // Position = emp.ChucVu != null ? emp.ChucVu.TenChucVu : "" 
                            };

                            // Logic kiểm tra khóa tài khoản
                            viewModel.IsLocked = emp.Account.LockoutEnabled
                                                 && emp.Account.LockoutEndDateUtc.HasValue
                                                 && emp.Account.LockoutEndDateUtc.Value > DateTime.UtcNow;

                            employeeList.Add(viewModel);
                        }
                    }
                    else
                    {
                        // Trường hợp Nhân viên chưa được cấp tài khoản (Optional: Có muốn hiển thị không?)
                        // Nếu muốn hiển thị để Admin biết mà cấp nick thì mở đoạn này:
                        /*
                        employeeList.Add(new UserViewModel {
                            Name = emp.HoTen,
                            Address = emp.DiaChi,
                            PhoneNumber = emp.SDT,
                            UserName = "Chưa cấp TK",
                            Roles = new List<string> { emp.ChucVu?.TenChucVu ?? "N/A" }
                        });
                        */
                    }
                }

                return View(employeeList);
            }
        }
    }
}