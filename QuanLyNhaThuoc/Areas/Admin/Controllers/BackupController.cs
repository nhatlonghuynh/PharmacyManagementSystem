using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace QuanLyNhaThuoc.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BackupController : Controller
    {
        // GET: Admin/Backup
        // Lấy chuỗi kết nối từ Web.config
        private string GetConnectionString()
        {
            // Sửa "AppDbContext" thành tên đúng trong Web.config của bạn
            var conn = WebConfigurationManager.ConnectionStrings["QuanLyNhaThuoc"]; 

            if (conn == null)
            {
                throw new Exception("Không tìm thấy chuỗi kết nối trong Web.config! Hãy kiểm tra lại tên.");
            }

            return conn.ConnectionString;
        }

        // Lấy tên Database từ chuỗi kết nối
        private string GetDatabaseName()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            return builder.InitialCatalog;
        }

        // GET: Admin/Backup
        public ActionResult Index()
        {
            // Lấy danh sách các file backup trong thư mục App_Data/Backups
            string backupFolder = Server.MapPath("~/App_Data/Backups/");

            // Tạo thư mục nếu chưa có
            if (!Directory.Exists(backupFolder))
            {
                Directory.CreateDirectory(backupFolder);
            }

            var files = Directory.GetFiles(backupFolder, "*.bak")
                                 .Select(f => new FileInfo(f))
                                 .OrderByDescending(f => f.CreationTime)
                                 .ToList();

            return View(files);
        }

        // 1. CHỨC NĂNG SAO LƯU (BACKUP)
        [HttpPost]
        public ActionResult CreateBackup()
        {
            string dbName = GetDatabaseName();
            string backupFolder = Server.MapPath("~/App_Data/Backups/");
            string fileName = $"{dbName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string backupPath = Path.Combine(backupFolder, fileName);

            string query = $"BACKUP DATABASE [{dbName}] TO DISK = '{backupPath}'";

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = $"Sao lưu thành công! File: {fileName}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi sao lưu: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // 2. CHỨC NĂNG KHÔI PHỤC (RESTORE)
        [HttpPost]
        public ActionResult RestoreDatabase(string fileName)
        {
            string dbName = GetDatabaseName();
            string backupFolder = Server.MapPath("~/App_Data/Backups/");
            string filePath = Path.Combine(backupFolder, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                TempData["Error"] = "File backup không tồn tại!";
                return RedirectToAction("Index");
            }

            // QUAN TRỌNG: Để Restore, ta phải kết nối vào MASTER DB, không phải DB hiện tại
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            builder.InitialCatalog = "master"; // Chuyển sang master
            string masterConnectionString = builder.ToString();

            // Câu lệnh SQL để ngắt kết nối user khác và Restore
            string query = $@"
                ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE [{dbName}] FROM DISK = '{filePath}' WITH REPLACE;
                ALTER DATABASE [{dbName}] SET MULTI_USER;";

            try
            {
                using (var conn = new SqlConnection(masterConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "Khôi phục dữ liệu thành công! Hệ thống đã trở về trạng thái cũ.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khôi phục: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // 3. XÓA FILE BACKUP CŨ
        [HttpPost]
        public ActionResult DeleteBackup(string fileName)
        {
            string backupFolder = Server.MapPath("~/App_Data/Backups/");
            string filePath = Path.Combine(backupFolder, fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
                TempData["Success"] = "Đã xóa file backup.";
            }
            return RedirectToAction("Index");
        }
    }
}