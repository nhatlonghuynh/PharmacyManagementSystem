namespace QuanLyNhaThuoc.IdentityMigration
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updaterewardhistorytable4 : DbMigration
    {
        public override void Up()
        {
            //RenameColumn(table: "dbo.TaiKhoan", name: "ThuDienTu", newName: "Email");
        }
        
        public override void Down()
        {
            RenameColumn(table: "dbo.TaiKhoan", name: "Email", newName: "ThuDienTu");
        }
    }
}
