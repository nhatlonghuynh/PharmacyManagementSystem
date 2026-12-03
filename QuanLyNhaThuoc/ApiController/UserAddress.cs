using Microsoft.AspNet.Identity;
using QuanLyNhaThuoc.Identity;
using QuanLyNhaThuoc.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace QuanLyNhaThuoc.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/user-address")]
    public class UserAddressController : ApiController
    {
        private readonly AppDbContext _context = new AppDbContext();

        // GET: api/user-address
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAddresses()
        {
            var userId = User.Identity.GetUserId();

            var customer = await _context.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);

            var addresses = await _context.DiaChiKhachHang
                .Where(a => a.MaKH == customer.MaKH)
                .OrderByDescending(a => a.MacDinh)
                .ThenByDescending(a => a.NgayCapNhat ?? a.NgayTao)
                .Select(a => new
                {
                    AddressID = a.MaDC,
                    UserID = a.MaKH,
                    Province = a.Tinh,
                    District = a.Huyen,
                    Ward = a.Xa,
                    Street = a.Duong,
                    IsDefault = a.MacDinh,
                })
                .ToListAsync();

            return Ok(addresses);
        }

        // POST: api/user-address
        [HttpPost]
        [Route("")]
        public async Task<IHttpActionResult> AddAddress([FromBody] UserAddress address)
        {
            if (address == null || !ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.Identity.GetUserId();

            var customer = await _context.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);


            address.MaKH = customer.MaKH;
            address.NgayTao = DateTime.Now;

            // [LOGIC MỚI] Kiểm tra xem user đã có địa chỉ nào chưa
            bool hasAddress = await _context.DiaChiKhachHang.AnyAsync(a => a.MaKH == customer.MaKH);

            // Nếu chưa có địa chỉ nào -> Cái này bắt buộc là mặc định
            if (!hasAddress)
            {
                address.MacDinh = true;
            }
            // Nếu user tick chọn mặc định -> Bỏ mặc định các cái cũ đi
            else if (address.MacDinh)
            {
                await ResetDefaultAddress(userId);
            }

            _context.DiaChiKhachHang.Add(address);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                id = address.MaKH,
                addressID = address.MaDC,
                message = "Thêm địa chỉ thành công"
            });
        }

        // PUT: api/user-address/{id}
        [HttpPut]
        [Route("{id}")]
        public async Task<IHttpActionResult> UpdateAddress(int id, [FromBody] UserAddress model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.Identity.GetUserId();

            var customer = await _context.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);

            var existing = await _context.DiaChiKhachHang.FindAsync(id);

            if (existing == null) return NotFound();
            if (existing.MaKH != customer.MaKH) return Unauthorized();

            // Cập nhật thông tin
            existing.Tinh = model.Tinh;
            existing.Huyen = model.Huyen;
            existing.Xa = model.Xa;
            existing.Duong = model.Duong;
            existing.NgayCapNhat= DateTime.Now;

            // [LOGIC MỚI] Xử lý cờ Mặc định
            if (model.MacDinh)
            {
                // Nếu user muốn set cái này làm mặc định -> Reset các cái khác
                if (!existing.MacDinh)
                {
                    await ResetDefaultAddress(userId);
                    existing.MacDinh = true;
                }
            }
            else
            {
                // Nếu user muốn bỏ mặc định (model.IsDefault = false)
                // NHƯNG cái này đang là mặc định (existing.IsDefault = true)
                // -> KHÔNG CHO PHÉP (để tránh trường hợp user không có địa chỉ mặc định nào)
                if (existing.MacDinh)
                {
                    // Giữ nguyên là true, có thể trả về cảnh báo hoặc lẳng lặng giữ nguyên
                    existing.MacDinh = true;
                }
                else
                {
                    existing.MacDinh = false;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new
            {
                id = existing.MaKH,
                addressID = existing.MaDC,
                message = "Cập nhật địa chỉ thành công"
            });
        }

        // DELETE: api/user-address/{id}
        [HttpDelete]
        [Route("{id}")]
        public async Task<IHttpActionResult> DeleteAddress(int id)
        {
            var userId = User.Identity.GetUserId();
            var customer = await _context.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);
            // Bắt đầu Transaction
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var address = await _context.DiaChiKhachHang.FindAsync(id);

                    if (address == null) return NotFound();
                    if (address.MaKH != customer.MaKH) return Unauthorized();

                    bool wasDefault = address.MacDinh;

                    // 1. Xóa địa chỉ hiện tại
                    _context.DiaChiKhachHang.Remove(address);

                    // 2. Nếu là mặc định, tìm người thừa kế NGAY TRONG CÙNG REQUEST
                    UserAddress newDefault = null;
                    if (wasDefault)
                    {
                        newDefault = await _context.DiaChiKhachHang
                            .Where(a => a.MaKH == customer.MaKH && a.MaDC != id) // Loại trừ cái đang xóa
                            .OrderByDescending(a => a.NgayCapNhat ?? a.NgayTao)
                            .FirstOrDefaultAsync();

                        if (newDefault != null)
                        {
                            newDefault.MacDinh = true;
                        }
                    }

                    // 3. Chỉ SaveChanges 1 lần duy nhất
                    await _context.SaveChangesAsync();

                    // Commit transaction
                    transaction.Commit();

                    return Ok(new
                    {
                        Message = "Đã xóa thành công",
                        NewDefaultId = newDefault?.MaDC // Trả về ID mặc định mới để Frontend cập nhật UI nếu cần
                    });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return InternalServerError(ex);
                }
            }
        }

        // Helper Method: Reset các địa chỉ khác về false
        private async Task ResetDefaultAddress(string userId)
        {
            var customer = await _context.KhachHang.FirstOrDefaultAsync(c => c.AccountId == userId);
            var oldDefaults = await _context.DiaChiKhachHang
                .Where(a => a.MaKH == customer.MaKH && a.MacDinh)
                .ToListAsync();

            foreach (var item in oldDefaults)
            {
                item.MacDinh = false;
            }
        }
    }
}