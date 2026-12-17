namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NoticiaConUsuario1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Videos", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Videos", "UserId");
            AddForeignKey("dbo.Videos", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Videos", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Videos", new[] { "UserId" });
            DropColumn("dbo.Videos", "UserId");
        }
    }
}
