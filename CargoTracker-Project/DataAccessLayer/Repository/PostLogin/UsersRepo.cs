using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;

namespace DataAccessLayer.Repository.PostLogin
{
    public class UsersRepo
    {

        public static String SaveUser(Dictionary<String, String> parameters)
        {
            String result = String.Empty;
            parameters.Add("$Usertype", "User");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "Sp_InserUpdateUser", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();


            return result;
        }

        public static List<object> GetUsersList(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$userid",id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetUserList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static DataTable ExportToExcel(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_UsersData_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
    }
}
