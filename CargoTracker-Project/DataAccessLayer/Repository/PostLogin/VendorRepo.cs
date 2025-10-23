using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;

namespace DataAccessLayer.Repository.PostLogin
{
    public class VendorRepo
    {
        public static List<object> GetVendorType()
        {
            List<object> resultList = new List<object>();
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetVendorType");
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<object> GetVendorsList(string id=null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$vendorid",id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetVendorsList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static String SaveVendor(Dictionary<String, String> parameters)
        {
            String result = String.Empty;
                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveVendorInfo", parameters);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            
           
            return result;
        }
    }
}
