using CommonUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class CustomerUpdateController : Controller
    {
        // GET: CustomerUpdate
        string SenderMail = System.Configuration.ConfigurationManager.AppSettings["SenderMail"].ToString();
        string SenderPass = System.Configuration.ConfigurationManager.AppSettings["SenderPass"].ToString();
        string DomainId = System.Configuration.ConfigurationManager.AppSettings["DomainId"].ToString();
        string smtp = System.Configuration.ConfigurationManager.AppSettings["smtp"].ToString();
        string port = System.Configuration.ConfigurationManager.AppSettings["port"].ToString();
        public ActionResult CustomerUpdate_View()
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get shipperInfo
                    ViewBag.ShipperToSend = DataAccessLayer.Repository.PostLogin.CustomerUpdateRepo.GetShipperInfo("info");
                }
                else
                {
                    return RedirectToAction("Login", "Home");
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

        [HttpPost]
        public JsonResult SendMailStatus(string shipperId)
        {
            string res = "0";
            bool issend = false;
            string lastsent = "";
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    string currdate = DateTime.Now.ToString("dd-MMM-yyyy");
                    //get toemail
                    ViewBag.ToEmail = DataAccessLayer.Repository.PostLogin.CustomerUpdateRepo.GetShipperInfo("mail", shipperId);
                    string ToEmail = Convert.ToString(ViewBag.ToEmail[0].ReportingEmails);
                    string shipperName = "", mailbody = "";

                    //get  dt for shipper
                    DataTable dt = DataAccessLayer.Repository.PostLogin.CustomerUpdateRepo.GetOrderStatusDt("order", shipperId, out shipperName);
                    if(dt.Rows.Count>0)
                    {
                        string htmlTable = ConvertDataTableToHTML(dt);
                        mailbody = "Dear Sir/Madam,<br/><br/>";
                        mailbody = mailbody + "<span style='font-weight: 700;font-size:18px;'>Order Status for " + shipperName + "</span>";
                        mailbody = mailbody + "<br/><br/>" + htmlTable;


                        mailbody = mailbody + "<br/><br/> <span>Regards,<br/>Shrowdhisri Shipping Services<br/><br/>";
                        //send container status
                        issend = EmailMessegner.Send(SenderMail, SenderPass, ToEmail.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries), mailbody, "Shrowdhisri Update " + currdate + "", null, null, null, null, DomainId, smtp, port);


                        //    issend = EmailMessegner.sendEmail(SenderMail, SenderPass, ToEmail.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries), mailbody, "Shrowdhisri Update " + currdate + "", null, null, null, null, DomainId, smtp, port);
                        if (issend)
                        {
                            res = "1";
                            //update senttime
                            ViewBag.updatetime = DataAccessLayer.Repository.PostLogin.CustomerUpdateRepo.GetShipperInfo("updatetime", shipperId);

                            lastsent = ViewBag.updatetime[0].lastsent;
                        }
                    }
                    else
                    {
                        res = "-1";
                    }
                    

                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return Json(new { result = res,lastsent= lastsent }, JsonRequestBehavior.AllowGet);
        }


        public static string ConvertDataTableToHTML(DataTable dt)
        {
            dt.Rows.RemoveAt(dt.Rows.Count - 1);
            string html = "<table cellspacing='1' cellpadding='0'>";
            //add header row
            html += "<tr>";
            for (int i = 0; i < dt.Columns.Count; i++)
                html += "<th style='padding:6px 5px;background-color:#0772bd;text-align:center;font-size:14px;color:#fff;'>"+ dt.Columns[i].ColumnName+"</th>";
            html += "</tr>";
            //add rows
            bool totalRow = false;
            string totalRowStyle = "border-top: 1px solid black; border-bottom: 1px solid black;";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                totalRow = dt.Rows[i][0].ToString().ToLower() == "total";
                if (i % 2 == 0)
                {
                    html += "<tr style='background-colo:#fff;" + (dt.Rows[i][0].ToString().ToLower() == "total" ? "font-weight: bold;": "") + "'>";
                }
                    
                else
                {
                    html += "<tr style='background-color:#fafafa;" + (dt.Rows[i][0].ToString().ToLower() == "total" ? "font-weight: bold;" : "") + "'>";
                }
                    


                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    html += "<td style='text-align:center;padding-left:5px;" + (totalRow ? totalRowStyle:"") + "'>" + dt.Rows[i][j].ToString() + "</td>";
                }
               
                       
                   
                    
                html += "</tr>";
            }
            html += "</table>";
            return html;
        }

    }
}