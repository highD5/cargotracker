using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;

namespace DataAccessLayer.Repository.PostLogin
{
   public class CommonRepo
    {
        public static DataTable getStateOnly(string type)
        {
            DataTable table = new DataTable();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCountry_state_city", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }

        public static DataTable getCountryOnly(string type)
        {
            DataTable table = new DataTable();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCountry_state_city", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }

        public static DataTable getCityOnly(string type)
        {
            DataTable table = new DataTable();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCountry_state_city", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
    }
}
