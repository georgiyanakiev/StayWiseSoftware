using System;
using PMS.Data;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using System.Web.Routing;
using System.Configuration;
using System.Web.Optimization;
using System.Collections.Generic;

namespace PMS
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //Database.SetInitializer<PMSContext>(null);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString =
            Environment.GetEnvironmentVariable("SQLAZURECONNSTR_DefaultConnection");
        }
    }
}
