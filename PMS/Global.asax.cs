using Stripe;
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
            StripeConfiguration.ApiKey = "sk_test_51R4uwqANFbji4FfV6QpmclVQpCzBmgHCMRsAnpM4HrtgDzJYW9gWe0BiEB4J6g5qxRWmNBp0YwyjtbH8J3Ce4lAV00JXPFhcFm";// Your secret key
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);      
        }
    }
}
