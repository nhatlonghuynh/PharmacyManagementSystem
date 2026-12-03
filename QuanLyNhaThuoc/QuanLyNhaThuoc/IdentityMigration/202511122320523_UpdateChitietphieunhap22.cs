namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateChitietphieunhap22 : DbMigration
    {
        public override void Up()
        {

        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.PhieuNhap", newName: "WarehouseReceipts");
            RenameTable(name: "dbo.ChiTietPhieuNhap", newName: "WarehouseReceiptDetails");
        }
    }
}
