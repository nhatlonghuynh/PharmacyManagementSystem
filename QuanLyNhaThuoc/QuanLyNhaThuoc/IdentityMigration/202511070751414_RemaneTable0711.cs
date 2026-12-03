namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemaneTable0711 : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.KhuyenMai", newName: "Promotions");
            RenameTable(name: "dbo.DanhMuc", newName: "Categories");
            RenameTable(name: "dbo.NhaCungCap", newName: "Brands");
            RenameTable(name: "dbo.SanPham", newName: "Products");
            RenameTable(name: "dbo.HoaDon", newName: "Orders");
            RenameTable(name: "dbo.ChiTietHoaDon", newName: "OrderDetails");
        }
    }
}
