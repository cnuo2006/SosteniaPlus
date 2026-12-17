namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ValoracionConUsuario : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Valoracions", "RecursoID", c => c.Int(nullable: false));
            AddColumn("dbo.Valoracions", "UserId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Valoracions", "UserId");
            DropColumn("dbo.Valoracions", "RecursoID");
        }
    }
}
