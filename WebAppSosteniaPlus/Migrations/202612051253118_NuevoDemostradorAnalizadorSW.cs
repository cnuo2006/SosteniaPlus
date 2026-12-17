namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NuevoDemostradorAnalizadorSW : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DemostradorAnalizadorSWs",
                c => new
                    {
                        DemostradorAnalizadorSWId = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 150),
                        Tipo = c.Int(nullable: false),
                        Descripcion = c.String(nullable: false, maxLength: 2000),
                        Objetivo = c.String(nullable: false, maxLength: 500),
                        Tecnologias = c.String(nullable: false, maxLength: 250),
                        RecursosHWAsociados = c.String(maxLength: 250),
                        Resultados = c.String(maxLength: 2000),
                        PalabrasClave = c.String(maxLength: 250),
                    })
                .PrimaryKey(t => t.DemostradorAnalizadorSWId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.DemostradorAnalizadorSWs");
        }
    }
}
