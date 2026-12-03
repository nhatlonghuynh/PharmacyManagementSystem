namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateChitietphieunhap : DbMigration
    {
        public override void Up()
        {
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WarehouseReceiptDetails", "maSP", "dbo.SanPham");
            DropIndex("dbo.WarehouseReceiptDetails", new[] { "maSP" });
            AlterColumn("dbo.WarehouseReceiptDetails", "maSP", c => c.Int());
            AlterColumn("dbo.WarehouseReceiptDetails", "maSP", c => c.String());
            RenameColumn(table: "dbo.WarehouseReceiptDetails", name: "maSP", newName: "SanPham_maSP");
            AddColumn("dbo.WarehouseReceiptDetails", "maSP", c => c.String());
            CreateIndex("dbo.WarehouseReceiptDetails", "SanPham_maSP");
            AddForeignKey("dbo.WarehouseReceiptDetails", "SanPham_maSP", "dbo.SanPham", "maSP");
        }
    }
}
