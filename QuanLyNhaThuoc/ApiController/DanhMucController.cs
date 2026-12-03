using QuanLyNhaThuoc.DTO;
using QuanLyNhaThuoc.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace QuanLyNhaThuoc.ApiControllers
{
    [RoutePrefix("api/categories")]
    public class DanhMucController : ApiController
    {
        private readonly AppDbContext db = new AppDbContext();
        [HttpGet]
        [Route("tree")]
        public IHttpActionResult GetCategoryTree()
        {
            var tree = db.LoaiDanhMuc // Bảng Loại (Cha)
                .Select(l => new LoaiDanhMucDTO
                {
                    Id = l.MaLoaiDanhMuc,
                    Ten = l.TenLoaiDanhMuc,
                    // Lấy danh sách con
                    DanhMucCon = db.DanhMuc // Bảng Danh mục (Con)
                        .Where(dm => dm.MaLoaiDanhMuc == l.MaLoaiDanhMuc)
                        .Select(dm => new DanhMucDTO{
                            Id = dm.maLoai,
                            Ten = dm.tenLoai
                        }).ToList()
                }).ToList();

            return Ok(tree);
        }
    }
}
