namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActividadConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Actividads", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Actividads", "UserId");
            AddForeignKey("dbo.Actividads", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Actividads", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Actividads", new[] { "UserId" });
            DropColumn("dbo.Actividads", "UserId");
        }
    }
}
