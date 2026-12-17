namespace WebAppSosteniaPlus.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NuevoTFT : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TFTs",
                c => new
                    {
                        TFTId = c.Int(nullable: false, identity: true),
                        Titulo = c.String(nullable: false, maxLength: 250),
                        Tipo = c.Int(nullable: false),
                        AutorDirectores = c.String(nullable: false, maxLength: 250),
                        Anio = c.Int(nullable: false),
                        Resumen = c.String(nullable: false, maxLength: 2000),
                        PalabrasClave = c.String(maxLength: 250),
                        Url = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.TFTId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.TFTs");
        }
    }
}
