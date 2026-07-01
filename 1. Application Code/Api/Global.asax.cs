using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;
using DisplayTrackingSystem.Controllers;

namespace DisplayTrackingSystem
{

    public class Global : HttpApplication
    {
         
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            System.Timers.Timer timer = new System.Timers.Timer();
            timer.Interval = 60000;
            timer.Elapsed += timer_SSCMerchandiser;
            timer.Start();
            System.Timers.Timer onehous = new System.Timers.Timer();
            onehous.Interval = 600000;
            onehous.Elapsed += onehous_Calculation;
            onehous.Start();
            // _timer = new Timer(3600000);
        }
        public void timer_SSCMerchandiser(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {               
                var _prepo = new DisplayController();
                _prepo.getNewDisplayUsers();
                string dd = Convert.ToDateTime(DateTime.Now).ToString("dd-MMM-yyyy");
                _prepo.ProcessMerchandiserCalculation(dd);                
            }
            catch (Exception ex)
            {
            }
        }
        public void onehous_Calculation(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                var _prepo = new DisplayController();
                string dd = Convert.ToDateTime(DateTime.Now).ToString("dd-MMM-yyyy");
              _prepo.ProcessFinalCalculation(dd);
            }
            catch (Exception ex)
            {

            }
        }
    }
}