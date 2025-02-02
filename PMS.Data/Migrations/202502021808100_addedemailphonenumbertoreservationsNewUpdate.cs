namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedemailphonenumbertoreservationsNewUpdate : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Reservations", "PhoneNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "PhoneNumber", c => c.String());
        }
    }
}
