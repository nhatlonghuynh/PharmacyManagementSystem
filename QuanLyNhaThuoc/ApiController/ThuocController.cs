using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Razor.Tokenizer.Symbols;

namespace QuanLyNhaThuoc.Controllers
{
    [RoutePrefix("api/thuoc")]
    public class ThuocController : ApiController
    {
        private readonly AppDbContext db = new AppDbContext();

        // ==========================================================
        // 1. CORE ENGINE (ĐÃ SỬA LOGIC JOIN THEO YÊU CẦU CỦA BẠN)
        // ==========================================================
        private IQueryable<ThuocDTO> GetBaseQuery()
        {
            //// KHÔNG JOIN GÌ CẢ - Chỉ lấy bảng Sản Phẩm
            //return from p in db.SanPham
            //           // where p.TrangThai == "Đang bán" // Tạm thời bỏ qua điều kiện lọc luôn
            //       select new ThuocDTO
            //       {
            //           Id = p.maSP,
            //           TenThuoc = p.tenSP,

            //           // --- QUAN TRỌNG: Comment hết các dòng dưới đây lại ---
            //           // Để xem lỗi có phải do mấy trường này không

            //           // DonVi = p.donVi,
            //           // trangThai = p.TrangThai,
            //           // Anh = p.anh,
            //           // MaNCC = p.maNCC,     <-- Nghi ngờ dòng này hoặc MaLoai gây lỗi
            //           // MaDm = p.maLoai,
            //           // MaLoai = 0,

            //           // Để mặc định hết
            //           GiaBan = 0,
            //           soLuong = 0,
            //           KhuyenMai = null
            //       };
            return from p in db.SanPham
                       // 1. Join Giá bán (Lấy giá mới nhất)
                   join g in db.GiaBan.Where(x => x.NgayApDung <= DateTime.Now)
                        on p.maSP equals g.MaThuoc into pg
                   let priceObj = pg.OrderByDescending(x => x.NgayApDung).FirstOrDefault()

                   // 2. JOIN QUAN TRỌNG: Thuốc -> Danh Mục (Để lấy MaLoai từ Danh Mục)
                   // Thuốc nối với Danh mục qua MaDM
                   join c in db.DanhMuc on p.maLoai equals c.maLoai into pc
                   from cate in pc.DefaultIfEmpty()

                       // 3. Join Nhà Cung Cấp
                   join b in db.NhaCungCap on p.maNCC equals b.maNCC into pb
                   from brand in pb.DefaultIfEmpty()

                       // 4. Điều kiện chung
                   where p.TrangThai == "Đang bán"

                   select new ThuocDTO
                   {
                       // --- Thông tin cơ bản ---
                       Id = p.maSP,
                       TenThuoc = p.tenSP,
                       DonVi = p.donVi,
                       GiaBan = priceObj != null ? priceObj.GiaBan : 0,
                       trangThai = p.TrangThai,
                       Anh = p.anh,

                       // --- Thông tin chi tiết ---
                       CachSD = p.CachSD,
                       CongDung = p.congDung,
                       ThanhPhan = p.thanhPhan,
                       MaNCC = p.maNCC,
                       TenNCC = brand != null ? brand.tenNCC : "",

                       // --- MAPPING ID CHO VIỆC LỌC (QUAN TRỌNG) ---
                       // 1. Lấy MaDM trực tiếp từ bảng Thuốc
                       MaDm = p.maLoai, // (Hãy chắc chắn ThuocDTO có trường int MaDM nhé)

                       // 2. Lấy MaLoai từ bảng DANH MỤC (Vì thuốc không có MaLoai)
                       MaLoai = cate != null ? cate.MaLoaiDanhMuc : 0,

                       // 3. Lấy tên loại để hiển thị
                       TenLoai = cate != null ? cate.tenLoai : "", // Hoặc cate.TenLoai tùy bạn join tiếp bảng Loai

                       // --- Tính Tồn kho ---
                       soLuong = db.TonKho
                                  .Where(k => k.MaThuoc == p.maSP)
                                  .Sum(k => (int?)k.SoLuongTon) ?? 0,

                       // --- Tính Khuyến mãi ---
                       KhuyenMai = (from km in db.ChiTietKhuyenMai
                                    join k in db.KhuyenMai on km.MaKM equals k.MaKM
                                    where km.maSP == p.maSP
                                       && k.NgayBatDau <= DateTime.Now
                                       && k.NgayKetThuc >= DateTime.Now
                                       && k.TrangThai == true
                                    select new KhuyenMaiDTO
                                    {
                                        TenKM = k.TenKM,
                                        NgayBD = k.NgayBatDau,
                                        NgayKT = k.NgayKetThuc,
                                        PhanTramKM = k.PhanTramKM,
                                        TienGiam = k.TienGiam,
                                    }).FirstOrDefault()
                   };
        }

