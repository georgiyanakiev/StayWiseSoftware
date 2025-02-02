namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDemoRequests : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DemoRequests",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        RequestDetails = c.String(),
                        Name = c.String(),
                        Email = c.String(),
                        Subject = c.String(),
                        Message = c.String(),
                        RequestedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.DemoRequests");
        }
    }
}
