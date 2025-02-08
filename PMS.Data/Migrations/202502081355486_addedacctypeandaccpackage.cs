namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addedacctypeandaccpackage : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Reservations", "AccommodationTypeID", c => c.Int());
            CreateIndex("dbo.Reservations", "AccommodationPackageID");
            AddForeignKey("dbo.Reservations", "AccommodationPackageID", "dbo.AccommodationPackages", "ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservations", "AccommodationPackageID", "dbo.AccommodationPackages");
            DropIndex("dbo.Reservations", new[] { "AccommodationPackageID" });
            DropColumn("dbo.Reservations", "AccommodationTypeID");
        }
    }
}
