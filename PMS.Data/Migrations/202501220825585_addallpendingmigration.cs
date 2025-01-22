namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addallpendingmigration : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Events");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Event = c.String(),
                        EventNumber = c.String(),
                        Type = c.String(),
                        Booker = c.String(),
                        Company = c.String(),
                        From = c.String(),
                        To = c.String(),
                        Status = c.String(),
                        Packages = c.String(),
                        Atendees = c.String(),
                        HouseAccount = c.String(),
                        HAStatus = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
        }
    }
}
