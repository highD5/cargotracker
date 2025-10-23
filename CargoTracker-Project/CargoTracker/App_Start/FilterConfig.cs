using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using System.Net.Mail;
using CommonUtility;

namespace CargoTracker
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            //adding the GlobalHandleError class to filter so that when unhandled exception occures it will trigger its OnException method to process exceptions.
            filters.Add(new GlobalHandleError());
            filters.Add(new SessionManager());
        }
    }
    public class GlobalHandleError : HandleErrorAttribute
    {
        //it will get hit whenever the unhandled exception occured on the Web Application.
        public override void OnException(ExceptionContext filterContext)
        {
            System.Web.SessionState.HttpSessionState session = HttpContext.Current.Session;
            string um_user_syscode = null, cm_syscode = null;
            //bool result = false;
            Dictionary<String, String> titles = new Dictionary<String, String>();
            titles.Add("Action Method", filterContext.RouteData.Values["action"].ToString());
            titles.Add("Controller Class", filterContext.RouteData.Values["controller"].ToString());

            if (session["User_Id"] != null)
            {
                DataAccessLayer.Tables.Users userInfo = (DataAccessLayer.Tables.Users)session["UserInfo"];
                um_user_syscode = userInfo.UserId.ToString();
                titles.Add("UM_EmailId", userInfo.EmailId);
                titles.Add("UM_User_Syscode", userInfo.UserId.ToString());
            }

            Exception exception = filterContext.Exception;
            filterContext.ExceptionHandled = true;
            filterContext.Result = new ViewResult
            {
                ViewName = "_Exception"
            };
            //logging the exception details on the file
            string errorLogDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErrorLogs");
            CommonUtility.LogManager logManager = new CommonUtility.LogManager(errorLogDirectory);
            string body = logManager.LogException(titles, exception).Replace(Environment.NewLine, "<br/>");
            body = body + HttpContext.Current.Session["BrowserInfo"].ToString();
            //send mail to support
            string SupportEmail = System.Configuration.ConfigurationManager.AppSettings["SupportEmail"].ToString();
            string Sender = System.Configuration.ConfigurationManager.AppSettings["SenderMail"].ToString();
            string Senderpass = System.Configuration.ConfigurationManager.AppSettings["SenderPass"].ToString();
            logManager.LogExceptionToDB(DataAccessLayer.Repository.GlobalVariables.ConnectionString, session, exception, filterContext.RouteData.Values["action"].ToString(), filterContext.RouteData.Values["controller"].ToString(), um_user_syscode);
            string domainName = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            string smtp = "smtp.gmail.com";
            string port = "587";
            // Temporarily disabled email notifications to prevent SMTP connection errors
            /*
            if (domainName == "http://192.169.235.127:8078/") //
            {
                EmailMessegner.Send(Sender, Senderpass, new string[] { SupportEmail }, body, "Cargo-Tracker Test Error", null, null, null, "Error", null, smtp, port);
            }
            else if (domainName == "https://cargo.shrowdhisri.com/") //
            {
                EmailMessegner.Send(Sender, Senderpass, new string[] { SupportEmail }, body, "Cargo-Tracker Live Error", null, null, null, "Error", null, smtp, port);
            }
            else
            {
                EmailMessegner.Send(Sender, Senderpass, new string[] { SupportEmail }, body, "Cargo-Tracker Error Log", null, null, null, "Error", null, smtp, port);
            }
            */
            

        }


    }



    public class SessionManager : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string actionMethodName = context.RouteData.Values["action"].ToString(), controllerName = context.RouteData.Values["controller"].ToString();
            if (HttpContext.Current.Session["User_Type"] != null && PageVisibility.IsPageRestricted(HttpContext.Current.Session["User_Type"].ToString(), controllerName, actionMethodName))
            {
                context.Result = new RedirectToRouteResult(new System.Web.Routing.RouteValueDictionary(new { controller = "Home", action = "NotAccessView" }));
            }
            else if (!context.ActionDescriptor.GetCustomAttributes(typeof(SkipAttribute), false).Any())
            {
                if (!context.ActionDescriptor.GetCustomAttributes(typeof(SkipAttribute), false).Any())
                {
                    if (actionMethodName != "Login" && controllerName != "Home")
                    {
                        
                            if (actionMethodName != "LogOut" && controllerName != "Home")
                            {
                                if (HttpContext.Current.Session["User_Id"] == null)
                                {


                                    context.Result = new RedirectToRouteResult(new System.Web.Routing.RouteValueDictionary(new { controller = "Home", action = "SessionOut" }));
                                }
                            }
                    }
                }
   }


        }
    }
    public class SkipAttribute : System.Attribute
    { }
}
