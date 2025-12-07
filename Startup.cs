using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ShopElectronic.Startup))]
namespace ShopElectronic
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
