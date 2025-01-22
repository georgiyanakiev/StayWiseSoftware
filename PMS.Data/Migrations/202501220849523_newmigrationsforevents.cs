namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class newmigrationsforevents : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        EventId = c.Int(nullable: false),
                        EventName = c.String(),
                        EventNumber = c.String(),
                        Type = c.String(),
                        Booker = c.String(),
                        Company = c.String(),
                        From = c.DateTime(nullable: false),
                        To = c.DateTime(nullable: false),
                        Status = c.String(),
                        Packages = c.String(),
                        Atendees = c.String(),
                        HouseAccount = c.String(),
                        HAStatus = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Events");
        }
    }
}
