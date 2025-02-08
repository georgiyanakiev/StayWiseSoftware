namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class newschemaacctypespackages : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Reservations", "AccommodationTypeID");
            AddForeignKey("dbo.Reservations", "AccommodationTypeID", "dbo.AccommodationTypes", "ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservations", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropIndex("dbo.Reservations", new[] { "AccommodationTypeID" });
        }
    }
}
