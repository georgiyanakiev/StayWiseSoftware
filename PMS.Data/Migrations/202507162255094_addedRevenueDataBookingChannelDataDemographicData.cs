namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedRevenueDataBookingChannelDataDemographicData : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Reservations", "HasCardDetails");
            DropColumn("dbo.Reservations", "StripePaymentMethodId");
            DropColumn("dbo.Reservations", "CardBrand");
            DropColumn("dbo.Reservations", "CardLast4");
            DropColumn("dbo.Reservations", "CardExpMonth");
            DropColumn("dbo.Reservations", "CardExpYear");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "CardExpYear", c => c.Long(nullable: false));
            AddColumn("dbo.Reservations", "CardExpMonth", c => c.Long(nullable: false));
            AddColumn("dbo.Reservations", "CardLast4", c => c.String());
            AddColumn("dbo.Reservations", "CardBrand", c => c.String());
            AddColumn("dbo.Reservations", "StripePaymentMethodId", c => c.String());
            AddColumn("dbo.Reservations", "HasCardDetails", c => c.Boolean(nullable: false));
        }
    }
}
