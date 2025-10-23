using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;
using DataAccessLayer.Tables;
using System.Web;

namespace DataAccessLayer.Repository.PreLogin
{
    public class LoginRepo
    {
        public static String AuthenticateUser(String userName, String password, out Users userInfo)
        {

            String result = String.Empty;//0 for empty value provided for username and/or password
            userInfo = null;
            if (userName != null && userName.Trim() != "" && password != null && password.Trim() != "")
            {
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                parameters.Add("$username", userName);
                parameters.Add("$upass", password);
                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_LoginCargo", parameters);
                if (ds.Tables.Count > 0)
                {
                    DataRow dataRow = ds.Tables[0].Rows[0];
                    DataTable dataTable = new DataTable();
                    dataTable = ds.Tables[0];

                    if (dataRow[0].ToString() == "success")
                    {
                        result = "success";
                        userInfo = CommonMethods.CreateInstance<Users>(dataRow);
                    }
                    else
                    {
                        result = "login_userNotExist";
                    }
                }
                else
                    result = "login_invalidUserInput";


            }
            else
                result = "login_invalidUserInput";
            return result;
        }


        public static String chkemailexists(String mail, out Users userInfo)
        {
            String result = String.Empty;
            userInfo = null;
            if (mail != null && mail.Trim() != "")
            {
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                parameters.Add("$email", mail);

                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_PROC_Chkemail", parameters);

                if (ds.Tables.Count > 0)
                {
                    DataRow dataRow = ds.Tables[0].Rows[0];
                    if (dataRow[0].ToString() == "1")
                    {
                        userInfo = CommonUtility.CommonMethods.CreateInstance<Users>(ds.Tables[1].Rows[0]);
                        result = "success";
                    }
                    else
                    {
                        result = "login_userNotExist"; 
                    }
                        
                }
                else
                    result = "login_userNotExist";
            }
            else
                result = "login_invalidUserInput";

            return result;
        }


        public static string changepass(String vaildemail, String newconfirmpass, out Users userInfo)
        {
            String result = String.Empty;
            userInfo = null;
            try
            {
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                parameters.Add("$email", vaildemail);
                parameters.Add("$newpass", newconfirmpass);

                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_PROC_Changepass", parameters);

                if (ds.Tables.Count > 0)
                {
                    DataRow dataRow = ds.Tables[0].Rows[0];
                    if (dataRow[0].ToString() == "1")
                    {
                        userInfo = CommonUtility.CommonMethods.CreateInstance<Users>(ds.Tables[1].Rows[0]);
                        result = "success";//
                    }
                    else
                        result = "login_userNotExist"; //
                }
                else
                    result = "login_userNotExist";//
            }
            catch (Exception ex)
            {

            }
            return result;

        }
    }
}
