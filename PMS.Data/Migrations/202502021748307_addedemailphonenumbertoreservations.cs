namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedemailphonenumbertoreservations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "Email", c => c.String());
            AddColumn("dbo.Reservations", "PhoneNumber", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Reservations", "PhoneNumber");
            DropColumn("dbo.Reservations", "Email");
        }
    }
}
