namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPaymentStatusToReservation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "PaymentStatus", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "PaymentStatus");
        }
    }
}
