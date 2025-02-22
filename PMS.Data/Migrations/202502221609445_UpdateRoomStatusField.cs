namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateRoomStatusField : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Housekeepings", "RoomStatus_ID", "dbo.RoomStatus");
            DropForeignKey("dbo.Reservations", "RoomStatus_ID", "dbo.RoomStatus");
            DropIndex("dbo.Housekeepings", new[] { "RoomStatus_ID" });
            DropIndex("dbo.Reservations", new[] { "RoomStatus_ID" });
            AddColumn("dbo.Housekeepings", "RoomStatus", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomStatus", c => c.Int(nullable: false));
            DropColumn("dbo.Housekeepings", "RoomStatus_ID");
            DropColumn("dbo.Reservations", "RoomStatus_ID");
            DropTable("dbo.RoomStatus");
        }
        
        public override void Down()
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
            AddColumn("dbo.Housekeepings", "RoomStatus_ID", c => c.Int());
            DropColumn("dbo.Reservations", "RoomStatus");
            DropColumn("dbo.Housekeepings", "RoomStatus");
            CreateIndex("dbo.Reservations", "RoomStatus_ID");
            CreateIndex("dbo.Housekeepings", "RoomStatus_ID");
            AddForeignKey("dbo.Reservations", "RoomStatus_ID", "dbo.RoomStatus", "ID");
            AddForeignKey("dbo.Housekeepings", "RoomStatus_ID", "dbo.RoomStatus", "ID");
        }
    }
}
