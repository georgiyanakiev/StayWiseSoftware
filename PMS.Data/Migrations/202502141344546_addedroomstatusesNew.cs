namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedroomstatusesNew : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RoomStatus",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            AddColumn("dbo.Reservations", "RoomStatus_ID", c => c.Int());
            CreateIndex("dbo.Reservations", "RoomStatus_ID");
            AddForeignKey("dbo.Reservations", "RoomStatus_ID", "dbo.RoomStatus", "ID");
            DropColumn("dbo.Reservations", "RoomStatus");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "RoomStatus", c => c.String());
            DropForeignKey("dbo.Reservations", "RoomStatus_ID", "dbo.RoomStatus");
            DropIndex("dbo.Reservations", new[] { "RoomStatus_ID" });
            DropColumn("dbo.Reservations", "RoomStatus_ID");
            DropTable("dbo.RoomStatus");
        }
    }
}
