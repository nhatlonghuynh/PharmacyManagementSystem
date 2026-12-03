namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateMaThuocKhoaNgoai : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TonKho", "MaThuoc", "dbo.SanPham");
            DropForeignKey("dbo.GiaBan", "MaThuoc", "dbo.SanPham");
            DropIndex("dbo.TonKho", new[] { "MaThuoc" });
            DropIndex("dbo.GiaBan", new[] { "MaThuoc" });
            AlterColumn("dbo.TonKho", "MaThuoc", c => c.Int());
            AlterColumn("dbo.GiaBan", "MaThuoc", c => c.Int());
            RenameColumn(table: "dbo.TonKho", name: "MaThuoc", newName: "SanPham_maSP");
            RenameColumn(table: "dbo.GiaBan", name: "MaThuoc", newName: "SanPham_maSP");
            AddColumn("dbo.TonKho", "MaThuoc", c => c.Int(nullable: false));
            AddColumn("dbo.GiaBan", "MaThuoc", c => c.Int(nullable: false));
            CreateIndex("dbo.TonKho", "SanPham_maSP");
            CreateIndex("dbo.GiaBan", "SanPham_maSP");
            AddForeignKey("dbo.TonKho", "SanPham_maSP", "dbo.SanPham", "maSP");
            AddForeignKey("dbo.GiaBan", "SanPham_maSP", "dbo.SanPham", "maSP");
        }
    }
}
