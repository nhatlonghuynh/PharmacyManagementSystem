namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateMaThuoc : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TonKho", "SanPham_maSP", "dbo.SanPham");
            DropForeignKey("dbo.GiaBan", "SanPham_maSP", "dbo.SanPham");
            DropIndex("dbo.TonKho", new[] { "SanPham_maSP" });
            DropIndex("dbo.GiaBan", new[] { "SanPham_maSP" });
            AlterColumn("dbo.TonKho", "SanPham_maSP", c => c.Int(nullable: false));
            AlterColumn("dbo.GiaBan", "SanPham_maSP", c => c.Int(nullable: false));
            DropColumn("dbo.TonKho", "MaThuoc");
            DropColumn("dbo.GiaBan", "MaThuoc");
            RenameColumn(table: "dbo.TonKho", name: "SanPham_maSP", newName: "maSP");
            RenameColumn(table: "dbo.GiaBan", name: "SanPham_maSP", newName: "maSP");
            CreateIndex("dbo.TonKho", "maSP");
            CreateIndex("dbo.GiaBan", "maSP");
            AddForeignKey("dbo.TonKho", "maSP", "dbo.SanPham", "maSP", cascadeDelete: true);
            AddForeignKey("dbo.GiaBan", "maSP", "dbo.SanPham", "maSP", cascadeDelete: true);
        }
    }
}
