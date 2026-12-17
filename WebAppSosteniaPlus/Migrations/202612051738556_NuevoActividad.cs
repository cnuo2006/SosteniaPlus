namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NuevoActividad : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Actividads",
                c => new
                    {
                        ActividadID = c.Int(nullable: false, identity: true),
                        Titulo = c.String(nullable: false),
                        Tipo = c.Int(nullable: false),
                        Proposito = c.String(),
                        Destinatarios = c.String(),
                        RequisitosAsistencia = c.String(),
                        Fecha = c.DateTime(nullable: false),
                        Url = c.String(),
                    })
                .PrimaryKey(t => t.ActividadID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Actividads");
        }
    }
}
