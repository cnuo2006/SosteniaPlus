
using System.Data.Entity;
using System.Data.Entity.Hierarchy;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity.Migrations;

namespace WebAppSosteniaPlus.Models
{
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(
                this,
                DefaultAuthenticationTypes.ApplicationCookie
            );

            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        static ApplicationDbContext()
        {
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public DbSet<RecursosHW> RecursosHWs { get; set; }

        public DbSet<TFT> TFTs { get; set; }

        public DbSet<DemostradorAnalizadorSW> DemostradorAnalizadorSWs { get; set; }

        public DbSet<Actividad> Actividads { get; set; }

        public DbSet<Video> Videos { get; set; }

        public DbSet<Noticia> Noticias { get; set; }

        public System.Data.Entity.DbSet<WebAppSosteniaPlus.Models.Valoracion> Valoracions { get; set; }
    }
}