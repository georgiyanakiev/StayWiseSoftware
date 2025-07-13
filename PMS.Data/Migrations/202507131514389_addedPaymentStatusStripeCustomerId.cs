namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedPaymentStatusStripeCustomerId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "PaymentDate", c => c.DateTime());
            AddColumn("dbo.Reservations", "StripeCustomerId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "StripeCustomerId");
            DropColumn("dbo.Reservations", "PaymentDate");
        }
    }
}
