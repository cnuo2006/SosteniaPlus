namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RecursosHWConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.RecursosHWs", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.RecursosHWs", "UserId");
            AddForeignKey("dbo.RecursosHWs", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.RecursosHWs", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.RecursosHWs", new[] { "UserId" });
            DropColumn("dbo.RecursosHWs", "UserId");
        }
    }
}
