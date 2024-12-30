namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedpaymentmethodreservations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "PaymentMethod", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "PaymentMethod");
        }
    }
}
