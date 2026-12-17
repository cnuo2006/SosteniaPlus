namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TFTConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TFTs", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.TFTs", "UserId");
            AddForeignKey("dbo.TFTs", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TFTs", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.TFTs", new[] { "UserId" });
            DropColumn("dbo.TFTs", "UserId");
        }
    }
}
