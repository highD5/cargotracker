using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;

namespace DataAccessLayer.Repository.PostLogin
{
    public class CustomerUpdateRepo
    {
        public static List<object> GetShipperInfo(string type,string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$type", type);
            parameters.Add("$shipperid", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetShipperInfoToSend", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static DataTable GetOrderStatusDt(string type,string id,out string ShipperName)
        {
            DataTable table = new DataTable();
            ShipperName = "";
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$shipperid", id);
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetCustomerUpdate", parameters);

            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            int a = ds.Tables[0].Rows.Count;
            ShipperName = ds.Tables[1].Rows[0][0].ToString();
            return table;

        }
        }
}
