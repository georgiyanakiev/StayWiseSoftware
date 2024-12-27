namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addednewschemareservationcolumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "FeePerNight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Reservations", "Adults", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Children", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "Children");
            DropColumn("dbo.Reservations", "Adults");
            DropColumn("dbo.Reservations", "FeePerNight");
        }
    }
}
