namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedhousekeepingindashboard : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Housekeepings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Type = c.String(),
                        RoomNo = c.String(),
                        Building = c.String(),
                        Floor = c.String(),
                        Section = c.String(),
                        GuestStatus = c.String(),
                        RoomType = c.String(),
                        Status = c.String(),
                        Assignee = c.String(),
                        Layout = c.String(),
                        Articles = c.String(),
                        Services = c.String(),
                        Notes = c.String(),
                        housekeepingID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Housekeepings");
        }
    }
}
