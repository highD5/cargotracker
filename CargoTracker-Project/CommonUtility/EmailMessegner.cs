using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using Outlook = Microsoft.Office.Interop.Outlook;
using Office = Microsoft.Office.Core;
using System.Net.Mime;
using System.Data;
using System.Web.UI;
using System.Xml.Linq;
using System.IO;
using System.Web;

namespace CommonUtility
{
    public class EmailMessegner
    {
        public static bool Send(String sender, String senderpassword, String[] to, String emailbody, String subject = null, String[] cc = null, String[] bcc = null, String[] attachments = null, string type = null, string domainid = null,string smtp=null,string port=null, string isimageIn = null, AlternateView altView = null, List<Tuple<string, byte[]>> DatabaseAttach = null) 
        {
            bool result = false;
            if (sender != null && sender.Trim() != null && to != null && to.Length > 0 && emailbody != null && emailbody.Trim() != "")
            {
                if (System.Configuration.ConfigurationManager.AppSettings["Is_Mail_Ready"].ToString() == "1")
                {
                    string smpthostname = "";
                    
                   //
                         SmtpClient client = new SmtpClient();

 
                    client = new SmtpClient(smtp, Convert.ToInt32(port));
                    // client.EnableSsl = true;
                    client.EnableSsl = System.Configuration.ConfigurationManager.AppSettings["SMTP_Ssl"].ToString() == "0" ? false : true;
                    client.Timeout = 100000;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(sender, senderpassword);
                    client.Host= "relay-hosting.secureserver.net";
                    MailMessage mailmessage = new MailMessage();
                    if(altView != null)
                    {
                        mailmessage.AlternateViews.Add(altView);
                    }
                 
                    else if (altView == null)
                    {
                        mailmessage.Body = emailbody;
                    }

                    if (type == "Error")
                    {
                        mailmessage.From = new MailAddress(sender, "error.cargotracker@thinkinno.com");
                    }
                    else
                    {
                        mailmessage.From = new MailAddress(sender);
                    }
                    
                    

                    foreach (String item in to)
                        mailmessage.To.Add(item);
                    mailmessage.Body = emailbody;
                    if (subject != null)
                        mailmessage.Subject = subject;

                    if (cc != null && cc.Length > 0)
                        foreach (String item in cc)
                            mailmessage.CC.Add(item);
                    if (bcc != null && bcc.Length > 0)
                        foreach (String item in bcc)
                            mailmessage.Bcc.Add(item);

                    if (attachments != null && attachments.Length > 0)
                    {
                        foreach (String item in attachments)
                        {
                            if (System.IO.File.Exists(item))
                            {
                                 Attachment attach = new Attachment(item);
                               
                                mailmessage.Attachments.Add(attach);
                            }
                        }
                    }

                    if (DatabaseAttach != null)
                    {
                        for (int i = 0; i < DatabaseAttach.Count; i++)
                        {
                            Attachment attach2 = new Attachment(new MemoryStream(DatabaseAttach[i].Item2), Convert.ToString(DatabaseAttach[i].Item1));

                            mailmessage.Attachments.Add(attach2);
                        }
                    }

                    mailmessage.IsBodyHtml = true;
                    mailmessage.BodyEncoding = UTF8Encoding.UTF8;

                    try
                    {
                        //mailmessage.AlternateViews.Add(av);
                       client.Send(mailmessage);
                        
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        throw ex;
                    }
                    
                    result = true;
                }
                    
            }
            else
                throw new Exception("Please Provide From and To Mail Id");
            return result;
        }

        //private static string CheckIfverify(object p1, object p2)
        //{
        //    throw new NotImplementedException();
        //}


