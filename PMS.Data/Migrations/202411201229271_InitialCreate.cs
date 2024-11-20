namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Reservations", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropIndex("dbo.Reservations", new[] { "ReservationID" });
            DropPrimaryKey("dbo.Reservations");
            AddColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.Reservations", "Email", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "CheckInDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "CheckOutDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "NumberOfGuests", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.Reservations", "SpecialRequests", c => c.String(maxLength: 500));
            AddColumn("dbo.Reservations", "Reservations_ReservationId", c => c.Int());
            AlterColumn("dbo.Reservations", "ReservationId", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Reservations", "ReservationId");
            CreateIndex("dbo.Reservations", "Reservations_ReservationId");
            AddForeignKey("dbo.Reservations", "Reservations_ReservationId", "dbo.Reservations", "ReservationId");
            AddForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations", "ReservationId", cascadeDelete: true);
            DropColumn("dbo.Reservations", "ID");
            DropColumn("dbo.Reservations", "Name");
            DropColumn("dbo.Reservations", "ReservationNumber");
            DropColumn("dbo.Reservations", "FromDate");
            DropColumn("dbo.Reservations", "ToDate");
            DropColumn("dbo.Reservations", "Description");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "Description", c => c.String());
            AddColumn("dbo.Reservations", "ToDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "FromDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "ReservationNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Name", c => c.String());
            AddColumn("dbo.Reservations", "ID", c => c.Int(nullable: false, identity: true));
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.Reservations", "Reservations_ReservationId", "dbo.Reservations");
            DropIndex("dbo.Reservations", new[] { "Reservations_ReservationId" });
            DropPrimaryKey("dbo.Reservations");
            AlterColumn("dbo.Reservations", "ReservationId", c => c.Int(nullable: false));
            DropColumn("dbo.Reservations", "Reservations_ReservationId");
            DropColumn("dbo.Reservations", "SpecialRequests");
            DropColumn("dbo.Reservations", "RoomType");
            DropColumn("dbo.Reservations", "NumberOfGuests");
            DropColumn("dbo.Reservations", "CheckOutDate");
            DropColumn("dbo.Reservations", "CheckInDate");
            DropColumn("dbo.Reservations", "Email");
            DropColumn("dbo.Reservations", "GuestName");
            AddPrimaryKey("dbo.Reservations", "ID");
            CreateIndex("dbo.Reservations", "ReservationID");
            AddForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations", "ID", cascadeDelete: true);
            AddForeignKey("dbo.Reservations", "ReservationID", "dbo.Reservations", "ID");
        }
    }
}
