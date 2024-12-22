namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddExtraReservationColumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "ReservationNumber", c => c.String());
            AddColumn("dbo.Reservations", "RoomNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Account", c => c.String());
            AddColumn("dbo.Reservations", "LengthOfStay", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Source", c => c.String());
            AddColumn("dbo.Reservations", "ReservationStatus", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "ReservationStatus");
            DropColumn("dbo.Reservations", "Source");
            DropColumn("dbo.Reservations", "LengthOfStay");
            DropColumn("dbo.Reservations", "Account");
            DropColumn("dbo.Reservations", "RoomNumber");
            DropColumn("dbo.Reservations", "ReservationNumber");
        }
    }
}