        public static bool sendEmail(String sender, String senderpassword, String[] to, String emailbody, String subject = null, String[] cc = null, String[] bcc = null, String[] attachments = null, string type = null, string domainid = null, string smtp = null, string port = null, string isimageIn = null, AlternateView altView = null, List<Tuple<string, byte[]>> DatabaseAttach = null)
        {
            try
            {
                MailMessage message = new MailMessage();
                SmtpClient client = new SmtpClient();
                message.From = new MailAddress(sender);
                message.Subject = subject;
                message.Body = emailbody;
                foreach (String item in to)
                    message.To.Add(item);
               
                client.EnableSsl = false;
                client.UseDefaultCredentials = false;
                client.Port = 25;
                client.Host = "relay-hosting.secureserver.net";
                client.Send(message);
                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static AlternateView Mail_Body2(string body, string imgename, out string newBody)
        {
            string Email_images_path = System.Configuration.ConfigurationManager.AppSettings["EmalTemplateImagePath"].ToString();
            string imgname2 = imgename.Split('|')[0];
            string imgPath = Email_images_path + Convert.ToString(System.Web.HttpContext.Current.Session["CM_Syscode"]) + "/" + imgname2;
            string path = System.Web.HttpContext.Current.Server.MapPath(@"" + imgPath + "");
            //string a = "demo";
          
            string imghw = imgename.Split('|')[1];

            string imgwidth = imghw.Split('*')[0];
            string imgheight= imghw.Split('*')[1];

            string imgtag = "<img id ='imgtable' src = 'cid:{0}' width='"+ imgwidth + "' height='"+ imgheight + "' alt='' data-mce-src='cid:{0}' imagename='" + imgname2 + "' />";
            //body = body.Replace("<img id=\"imgtable\" src=\"" + imgPath + "\" width=\"200\" height=\"100\" style=\"border: solid 1px;\" alt=\"\" data-mce-src=\"cid:{0}\" imagename=\"" + imgname2 + "\">", imgtag);
            body = body.Replace(imgPath, "cid:{0}");
            LinkedResource Img = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
            Img.ContentId = "MyImage";
           // string divtochenge = @"<div><img src=cid:MyImage id='img' alt='' width='200px' height='100px'/></div>";

            //  InnerHtml(body, "div", "id", "imagediv", divtochenge);
            string str = newBody = string.Format(string.Format(@"  
            <table>  
                <tr>  
                    <td>
                    {0}
                    </td>  
                </tr>  
                </table>  
            ", body), Img.ContentId);
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(str, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            return AV;
        }


        public static string InnerHtml(string htmldata, string eleName, string attrName, string attrValue, string innerhtml)
        {
            string newhtml = string.Empty;
            htmldata = htmldata.Replace("&nbsp;", "<span>&nbsp;</span>");
            XDocument doc = XDocument.Parse("<?xml version=\"1.0\" encoding=\"utf-8\"?><Document>" + htmldata + "</Document>");
            XElement ele = GetXElement(doc.Root, eleName, attrName, attrValue);
            if (ele != null)
            {
                ele.RemoveAll();
                ele.Add(XElement.Parse(innerhtml));
                newhtml = doc.Root.ToString().Replace("<Document>", "").Replace("</Document>", "");
            }
            return newhtml;

        }
        public static XElement GetXElement(XElement ele, string eleName, string attrName, string attrValue)
        {
            XElement[] childEle = ele.Elements(eleName).ToArray();
            if (childEle.Count() > 0)
            {
                foreach (XElement i in childEle)
                {
                    if (i.Attribute(attrName) != null && i.Attribute(attrName).Value == attrValue)
                        return i;
                    else
                        return GetXElement(i, eleName, attrName, attrValue);
                }
                return null;
            }
            else
                return null;
        }

        public static string CheckIfverify(string user, string cm_syscode)
        {
            string res = "0";
            string con = System.Configuration.ConfigurationManager.ConnectionStrings["RequestConnection"].ConnectionString;
            Dictionary<String, String> parameter = new Dictionary<String, String>();
            DataSet ds = new DataSet();
            parameter.Add("$UM_User_Syscode", user);
            parameter.Add("$cm_syscode", cm_syscode);
            ds = MySqlManager.ExecuteProcedure(con, "LMS_Proc_CheckEmailVerify", parameter);
            res = ds.Tables[0].Rows[0][0].ToString();
            return res;

        }

    }
}
