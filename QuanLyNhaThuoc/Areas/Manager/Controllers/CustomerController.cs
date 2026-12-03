using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Manager.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Manager/Customer
        private AppDbContext db = new AppDbContext();
        // 1. Danh sách tất cả khách hàng
        public ActionResult Index(string searchString)
        {
            var customers = db.KhachHang.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(c => c.HoTen.Contains(searchString) || c.SoDienThoai.Contains(searchString));
            }

            return View(customers.OrderByDescending(c => c.MaKH).ToList());
        }

        // 2. Xem lịch sử đơn hàng của 1 khách cụ thể
        public ActionResult CustomerOrders(int id)
        {
            var customer = db.KhachHang.Find(id);
            if (customer == null) return HttpNotFound();

            // Lấy tất cả đơn hàng của khách này (Sắp xếp mới nhất lên đầu)
            var orders = db.HoaDon.Where(o => o.MaKH == id)
                                  .OrderByDescending(o => o.NgayDat)
                                  .ToList();

            // Truyền thông tin khách hàng qua ViewBag để hiển thị trên tiêu đề
            ViewBag.CustomerInfo = customer;

            return View(orders);
        }

        // 3. Xem chi tiết 1 đơn hàng (Tái sử dụng View OrderDetails đẹp đã làm)
        public ActionResult OrderDetails(int id)
        {
            var order = db.HoaDon.Include("OrderDetails.Product")
                                 .Include("Customer") // Include thêm Customer để hiện tên
                                 .FirstOrDefault(o => o.MaHD == id);

            if (order == null) return HttpNotFound();

            return View(order);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}