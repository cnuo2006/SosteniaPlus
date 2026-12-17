namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NuevoValoracion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Valoracions",
                c => new
                    {
                        ValoracionID = c.Int(nullable: false, identity: true),
                        Titulo = c.String(nullable: false, maxLength: 200),
                        TipoRecurso = c.Int(nullable: false),
                        Voto = c.Int(nullable: false),
                        Descripcion = c.String(maxLength: 300),
                    })
                .PrimaryKey(t => t.ValoracionID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Valoracions");
        }
    }
}
