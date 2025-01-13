using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
using PMS.Data;
using PMS.Entities;

[assembly: OwinStartup(typeof(PMS.Startup))]
namespace PMS
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

            // Setup roles during application startup
            CreateRoles();
        }

        private void CreateRoles()
        {
            using (var context = new PMSContext())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

                if (!roleManager.RoleExists("Admin"))
                {
                    var adminRole = new IdentityRole("Admin");
                    roleManager.Create(adminRole);
                }

                if (!roleManager.RoleExists("User"))
                {
                    var userRole = new IdentityRole("User");
                    roleManager.Create(userRole);
                }

                if (!roleManager.RoleExists("Guest"))
                {
                    var userRole = new IdentityRole("Guest");
                    roleManager.Create(userRole);
                }
                // Add more roles as necessary
            }
        }
    }
}
