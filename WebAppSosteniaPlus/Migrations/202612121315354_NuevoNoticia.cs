namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class NuevoNoticia : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Noticias",
                c => new
                {
                    NoticiaId = c.Int(nullable: false, identity: true),
                    Titulo = c.String(nullable: false),
                    Texto = c.String(nullable: false),
                    Autor = c.String(nullable: false),
                    PalabrasClave = c.String(),
                    Fecha = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.NoticiaId);

        }

        public override void Down()
        {
            DropTable("dbo.Noticias");
        }
    }
}
