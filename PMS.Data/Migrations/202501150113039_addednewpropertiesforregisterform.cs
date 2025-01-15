namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addednewpropertiesforregisterform : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Reservations", "OccupancyRate");
            DropColumn("dbo.Reservations", "ReadyRooms");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "ReadyRooms", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "OccupancyRate", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
