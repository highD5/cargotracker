using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccessLayer.Tables;
using System.Text;
using System.Globalization;

namespace CargoTracker.Controllers
{
   
    public class HomeController : Controller
    {
        string SenderMail = System.Configuration.ConfigurationManager.AppSettings["SenderMail"].ToString();
        string SenderPass = System.Configuration.ConfigurationManager.AppSettings["SenderPass"].ToString();
        string DomainId = System.Configuration.ConfigurationManager.AppSettings["DomainId"].ToString();
        string smtp = System.Configuration.ConfigurationManager.AppSettings["smtp"].ToString();
        string port = System.Configuration.ConfigurationManager.AppSettings["port"].ToString();
        string flag;
        [HttpPost]
        public JsonResult AuthenticateLogin(FormCollection collection)
        {
            try
            {
                string result = "",type="0";
                String loginUsername = collection["username"], loginPassword = collection["Upassword"];
                string selectType = collection["UserTypeId"];
                Users userInfo;
                result = DataAccessLayer.Repository.PreLogin.LoginRepo.AuthenticateUser(loginUsername, loginPassword, out userInfo);

                if ((result == "success") && userInfo != null)
                {

                    Session.Clear();
                    GetBrowserInfo();
                    Session["User_Id"] = userInfo.UserId;
                    Session["User_Name"] = userInfo.Name;
                    Session["UserInfo"] = userInfo;
                    if (userInfo.Arrival==1|| userInfo.Allocation == 1 || userInfo.ManageMasters == 1 || userInfo.ManageUsers == 1)
                    {
                        type = "1";// admin login
                        Session["User_Type"] = "Admin";
                        
                    }
                    else if(userInfo.CargoArrivalPort==1|| userInfo.CargoUnloadingPort == 1 || userInfo.ContainerStuffingPort == 1)
                    {
                        type = "3";//remote login
                        Session["User_Type"] = "Remote";
                    }
                    else if(userInfo.Usertype=="Customer")
                    {
                        type = "2";//cutomer login
                        Session["User_Type"] = "Customer";
                        if (userInfo.IsFirstlogin)
                            Session["mailtochngpass"] = userInfo.Username;
                            Session["mailtosendCust"] = userInfo.Reportingemails;

                    }
                    else
                    {
                        type = "4";//no access rights
                        Session["User_Type"] = null;
                    }
                    //if (type != selectType)
                    //{
                    //    result = "InvalidType";
                    //}
                }


                return Json(new { result = result,type= type, IsFirstlogin = userInfo != null ? userInfo.IsFirstlogin:false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public ActionResult Login()

        {
            try
            {
                if (Request.Browser.IsMobileDevice)
                {
                    ViewBag.popup = "1";
                }
                else
                {

                }
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }


        }

        public ActionResult LogOut()
        {
            try
            {
                Session.Clear();
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        [HttpPost]
        public string ForgotPassword(FormCollection collection)
        {
            String result = "", syscode = "", configmail = "", configpwd = "", toemail, subject, emailbody, issend = null;
            try
            {
                GetBrowserInfo();
                Dictionary<String, String> forgotParam2 = new Dictionary<string, string>();
                string email = collection["frgtemail"].Trim();
                Users userInfo;

                //link time validation//
                //string sendmailtime = DateTime.Now.ToString("dddd, dd MMMM yyyy");
                string sendmailtime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");

                //link time validation//

                result = DataAccessLayer.Repository.PreLogin.LoginRepo.chkemailexists(email, out userInfo);

                //String data = "" + userInfo.UM_User_Syscode + new Random().Next(0, 99999999);

                if (result == "login_userNotExist")
                {
                    result = "0";
                }
                else
                {

                    String data = "" + userInfo.UserId +"_"+ sendmailtime;
                    String mail = userInfo.EmailId;
                    Session["resetPasswordData"] = new Tuple<string, string>(userInfo.EmailId, data);
                    // String resetLink = "<a href=" + Request.Url.Authority + "/Home/ResetLinkClicked?data=" + data+ "></a>";

                    String resetLink = Request.Url.Authority + "/Home/ResetLinkClicked?data=" + data + "&mail=" + mail;
                    if (result == "success")
                    {
                        Session["validmail"] = email;
                        toemail = email;
                        //  toemail = "mangesh.gosavi@thinkinno.com";
                        subject = "Link To Reset Your Password for the Email ID :" + email;
                        var body = new StringBuilder();
                        body.AppendLine(@"<b>(Note:-This Link is valid for 10 Minute Only.)</b><br/><br/>");
                        body.AppendLine(@"Reset Link:");
                        body.AppendLine("<a href=\"http://" + resetLink + "\">Click Here</a>");
                        emailbody = body.ToString();

                        //end

                        CommonUtility.EmailMessegner.Send(SenderMail, SenderPass, new string[] { toemail }, emailbody, subject, null, null, null, "forgotpass", null, smtp, port);
                        return result;


                    }
                    else
                    {
                        result = "0";
                    }
                }

                if (result == "-1")

                {
                    result = "-1";

                }
                else
                {
                    result = "0";

                }



            }
            catch (Exception ex)
            {
                throw ex;

            }
            finally
            {


            }
            return result;

        }

        public ActionResult ResetLinkClicked(string data, string mail)
        {
            try
            {
                data = data.Substring(data.IndexOf('_') + 1);
                string sendmailtime2 = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                //  DateTime data2= DateTime.Parse(data, new CultureInfo("en-US", true));

                DateTime timemail = DateTime.ParseExact(data, "MM-dd-yyyy HH:mm:ss", null); //DateTime.Parse(data);
                DateTime timenow = DateTime.ParseExact(sendmailtime2, "MM-dd-yyyy HH:mm:ss", null); //DateTime.Parse(sendmailtime2);
                var Min = (timenow - timemail).TotalMinutes;
                Session["timediff"] = Min;
                Session["mailtochngpass"] = mail.Trim();
                return RedirectToAction("Login", "Home");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }


        }

        [HttpPost]
        public string SetNewPassword(FormCollection collection)
        {
            string result = "";
            string SendToEmail, toemail, subject, emailbody, configmail = "", configpwd = "";
            Users userInfo;
            try
            {

                Dictionary<String, String> newpassParam = new Dictionary<string, string>();
                // string vaildemail = Session["validmail"].ToString();

                string vaildemail = Session["mailtochngpass"].ToString();

                string newconfirmpass = collection["setnewpassconfirm"].Trim();

                string newpass = collection["setnewpass"].Trim();

                result = DataAccessLayer.Repository.PreLogin.LoginRepo.changepass(vaildemail, newconfirmpass, out userInfo);

                if (result == "success")
                {
                    if(userInfo.Usertype=="Customer")
                    {
                        toemail = Session["mailtosendCust"].ToString();
                    }
                    else
                    {
                        toemail = vaildemail;
                    }
                  
                    subject = "New Password Set for the Email ID :" + vaildemail;
                    emailbody = "Your New Password Set Successfully";
                    //Cast the newtwork credentials in to the NetworkCredential class and use it .

                    //string strHost = smtp.Host;
                    //int port = smtp.Port;
                  
                    //end
                    CommonUtility.EmailMessegner.Send(SenderMail, SenderPass, toemail.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries), emailbody, subject, null, null, null, null, null, smtp, port);
                    flag = "Yes";


                }
                else if (result == "login_userNotExist")
                {
                    flag = "UserNotExists";

                }
                else
                {
                    flag = "No";
                }

            }


            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                Session.Clear();
            }

            return flag;

        }

        public ActionResult SessionOut()
        {
            try
            {
               
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public ActionResult NotAccessView()
        {
            try
            {

                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        [NonAction]
        public string GetBrowserInfo()
        {
            String Binfo = "";

            System.Web.HttpBrowserCapabilitiesBase browser = Request.Browser;
            string s = "User Browser Information<br/>"
   + "Type = " + browser.Type + "<br/>"
   + "Name = " + browser.Browser + "<br/>"
   + "Version = " + browser.Version + "<br/>"
   + "Major Version = " + browser.MajorVersion + "<br/>"
   + "Minor Version = " + browser.MinorVersion + "<br/>"
   + "Platform = " + browser.Platform + "<br/>"
   //+ "Is Beta = " + browser.Beta + "<br/>"
   //+ "Is Crawler = " + browser.Crawler + "<br/>"
   //+ "Is AOL = " + browser.AOL + "<br/>"
   + "Is Win16 = " + browser.Win16 + "<br/>"
   + "Is Win32 = " + browser.Win32 + "<br/>"
   //+ "Supports Frames = " + browser.Frames + "<br/>"
   //+ "Supports Tables = " + browser.Tables + "<br/>"
   //+ "Supports Cookies = " + browser.Cookies + "<br/>"
   + "Supports VBScript = " + browser.VBScript + "<br/>"
   + "Supports JavaScript = " +
       browser.EcmaScriptVersion.ToString() + "<br/>"
   + "Supports Java Applets = " + browser.JavaApplets + "<br/>"
   + "Supports ActiveX Controls = " + browser.ActiveXControls
         + "\n";

            Session["BrowserInfo"] = s;

            return Binfo;

        }
    }
}