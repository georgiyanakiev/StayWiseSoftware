namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewFieldToReservationchangesNEWONE : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.RoomTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            AddColumn("dbo.Reservations", "Account", c => c.String());
            AddColumn("dbo.Reservations", "GroupName", c => c.String());
            AddColumn("dbo.Reservations", "Market", c => c.String());
            AddColumn("dbo.Reservations", "Source", c => c.String());
            AddColumn("dbo.Reservations", "FirstArrivalDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "LengthOfStay", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "PackageId", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Status", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "Status");
            DropColumn("dbo.Reservations", "PackageId");
            DropColumn("dbo.Reservations", "RoomTypeID");
            DropColumn("dbo.Reservations", "LengthOfStay");
            DropColumn("dbo.Reservations", "FirstArrivalDate");
            DropColumn("dbo.Reservations", "Source");
            DropColumn("dbo.Reservations", "Market");
            DropColumn("dbo.Reservations", "GroupName");
            DropColumn("dbo.Reservations", "Account");
            DropTable("dbo.RoomTypes");
            DropTable("dbo.Packages");
        }
    }
}
