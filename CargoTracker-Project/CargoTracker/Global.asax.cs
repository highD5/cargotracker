using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace CargoTracker
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            Application["ConnectionString"] = DataAccessLayer.Repository.GlobalVariables.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["RequestConnection"].ToString();

            //to get data on application load from dt of country state city
            Application["dtCountry"] = DataAccessLayer.Repository.PostLogin.CommonRepo.getCountryOnly("country");

            //to get data on application load from dt of state state city
            Application["dtState"] = DataAccessLayer.Repository.PostLogin.CommonRepo.getStateOnly("state");

            Application["dtCity"] = DataAccessLayer.Repository.PostLogin.CommonRepo.getCityOnly("city");
        }
    }
}
