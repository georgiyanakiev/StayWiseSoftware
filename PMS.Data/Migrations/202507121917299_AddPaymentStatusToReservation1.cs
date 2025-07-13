using System;
using System.Data.Entity.Migrations;

namespace PMS.Data.Migrations
{
    public partial class AddPaymentStatusToReservation1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "PaymentIntentId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "PaymentIntentId");
        }
    }
}
