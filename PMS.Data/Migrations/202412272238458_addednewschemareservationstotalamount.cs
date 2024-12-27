namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addednewschemareservationstotalamount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "TotalAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "TotalAmount");
        }
    }
}
