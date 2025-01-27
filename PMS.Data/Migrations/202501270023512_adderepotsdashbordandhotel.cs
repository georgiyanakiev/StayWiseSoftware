namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class adderepotsdashbordandhotel : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Accommodations", "Status");
            DropColumn("dbo.Reservations", "Bookings");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "Bookings", c => c.DateTimeOffset(precision: 7));
            AddColumn("dbo.Accommodations", "Status", c => c.String());
        }
    }
}
