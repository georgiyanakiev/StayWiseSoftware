namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewFieldToReservation : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.Reservations", "Reservations_ReservationId", "dbo.Reservations");
            DropIndex("dbo.ReservationPictures", new[] { "ReservationID" });
            DropIndex("dbo.Reservations", new[] { "Reservations_ReservationId" });
            AddColumn("dbo.Reservations", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "ReservationDetails", c => c.String());
            AddColumn("dbo.Reservations", "Name", c => c.String());
            AlterColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false));
            AlterColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false));
            AlterColumn("dbo.Reservations", "SpecialRequests", c => c.String());
            DropColumn("dbo.Reservations", "Reservations_ReservationId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "Reservations_ReservationId", c => c.Int());
            AlterColumn("dbo.Reservations", "SpecialRequests", c => c.String(maxLength: 500));
            AlterColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false, maxLength: 100));
            DropColumn("dbo.Reservations", "Name");
            DropColumn("dbo.Reservations", "ReservationDetails");
            DropColumn("dbo.Reservations", "Date");
            CreateIndex("dbo.Reservations", "Reservations_ReservationId");
            CreateIndex("dbo.ReservationPictures", "ReservationID");
            AddForeignKey("dbo.Reservations", "Reservations_ReservationId", "dbo.Reservations", "ReservationId");
            AddForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations", "ReservationId", cascadeDelete: true);
        }
    }
}
