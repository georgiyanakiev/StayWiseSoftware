namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fixissues : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "Email", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "CheckInDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "CheckOutDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "NumberOfGuests", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "SpecialRequests", c => c.String());
            AddColumn("dbo.Reservations", "ReservationDetails", c => c.String());
            AddColumn("dbo.Reservations", "Account", c => c.String());
            AddColumn("dbo.Reservations", "GroupName", c => c.String());
            AddColumn("dbo.Reservations", "Market", c => c.String());
            AddColumn("dbo.Reservations", "Source", c => c.String());
            AddColumn("dbo.Reservations", "FirstArrivalDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "ReservationNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SelectedPackageId", c => c.Int(nullable: false));
            DropColumn("dbo.Packages", "PackageID");
            DropColumn("dbo.RoomTypes", "RoomTypeID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.RoomTypes", "RoomTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.Packages", "PackageID", c => c.Int(nullable: false));
            DropColumn("dbo.Reservations", "SelectedPackageId");
            DropColumn("dbo.Reservations", "ReservationNumber");
            DropColumn("dbo.Reservations", "FirstArrivalDate");
            DropColumn("dbo.Reservations", "Source");
            DropColumn("dbo.Reservations", "Market");
            DropColumn("dbo.Reservations", "GroupName");
            DropColumn("dbo.Reservations", "Account");
            DropColumn("dbo.Reservations", "ReservationDetails");
            DropColumn("dbo.Reservations", "SpecialRequests");
            DropColumn("dbo.Reservations", "RoomType");
            DropColumn("dbo.Reservations", "NumberOfGuests");
            DropColumn("dbo.Reservations", "CheckOutDate");
            DropColumn("dbo.Reservations", "CheckInDate");
            DropColumn("dbo.Reservations", "Email");
            DropColumn("dbo.Reservations", "GuestName");
        }
    }
}
