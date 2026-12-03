using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models; // Cần namespace này để truy cập bảng NhanVien/KhachHang
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Controllers
{
    public class BaseController : Controller
    {
        // Khởi tạo DbContext dùng chung cho các Controller con
        protected AppDbContext db = new AppDbContext();

        protected string GetCurrentFullName()
        {
            if (User.Identity.IsAuthenticated)
            {
                // BƯỚC 1: Kiểm tra trong Session trước (Cache)
                // Giúp trang web chạy nhanh hơn, không phải query DB mỗi lần F5
                if (Session["UserFullName"] != null)
                {
                    return Session["UserFullName"].ToString();
                }

                // BƯỚC 2: Nếu chưa có trong Session, truy vấn Database
                var userId = User.Identity.GetUserId();

                // 2.1. Kiểm tra xem có phải Nhân Viên không?
                var nhanVien = db.NhanVien.FirstOrDefault(nv => nv.AccountId == userId);
                if (nhanVien != null)
                {
                    Session["UserFullName"] = nhanVien.HoTen; // Lưu cache
                    return nhanVien.HoTen;
                }

                // 2.2. Kiểm tra xem có phải Khách Hàng không?
                var khachHang = db.KhachHang.FirstOrDefault(kh => kh.AccountId == userId);
                if (khachHang != null)
                {
                    Session["UserFullName"] = khachHang.HoTen; // Lưu cache
                    return khachHang.HoTen;
                }

                // 2.3. Fallback: Lấy FullName trong bảng User hoặc Username
                var user = db.Users.Find(userId);
                string displayName = user?.TenNguoiDung ?? User.Identity.Name;

                Session["UserFullName"] = displayName;
                return displayName;
            }
            return "";
        }

        // Tự động gán tên vào ViewBag cho tất cả các View con sử dụng
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            if (User.Identity.IsAuthenticated)
            {
                ViewBag.CurrentUserName = GetCurrentFullName();
            }
        }

        // Giải phóng tài nguyên Database khi Controller chạy xong
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}