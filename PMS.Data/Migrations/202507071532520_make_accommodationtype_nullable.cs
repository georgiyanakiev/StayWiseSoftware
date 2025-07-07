using System;
using System.Data.Entity.Migrations;

namespace PMS.Data.Migrations
{
    public partial class make_accommodationtype_nullable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Accommodations", "AccommodationTypeID", c => c.Int());
            AlterColumn("dbo.Reservations", "Adults", c => c.Int());
            AlterColumn("dbo.Reservations", "Children", c => c.Int());
            CreateIndex("dbo.Accommodations", "AccommodationTypeID");
            AddForeignKey("dbo.Accommodations", "AccommodationTypeID", "dbo.AccommodationTypes", "ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Accommodations", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropIndex("dbo.Accommodations", new[] { "AccommodationTypeID" });
            AlterColumn("dbo.Reservations", "Children", c => c.Int(nullable: false));
            AlterColumn("dbo.Reservations", "Adults", c => c.Int(nullable: false));
            DropColumn("dbo.Accommodations", "AccommodationTypeID");
        }
    }
}
