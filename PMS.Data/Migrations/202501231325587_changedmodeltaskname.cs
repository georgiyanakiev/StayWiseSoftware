namespace PMS.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class changedmodeltaskname : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tasks", "TaskName", c => c.String());
            DropColumn("dbo.Tasks", "Tasks");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tasks", "Tasks", c => c.String());
            DropColumn("dbo.Tasks", "TaskName");
        }
    }
}
