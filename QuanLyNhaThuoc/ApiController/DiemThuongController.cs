using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using QuanLyNhaThuoc.Models.DTOs;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace QuanLyNhaThuoc.ApiControllers
{
    [RoutePrefix("api/diemthuong")]
    [Authorize] 
    public class DiemThuongController : ApiController
    {
        private AppDbContext db = new AppDbContext();

        // Endpoint: GET api/diemthuong/get-by-id?maKH=xxxxx-xxxx-xxxx
        [HttpGet]
        [Route("get-by-id")]
        public async Task<IHttpActionResult> GetDiemThuong(string maKH)
        {
            if (string.IsNullOrEmpty(maKH))
            {
                return BadRequest("Mã khách hàng không được để trống.");
            }
            var customer = await db.KhachHang.FindAsync(maKH);

            if (customer == null)
            {
                // Có tài khoản nhưng chưa có hồ sơ khách hàng -> Coi như 0 điểm
                return Ok(new DiemThuongDTO 
                { 
                    MaKH = 0, 
                    Diem = 0,
                    TongDiemTichLuy = 0, 
                    CapDoKhachHang = "Mới" 
                });
            }
            var data = new DiemThuongDTO
            {
                MaKH = customer.MaKH,
                Diem = customer.DiemTichLuy,
                TongDiemTichLuy = customer.DiemTichLuy,
                CapDoKhachHang = customer.CapDothanhVien,
            };
            if (data == null)
            {
                return NotFound(); 
            }
            return Ok(data);
        }

        // Dispose DB connection khi controller hủy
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