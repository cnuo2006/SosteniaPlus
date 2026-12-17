namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NuevoRecursoHW : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RecursosHWs",
                c => new
                    {
                        RecursoHWID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        TipoRecurso = c.Int(nullable: false),
                        Magnitudes = c.String(),
                        Ubicacion = c.Int(nullable: false),
                        Fabricante = c.String(),
                        FechaAdquisicion = c.DateTime(),
                        FechaImplantacion = c.DateTime(),
                        ObjetivoImplantacion = c.String(),
                        PalabrasClave = c.String(),
                    })
                .PrimaryKey(t => t.RecursoHWID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.RecursosHWs");
        }
    }
}
