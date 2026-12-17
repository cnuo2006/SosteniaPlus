namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class NuevoVideo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Videos",
                c => new
                {
                    VideoId = c.Int(nullable: false, identity: true),
                    Titulo = c.String(nullable: false),
                    Autores = c.String(nullable: false),
                    PalabrasClave = c.String(nullable: false),
                    Resumen = c.String(nullable: false),
                    Duracion = c.Int(nullable: false),
                    Url = c.String(nullable: false),
                    Fecha = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.VideoId);

        }

        public override void Down()
        {
            DropTable("dbo.Videos");
        }
    }
}