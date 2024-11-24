namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewFieldToReservationNew : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ReservationTypes", "ReservationTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "ReservationNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SelectedPackageId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "SelectedPackageId");
            DropColumn("dbo.Reservations", "ReservationNumber");
            DropColumn("dbo.ReservationTypes", "ReservationTypeID");
        }
    }
}