        // Helper xử lý ảnh
        private List<ThuocDTO> ProcessResult(List<ThuocDTO> list)
        {
            //string imageFolder = "images";
            //if (list == null) return new List<ThuocDTO>();

            //var now = DateTime.Now;

            //// Duyệt từng thuốc để tính toán (Chạy trên RAM, không lo lỗi SQL)
            //foreach (var item in list)
            //{
            //    // 1. Xử lý ảnh
            //    if (string.IsNullOrWhiteSpace(item.Anh))
            //        item.Anh = $"{imageFolder}/no-image.png";
            //    else if (!item.Anh.StartsWith(imageFolder + "/"))
            //        item.Anh = $"{imageFolder}/{item.Anh}";

            //    // 2. --- TÍNH GIÁ BÁN (Code C# an toàn) ---
            //    // Tìm giá áp dụng gần nhất
            //    var giaObj = db.GiaBan
            //                    .Where(x => x.MaThuoc == item.Id && x.NgayApDung <= now)
            //                    .OrderByDescending(x => x.NgayApDung)
            //                    .FirstOrDefault();

            //    item.GiaBan = giaObj != null ? giaObj.GiaBan : 0;

            //    // 3. --- TÍNH TỒN KHO (Code C# an toàn) ---
            //    item.soLuong = db.TonKho
            //                     .Where(x => x.MaThuoc == item.Id)
            //                     .Sum(x => (int?)x.SoLuongTon) ?? 0;

            //    // 4. --- TÍNH KHUYẾN MÃI (Code C# an toàn) ---
            //    item.KhuyenMai = (from k in db.KhuyenMai
            //                      join ct in db.ChiTietKhuyenMai on k.MaKM equals ct.MaKM
            //                      where ct.maSP == item.Id
            //                         && k.NgayBatDau <= now
            //                         && k.NgayKetThuc >= now
            //                         && k.TrangThai == true
            //                      select new KhuyenMaiDTO
            //                      {
            //                          TenKM = k.TenKM,
            //                          NgayBD = k.NgayBatDau,
            //                          NgayKT = k.NgayKetThuc,
            //                          PhanTramKM = k.PhanTramKM,
            //                          TienGiam = k.TienGiam
            //                      }).FirstOrDefault();
            //}

            //return list;
            // Tên thư mục chứa ảnh trên server (đặt biến để dễ sửa sau này)
            string imageFolder = "Images";

            if (list == null) return new List<ThuocDTO>();

            foreach (var item in list)
            {
                if (string.IsNullOrWhiteSpace(item.Anh))
                {
                    // Trường hợp KHÔNG có ảnh -> Trả về ảnh mặc định kèm folder
                    item.Anh = $"{imageFolder}/no-image.png";
                }
                else
                {
                    // Trường hợp CÓ ảnh -> Ghép thêm folder vào trước tên file
                    // Kết quả sẽ là: "images/1.jpg"

                    // (Tuỳ chọn) Kiểm tra để tránh ghép thừa nếu trong DB lỡ đã có chữ "images/" rồi
                    if (!item.Anh.StartsWith(imageFolder + "/"))
                    {
                        item.Anh = $"{imageFolder}/{item.Anh}";
                    }
                }
            }
            return list;
        }

        // ==========================================================
        // 2. API ENDPOINTS
        // ==========================================================

        [HttpGet]
        [Route("all")]
        public IHttpActionResult GetAll()
        {
            // Tái sử dụng hàm Filter với null -> Lấy hết
            //return GetFilter(null, null);

            try
            {
                // 1. Ép chạy câu lệnh SQL ngay tại đây để xem có lỗi không
                var rawData = GetBaseQuery().ToList();

                // 2. Nếu lấy được dữ liệu thô, thì mới tính toán
                var result = ProcessResult(rawData);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // --- CHIÊU CUỐI: Gửi nguyên văn lỗi về điện thoại ---
                // Nó sẽ hiện: "Lỗi Server: ..." thay vì số 400 vô hồn
                return BadRequest("LỖI SERVER: " + ex.ToString());
            }
        }

        [HttpGet]
        [Route("filter")]
        public IHttpActionResult GetFilter(int? typeId = null, int? catId = null, string keyword = null)
        {
            var query = GetBaseQuery();

            if (typeId.HasValue)
                query = query.Where(p => p.MaLoai == typeId.Value);
            if (catId.HasValue)
                query = query.Where(p => p.MaDm == catId.Value);
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p =>
            p.TenThuoc.Contains(keyword) ||
            (p.CongDung != null && p.CongDung.Contains(keyword)));
            }
            // 4. Thực thi và trả về
            return Ok(ProcessResult(query.ToList()));
        }

        [HttpPost]
        [Route("get_cart")]
        public IHttpActionResult GetCart([FromBody] CartRequestDTO request)
        {
            if (request?.ids == null || !request.ids.Any()) return Ok(new List<ThuocDTO>());

            var query = GetBaseQuery();
            query = query.Where(p => request.ids.Contains(p.Id));

            return Ok(ProcessResult(query.ToList()));
        }

        [HttpGet]
        [Route("detail/{id}")]
        public IHttpActionResult GetDetail(int id)
        {
            var query = GetBaseQuery();
            var product = query.FirstOrDefault(p => p.Id == id);
                
            if (product == null) return NotFound();

            ProcessResult(new List<ThuocDTO> { product });
            return Ok(product);
        }
    }
}