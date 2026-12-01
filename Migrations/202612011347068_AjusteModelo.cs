namespace InventarioProductos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjusteModelo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Productos", "Stock", c => c.Int(nullable: false));
            DropColumn("dbo.Productos", "Stop");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Productos", "Stop", c => c.Int(nullable: false));
            DropColumn("dbo.Productos", "Stock");
        }
    }
}
