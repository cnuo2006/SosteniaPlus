using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebAppSosteniaPlus.Startup))]
namespace WebAppSosteniaPlus
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
