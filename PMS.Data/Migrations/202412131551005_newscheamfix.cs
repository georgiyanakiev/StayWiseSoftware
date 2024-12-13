namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class newscheamfix : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ReservationPackages", "ReservationPackage_ReservationID", "dbo.ReservationPackages");
            DropForeignKey("dbo.ReservationTypes", "ReservationType_ReservationID", "dbo.ReservationTypes");
            DropForeignKey("dbo.ReservationTypes", "ReservationPackage_ReservationID", "dbo.ReservationPackages");
            DropForeignKey("dbo.Reservations", "Reservation_ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.ReservationTypes", "Reservation_ReservationID", "dbo.Reservations");
            DropForeignKey("dbo.ReservationPackagePictures", "ReservationPackage_ReservationID", "dbo.ReservationPackages");
            DropForeignKey("dbo.ReservationPackages", "ReservationType_ReservationID", "dbo.ReservationTypes");
            DropIndex("dbo.ReservationPackagePictures", new[] { "ReservationPackage_ReservationID" });
            DropIndex("dbo.ReservationPackages", new[] { "ReservationPackage_ReservationID" });
            DropIndex("dbo.ReservationTypes", new[] { "ReservationType_ReservationID" });
            DropIndex("dbo.ReservationTypes", new[] { "ReservationPackage_ReservationID" });
            DropIndex("dbo.ReservationTypes", new[] { "Reservation_ReservationID" });
            DropIndex("dbo.Reservations", new[] { "Reservation_ReservationID" });
            DropColumn("dbo.ReservationPackagePictures", "ReservationPackageID");
            DropColumn("dbo.ReservationPackages", "ReservationTypeID");
            RenameColumn(table: "dbo.ReservationPackagePictures", name: "ReservationPackage_ReservationID", newName: "ReservationPackageID");
            RenameColumn(table: "dbo.ReservationPackages", name: "ReservationType_ReservationID", newName: "ReservationTypeID");
            RenameIndex(table: "dbo.ReservationPackages", name: "IX_ReservationType_ReservationID", newName: "IX_ReservationTypeID");
            DropPrimaryKey("dbo.ReservationPackages");
            DropPrimaryKey("dbo.ReservationTypes");
            DropPrimaryKey("dbo.ReservationPictures");
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.RoomTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        RoomTypes = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            AddColumn("dbo.ReservationTypes", "ID", c => c.Int(nullable: false, identity: true));
            AddColumn("dbo.Reservations", "GuestName", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "Email", c => c.String(nullable: false));
            AddColumn("dbo.Reservations", "CheckInDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "CheckOutDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "NumberOfGuests", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SpecialRequests", c => c.String());
            AddColumn("dbo.Reservations", "FirstArrivalDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Reservations", "RoomTypeID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "PackageId", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SelectedPackageId", c => c.Int(nullable: false));
            AlterColumn("dbo.ReservationPackagePictures", "ReservationPackageID", c => c.Int(nullable: false));
            AlterColumn("dbo.ReservationPackages", "ID", c => c.Int(nullable: false, identity: true));
            AlterColumn("dbo.ReservationPictures", "ReservationID", c => c.Int(nullable: false));
            AlterColumn("dbo.ReservationPictures", "ID", c => c.Int(nullable: false, identity: true));
            AlterColumn("dbo.Reservations", "RoomType", c => c.String(nullable: false));
            AlterColumn("dbo.Reservations", "Date", c => c.DateTime(nullable: false));
            AddPrimaryKey("dbo.ReservationPackages", "ID");
            AddPrimaryKey("dbo.ReservationTypes", "ID");
            AddPrimaryKey("dbo.ReservationPictures", "ID");
            CreateIndex("dbo.ReservationPackagePictures", "ReservationPackageID");
            AddForeignKey("dbo.ReservationPackagePictures", "ReservationPackageID", "dbo.ReservationPackages", "ID", cascadeDelete: true);
            AddForeignKey("dbo.ReservationPackages", "ReservationTypeID", "dbo.ReservationTypes", "ID");
            DropColumn("dbo.ReservationPackages", "ReservationID");
            DropColumn("dbo.ReservationPackages", "SearchTerm");
            DropColumn("dbo.ReservationPackages", "ReservationDetails");
            DropColumn("dbo.ReservationPackages", "RoomType");
            DropColumn("dbo.ReservationPackages", "RoomPackage");
            DropColumn("dbo.ReservationPackages", "Date");
            DropColumn("dbo.ReservationPackages", "Status");
            DropColumn("dbo.ReservationPackages", "ReservationPackage_ReservationID");
            DropColumn("dbo.ReservationTypes", "ReservationID");
            DropColumn("dbo.ReservationTypes", "ReservationNumber");
            DropColumn("dbo.ReservationTypes", "LengthofStay");
            DropColumn("dbo.ReservationTypes", "Date");
            DropColumn("dbo.ReservationTypes", "Status");
            DropColumn("dbo.ReservationTypes", "ReservationDetails");
            DropColumn("dbo.ReservationTypes", "RoomType");
            DropColumn("dbo.ReservationTypes", "RoomPackage");
            DropColumn("dbo.ReservationTypes", "ReservationType_ReservationID");
            DropColumn("dbo.ReservationTypes", "ReservationPackage_ReservationID");
            DropColumn("dbo.ReservationTypes", "Reservation_ReservationID");
            DropColumn("dbo.Reservations", "FirstArrival");
            DropColumn("dbo.Reservations", "FeePerNight");
            DropColumn("dbo.Reservations", "Description");
            DropColumn("dbo.Reservations", "RoomNumber");
            DropColumn("dbo.Reservations", "RoomPackage");
            DropColumn("dbo.Reservations", "ReservationPackageID");
            DropColumn("dbo.Reservations", "NoOfRoom");
            DropColumn("dbo.Reservations", "ReservationTypeID");
            DropColumn("dbo.Reservations", "SearchTerm");
            DropColumn("dbo.Reservations", "ID");
            DropColumn("dbo.Reservations", "Reservation_ReservationID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Reservations", "Reservation_ReservationID", c => c.Int());
            AddColumn("dbo.Reservations", "ID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "SearchTerm", c => c.String());
            AddColumn("dbo.Reservations", "ReservationTypeID", c => c.Int());
            AddColumn("dbo.Reservations", "NoOfRoom", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "ReservationPackageID", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "RoomPackage", c => c.String());
            AddColumn("dbo.Reservations", "RoomNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Reservations", "Description", c => c.String());
            AddColumn("dbo.Reservations", "FeePerNight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Reservations", "FirstArrival", c => c.DateTime());
            AddColumn("dbo.ReservationTypes", "Reservation_ReservationID", c => c.Int());
            AddColumn("dbo.ReservationTypes", "ReservationPackage_ReservationID", c => c.Int());
            AddColumn("dbo.ReservationTypes", "ReservationType_ReservationID", c => c.Int());
            AddColumn("dbo.ReservationTypes", "RoomPackage", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationTypes", "RoomType", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationTypes", "ReservationDetails", c => c.String());
            AddColumn("dbo.ReservationTypes", "Status", c => c.String());
            AddColumn("dbo.ReservationTypes", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.ReservationTypes", "LengthofStay", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationTypes", "ReservationNumber", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationTypes", "ReservationID", c => c.Int(nullable: false, identity: true));
            AddColumn("dbo.ReservationPackages", "ReservationPackage_ReservationID", c => c.Int());
            AddColumn("dbo.ReservationPackages", "Status", c => c.String());
            AddColumn("dbo.ReservationPackages", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.ReservationPackages", "RoomPackage", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationPackages", "RoomType", c => c.Int(nullable: false));
            AddColumn("dbo.ReservationPackages", "ReservationDetails", c => c.String());
            AddColumn("dbo.ReservationPackages", "SearchTerm", c => c.String());
            AddColumn("dbo.ReservationPackages", "ReservationID", c => c.Int(nullable: false, identity: true));
            DropForeignKey("dbo.ReservationPackages", "ReservationTypeID", "dbo.ReservationTypes");
            DropForeignKey("dbo.ReservationPackagePictures", "ReservationPackageID", "dbo.ReservationPackages");
            DropIndex("dbo.ReservationPackagePictures", new[] { "ReservationPackageID" });
            DropPrimaryKey("dbo.ReservationPictures");
            DropPrimaryKey("dbo.ReservationTypes");
            DropPrimaryKey("dbo.ReservationPackages");
            AlterColumn("dbo.Reservations", "Date", c => c.DateTime());
            AlterColumn("dbo.Reservations", "RoomType", c => c.String());
            AlterColumn("dbo.ReservationPictures", "ID", c => c.Int(nullable: false));
            AlterColumn("dbo.ReservationPictures", "ReservationID", c => c.Int(nullable: false, identity: true));
            AlterColumn("dbo.ReservationPackages", "ID", c => c.Int(nullable: false));
            AlterColumn("dbo.ReservationPackagePictures", "ReservationPackageID", c => c.Int());
            DropColumn("dbo.Reservations", "SelectedPackageId");
            DropColumn("dbo.Reservations", "PackageId");
            DropColumn("dbo.Reservations", "RoomTypeID");
            DropColumn("dbo.Reservations", "FirstArrivalDate");
            DropColumn("dbo.Reservations", "SpecialRequests");
            DropColumn("dbo.Reservations", "NumberOfGuests");
            DropColumn("dbo.Reservations", "CheckOutDate");
            DropColumn("dbo.Reservations", "CheckInDate");
            DropColumn("dbo.Reservations", "Email");
            DropColumn("dbo.Reservations", "GuestName");
            DropColumn("dbo.ReservationTypes", "ID");
            DropTable("dbo.RoomTypes");
            DropTable("dbo.Packages");
            AddPrimaryKey("dbo.ReservationPictures", "ReservationID");
            AddPrimaryKey("dbo.ReservationTypes", "ReservationID");
            AddPrimaryKey("dbo.ReservationPackages", "ReservationID");
            RenameIndex(table: "dbo.ReservationPackages", name: "IX_ReservationTypeID", newName: "IX_ReservationType_ReservationID");
            RenameColumn(table: "dbo.ReservationPackages", name: "ReservationTypeID", newName: "ReservationType_ReservationID");
            RenameColumn(table: "dbo.ReservationPackagePictures", name: "ReservationPackageID", newName: "ReservationPackage_ReservationID");
            AddColumn("dbo.ReservationPackages", "ReservationTypeID", c => c.Int());
            AddColumn("dbo.ReservationPackagePictures", "ReservationPackageID", c => c.Int(nullable: false));
            CreateIndex("dbo.Reservations", "Reservation_ReservationID");
            CreateIndex("dbo.ReservationTypes", "Reservation_ReservationID");
            CreateIndex("dbo.ReservationTypes", "ReservationPackage_ReservationID");
            CreateIndex("dbo.ReservationTypes", "ReservationType_ReservationID");
            CreateIndex("dbo.ReservationPackages", "ReservationPackage_ReservationID");
            CreateIndex("dbo.ReservationPackagePictures", "ReservationPackage_ReservationID");
            AddForeignKey("dbo.ReservationPackages", "ReservationType_ReservationID", "dbo.ReservationTypes", "ReservationID");
            AddForeignKey("dbo.ReservationPackagePictures", "ReservationPackage_ReservationID", "dbo.ReservationPackages", "ReservationID");
            AddForeignKey("dbo.ReservationTypes", "Reservation_ReservationID", "dbo.Reservations", "ReservationID");
            AddForeignKey("dbo.Reservations", "Reservation_ReservationID", "dbo.Reservations", "ReservationID");
            AddForeignKey("dbo.ReservationTypes", "ReservationPackage_ReservationID", "dbo.ReservationPackages", "ReservationID");
            AddForeignKey("dbo.ReservationTypes", "ReservationType_ReservationID", "dbo.ReservationTypes", "ReservationID");
            AddForeignKey("dbo.ReservationPackages", "ReservationPackage_ReservationID", "dbo.ReservationPackages", "ReservationID");
        }
    }
}
