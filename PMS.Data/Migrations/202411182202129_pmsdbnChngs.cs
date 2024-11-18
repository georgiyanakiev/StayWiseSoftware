namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class pmsdbnChngs : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AccommodationPackages", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropIndex("dbo.AccommodationPackages", new[] { "AccommodationTypeID" });
            CreateTable(
                "dbo.ReservationPackagePictures",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ReservationPackageID = c.Int(nullable: false),
                        PictureID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Pictures", t => t.PictureID, cascadeDelete: true)
                .ForeignKey("dbo.ReservationPackages", t => t.ReservationPackageID, cascadeDelete: true)
                .Index(t => t.ReservationPackageID)
                .Index(t => t.PictureID);
            
            CreateTable(
                "dbo.ReservationPackages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ReservationTypeID = c.Int(),
                        Name = c.String(),
                        NoOfRoom = c.Int(nullable: false),
                        ReservationNumber = c.Int(nullable: false),
                        FeePerNight = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.ReservationTypes", t => t.ReservationTypeID)
                .Index(t => t.ReservationTypeID);
            
            CreateTable(
                "dbo.ReservationTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Type = c.String(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.ReservationPictures",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ReservationID = c.Int(nullable: false),
                        PictureID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Pictures", t => t.PictureID, cascadeDelete: true)
                .ForeignKey("dbo.Reservations", t => t.ReservationID, cascadeDelete: true)
                .Index(t => t.ReservationID)
                .Index(t => t.PictureID);
            
            CreateTable(
                "dbo.Reservations",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ReservationID = c.Int(nullable: false),
                        Name = c.String(),
                        ReservationNumber = c.Int(nullable: false),
                        FromDate = c.DateTime(nullable: false),
                        ToDate = c.DateTime(nullable: false),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Reservations", t => t.ReservationID)
                .Index(t => t.ReservationID);
            
            AlterColumn("dbo.AccommodationPackages", "AccommodationTypeID", c => c.Int());
            CreateIndex("dbo.AccommodationPackages", "AccommodationTypeID");
            AddForeignKey("dbo.AccommodationPackages", "AccommodationTypeID", "dbo.AccommodationTypes", "ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AccommodationPackages", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropForeignKey("dbo.Reservations", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.ReservationPictures", "PictureID", "dbo.Pictures");
            DropForeignKey("dbo.ReservationPackages", "ReservationTypeID", "dbo.ReservationTypes");
            DropForeignKey("dbo.ReservationPackagePictures", "ReservationPackageID", "dbo.ReservationPackages");
            DropForeignKey("dbo.ReservationPackagePictures", "PictureID", "dbo.Pictures");
            DropIndex("dbo.Reservations", new[] { "ReservationID" });
            DropIndex("dbo.ReservationPictures", new[] { "PictureID" });
            DropIndex("dbo.ReservationPictures", new[] { "ReservationID" });
            DropIndex("dbo.ReservationPackages", new[] { "ReservationTypeID" });
            DropIndex("dbo.ReservationPackagePictures", new[] { "PictureID" });
            DropIndex("dbo.ReservationPackagePictures", new[] { "ReservationPackageID" });
            DropIndex("dbo.AccommodationPackages", new[] { "AccommodationTypeID" });
            AlterColumn("dbo.AccommodationPackages", "AccommodationTypeID", c => c.Int(nullable: false));
            DropTable("dbo.Reservations");
            DropTable("dbo.ReservationPictures");
            DropTable("dbo.ReservationTypes");
            DropTable("dbo.ReservationPackages");
            DropTable("dbo.ReservationPackagePictures");
            CreateIndex("dbo.AccommodationPackages", "AccommodationTypeID");
            AddForeignKey("dbo.AccommodationPackages", "AccommodationTypeID", "dbo.AccommodationTypes", "ID", cascadeDelete: true);
        }
    }
}
