namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DemostradorAnalizadorSWConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DemostradorAnalizadorSWs", "UserId", c => c.String(maxLength: 128));
            CreateIndex("dbo.DemostradorAnalizadorSWs", "UserId");
            AddForeignKey("dbo.DemostradorAnalizadorSWs", "UserId", "dbo.AspNetUsers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DemostradorAnalizadorSWs", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.DemostradorAnalizadorSWs", new[] { "UserId" });
            DropColumn("dbo.DemostradorAnalizadorSWs", "UserId");
        }
    }
}
