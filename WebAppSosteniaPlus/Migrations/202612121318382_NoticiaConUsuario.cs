namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NoticiaConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Noticias", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.Noticias", "UserId");
            AddForeignKey("dbo.Noticias", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Noticias", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.Noticias", new[] { "UserId" });
            DropColumn("dbo.Noticias", "UserId");
        }
    }
}
