namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addednewreservationsschema : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Reservations");
            AddColumn("dbo.Reservations", "ID", c => c.Int(nullable: false, identity: true));
            AddColumn("dbo.Reservations", "Description", c => c.String());
            AddPrimaryKey("dbo.Reservations", "ID");
            CreateIndex("dbo.ReservationPictures", "ReservationID");
            CreateIndex("dbo.Reservations", "ReservationPackageID");
            AddForeignKey("dbo.Reservations", "ReservationPackageID", "dbo.ReservationPackages", "ID", cascadeDelete: true);
            AddForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations", "ID", cascadeDelete: true);
            DropColumn("dbo.ReservationPackages", "ReservationNumber");
            DropColumn("dbo.ReservationTypes", "ReservationTypeID");
            DropColumn("dbo.ReservationTypes", "Type");
            DropColumn("dbo.Reservations", "ReservationId");
            DropColumn("dbo.Reservations", "GuestName");
            DropColumn("dbo.Reservations", "Email");
            DropColumn("dbo.Reservations", "CheckInDate");
            DropColumn("dbo.Reservations", "CheckOutDate");
            DropColumn("dbo.Reservations", "NumberOfGuests");
            DropColumn("dbo.Reservations", "RoomType");
            DropColumn("dbo.Reservations", "SpecialRequests");
            DropColumn("dbo.Reservations", "Date");
            DropColumn("dbo.Reservations", "ReservationDetails");
            DropColumn("dbo.Reservations", "Account");
            DropColumn("dbo.Reservations", "GroupName");
            DropColumn("dbo.Reservations", "Market");
            DropColumn("dbo.Reservations", "Source");
            DropColumn("dbo.Reservations", "FirstArrivalDate");
            DropColumn("dbo.Reservations", "LengthOfStay");
            DropColumn("dbo.Reservations", "RoomTypeID");
            DropColumn("dbo.Reservations", "PackageId");
            DropColumn("dbo.Reservations", "Status");
            DropColumn("dbo.Reservations", "ReservationNumber");
            DropColumn("dbo.Reservations", "SelectedPackageId");
            DropColumn("dbo.Reservations", "ReservationTypeId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "ReservationTypeId", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SelectedPackageId", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "ReservationNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Status", c => c.String());
            AddColumn("dbo.Reservations", "PackageId", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "LengthOfStay", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "FirstArrivalDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "Source", c => c.String());
            AddColumn("dbo.Reservations", "Market", c => c.String());
            AddColumn("dbo.Reservations", "GroupName", c => c.String());
            AddColumn("dbo.Reservations", "Account", c => c.String());
            AddColumn("dbo.Reservations", "ReservationDetails", c => c.String());
            AddColumn("dbo.Reservations", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "SpecialRequests", c => c.String());
            AddColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "NumberOfGuests", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "CheckOutDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "CheckInDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "Email", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "ReservationId", c => c.Int(nullable: false, identity: true));
            AddColumn("dbo.ReservationTypes", "Type", c => c.String());
            AddColumn("dbo.ReservationTypes", "ReservationTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationPackages", "ReservationNumber", c => c.Int(nullable: false));
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.Reservations", "ReservationPackageID", "dbo.ReservationPackages");
            DropIndex("dbo.Reservations", new[] { "ReservationPackageID" });
            DropIndex("dbo.ReservationPictures", new[] { "ReservationID" });
            DropPrimaryKey("dbo.Reservations");
            DropColumn("dbo.Reservations", "Description");
            DropColumn("dbo.Reservations", "ID");
            AddPrimaryKey("dbo.Reservations", "ReservationId");
        }
    }
}
