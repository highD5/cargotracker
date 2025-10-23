using CommonUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository.PostLogin
{
   public class Arrival
    {
        public static List<object> GetRemoteCargoArrivalList(string id = null,string type=null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$CargoArrivalId", id);
            parameters.Add("$Type",type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetArrivalList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<object> GetImageContainer(string id = null, string type = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$ContainerStuffingId", id);
            parameters.Add("$Type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetContainerImg", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<Object> GetRemoteCargoArraivalData(string type)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);           
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetAdminArrival_Data", parameter);
            if (ds.Tables.Count == 2)
            {
                List<dynamic> Shippers = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[1]);//
              

                list = new List<object> { Shippers, Brands };
            }
            return list;
        }
        public static List<Object> GetArraivalData(string type)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId", "0");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteCargoCreate_Data", parameter);
            if (ds.Tables.Count == 4)
            {
                List<dynamic> Shippers = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[1]);//
                List<dynamic> unloadingLoction = CommonMethods.CreateInstanceList(ds.Tables[2]);//
                List<dynamic> Origns = CommonMethods.CreateInstanceList(ds.Tables[3]);//

                list = new List<object> { Shippers, Brands, unloadingLoction, Origns };
            }
            return list;
        }

        public static String ArrivalAdmin_Save(Dictionary<String, object> parameters)
        {
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedureObj(GlobalVariables.ConnectionString, "SP_SaveRemoteCargoArraivl", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();


            return result;
        }
        public static DataTable ExportToExcel(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
           
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_Arrival_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static List<object> SearchData(Dictionary<String, String> parameters)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetArrivalSearchData", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }
    }
}
