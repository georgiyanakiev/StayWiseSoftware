using System;
using System.Data.Entity.Migrations;

namespace PMS.Data.Migrations
{
    public partial class addedaccomodationtypeaccommodationstohousekeeping : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Housekeepings", "CreatedOn");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Housekeepings", "CreatedOn", c => c.DateTime(nullable: false));
        }
    }
}
