namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccommodationPackagePictures",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AccommodationPackageID = c.Int(nullable: false),
                        PictureID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Pictures", t => t.PictureID, cascadeDelete: true)
                .ForeignKey("dbo.AccommodationPackages", t => t.AccommodationPackageID, cascadeDelete: true)
                .Index(t => t.AccommodationPackageID)
                .Index(t => t.PictureID);
            
            CreateTable(
                "dbo.Pictures",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        URL = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.AccommodationPackages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AccommodationTypeID = c.Int(),
                        Name = c.String(),
                        NoOfRoom = c.Int(nullable: false),
                        FeePerNight = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AccommodationTypes", t => t.AccommodationTypeID)
                .Index(t => t.AccommodationTypeID);
            
            CreateTable(
                "dbo.AccommodationTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.AccommodationPictures",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AccommodationID = c.Int(nullable: false),
                        PictureID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Pictures", t => t.PictureID, cascadeDelete: true)
                .ForeignKey("dbo.Accommodations", t => t.AccommodationID, cascadeDelete: true)
                .Index(t => t.AccommodationID)
                .Index(t => t.PictureID);
            
            CreateTable(
                "dbo.Accommodations",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AccommodationPackageID = c.Int(nullable: false),
                        Name = c.String(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AccommodationPackages", t => t.AccommodationPackageID, cascadeDelete: true)
                .Index(t => t.AccommodationPackageID);
            
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AccommodationID = c.Int(nullable: false),
                        FromDate = c.DateTime(nullable: false),
                        Duration = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Accommodations", t => t.AccommodationID, cascadeDelete: true)
                .Index(t => t.AccommodationID);
            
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
                        RoomStatus = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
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
                        ReservationPackageID = c.Int(nullable: false),
                        Name = c.String(),
                        CheckInDate = c.DateTime(nullable: false),
                        CheckOutDate = c.DateTime(nullable: false),
                        ReservationNumber = c.String(),
                        RoomNumber = c.Int(nullable: false),
                        Account = c.String(),
                        LengthOfStay = c.Int(nullable: false),
                        Source = c.String(),
                        ReservationStatus = c.String(),
                        Description = c.String(),
                        FeePerNight = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Adults = c.Int(nullable: false),
                        Children = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(),
                        Email = c.String(),
                        PhoneNumber = c.String(),
                        AccommodationID = c.Int(),
                        AccommodationPackageID = c.Int(),
                        AccommodationTypeID = c.Int(),
                        RoomStatus = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Accommodations", t => t.AccommodationID)
                .ForeignKey("dbo.AccommodationPackages", t => t.AccommodationPackageID)
                .ForeignKey("dbo.AccommodationTypes", t => t.AccommodationTypeID)
                .ForeignKey("dbo.ReservationPackages", t => t.ReservationPackageID, cascadeDelete: true)
                .Index(t => t.ReservationPackageID)
                .Index(t => t.AccommodationID)
                .Index(t => t.AccommodationPackageID)
                .Index(t => t.AccommodationTypeID);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.RoomTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        RoomTypes = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Tasks",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TaskName = c.String(),
                        TaskNumber = c.String(),
                        Priority = c.String(),
                        Status = c.String(),
                        Assignee = c.String(),
                        Deadline = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false),
                        PasswordHash = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                        FullName = c.String(),
                        Country = c.String(),
                        City = c.String(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.ReservationPictures", "ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.Reservations", "ReservationPackageID", "dbo.ReservationPackages");
            DropForeignKey("dbo.Reservations", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropForeignKey("dbo.Reservations", "AccommodationPackageID", "dbo.AccommodationPackages");
            DropForeignKey("dbo.Reservations", "AccommodationID", "dbo.Accommodations");
            DropForeignKey("dbo.ReservationPictures", "PictureID", "dbo.Pictures");
            DropForeignKey("dbo.ReservationPackages", "ReservationTypeID", "dbo.ReservationTypes");
            DropForeignKey("dbo.ReservationPackagePictures", "ReservationPackageID", "dbo.ReservationPackages");
            DropForeignKey("dbo.ReservationPackagePictures", "PictureID", "dbo.Pictures");
            DropForeignKey("dbo.Bookings", "AccommodationID", "dbo.Accommodations");
            DropForeignKey("dbo.AccommodationPictures", "AccommodationID", "dbo.Accommodations");
            DropForeignKey("dbo.Accommodations", "AccommodationPackageID", "dbo.AccommodationPackages");
            DropForeignKey("dbo.AccommodationPictures", "PictureID", "dbo.Pictures");
            DropForeignKey("dbo.AccommodationPackages", "AccommodationTypeID", "dbo.AccommodationTypes");
            DropForeignKey("dbo.AccommodationPackagePictures", "AccommodationPackageID", "dbo.AccommodationPackages");
            DropForeignKey("dbo.AccommodationPackagePictures", "PictureID", "dbo.Pictures");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Reservations", new[] { "AccommodationTypeID" });
            DropIndex("dbo.Reservations", new[] { "AccommodationPackageID" });
            DropIndex("dbo.Reservations", new[] { "AccommodationID" });
            DropIndex("dbo.Reservations", new[] { "ReservationPackageID" });
            DropIndex("dbo.ReservationPictures", new[] { "PictureID" });
            DropIndex("dbo.ReservationPictures", new[] { "ReservationID" });
            DropIndex("dbo.ReservationPackages", new[] { "ReservationTypeID" });
            DropIndex("dbo.ReservationPackagePictures", new[] { "PictureID" });
            DropIndex("dbo.ReservationPackagePictures", new[] { "ReservationPackageID" });
            DropIndex("dbo.Bookings", new[] { "AccommodationID" });
            DropIndex("dbo.Accommodations", new[] { "AccommodationPackageID" });
            DropIndex("dbo.AccommodationPictures", new[] { "PictureID" });
            DropIndex("dbo.AccommodationPictures", new[] { "AccommodationID" });
            DropIndex("dbo.AccommodationPackages", new[] { "AccommodationTypeID" });
            DropIndex("dbo.AccommodationPackagePictures", new[] { "PictureID" });
            DropIndex("dbo.AccommodationPackagePictures", new[] { "AccommodationPackageID" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.Users");
            DropTable("dbo.Tasks");
            DropTable("dbo.RoomTypes");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Reservations");
            DropTable("dbo.ReservationPictures");
            DropTable("dbo.ReservationTypes");
            DropTable("dbo.ReservationPackages");
            DropTable("dbo.ReservationPackagePictures");
            DropTable("dbo.Packages");
            DropTable("dbo.Housekeepings");
            DropTable("dbo.Events");
            DropTable("dbo.DemoRequests");
            DropTable("dbo.Bookings");
            DropTable("dbo.Accommodations");
            DropTable("dbo.AccommodationPictures");
            DropTable("dbo.AccommodationTypes");
            DropTable("dbo.AccommodationPackages");
            DropTable("dbo.Pictures");
            DropTable("dbo.AccommodationPackagePictures");
        }
    }
}
