using CommonUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository.PostLogin
{
    public class Dashboard
    {
        //public static List<object> GetAdminArrivalList(string id = null)
        //{
        //    List<object> resultList = new List<object>();
        //    Dictionary<String, String> parameters = new Dictionary<String, String>();
        //    parameters.Add("$CargoArrivalId", id);
        //    //parameters.Add("$ShipperId", id);
        //    //parameters.Add("$BrandId", id);
        //    DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminCargoArrivalList", parameters);
        //    resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
        //    return resultList;
        //}
        public static DataSet GetAdminArrivalList(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$CargoArrivalId", id);
            //parameters.Add("$ShipperId", id);
            //parameters.Add("$BrandId", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminArrivalAndShipperList", parameters);
            //resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return ds;
        }
        public static List<object> GetAdminArrivalListCutomer(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$shipperid", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminCargoArrivalListCutomer", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<object> GetAdminContainerList(string id = null,string shipperid = null,string type = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();           
            parameters.Add("$BrandId", id);            
            parameters.Add("$shipperid", shipperid);            
            parameters.Add("$type", type);            
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminContainerList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<object> GetAdminTruckStatusList(string id = null, string shipperid = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$BrandId", id);
            parameters.Add("$shipperid", shipperid);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminTruckDetailsList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        //public static List<object> GetShipperWiseList(string id = null)
        //{
        //    List<object> resultList = new List<object>();
        //    Dictionary<String, String> parameters = new Dictionary<String, String>();
        //    parameters.Add("$CargoArrivalId", id);
        //    //parameters.Add("$ShipperId", id);
        //    //parameters.Add("$BrandId", id);
        //    DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetShipperwiseDetail", parameters);
        //    resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
        //    return resultList;
        //}
        public static DataTable GetShipperWiseList(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$CargoArrivalId", id);
            //parameters.Add("$ShipperId", id);
            //parameters.Add("$BrandId", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetShipperwiseDetail", parameters);
//resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return ds.Tables[0];
        }
        public static List<object> GetCustomerArrivalList(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$UserId", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCustomerArrivalList", parameters);
            if(ds.Tables[0].Rows.Count>0)
                ds.Tables[0].Rows.RemoveAt(ds.Tables[0].Rows.Count - 1);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<object> GetCustomerContainerList(string Bid = null, string Oid = null, string type = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$BrandId", Bid);
            parameters.Add("$OrderId", Oid);
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCustomerContainerList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<object> GetCustomerTruckStatus(string Bid = null, string Oid = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$BrandId", Bid);
            parameters.Add("$OrderId", Oid);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCustomerTruckDetailsList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static DataTable ExportToExcel_Arrival(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAdminArrival_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static DataTable ExportToExcel_Shipper(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            //if (parameters["$FromDate"] == null)
            //{
            //    parameters["$FromDate"] = "";
            //}
            //if (parameters["$ToDate"] == null)
            //{
            //    parameters["$ToDate"] = "";
            //}
            parameters.Add("$type", type);
            //parameters.Add("$FromDate", FromDate);
            //parameters.Add("$ToDate", ToDate);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetShipperWise_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static List<object> GetSearchInfoList(string FromDate = null, string ToDate = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$FromDate", FromDate);
            parameters.Add("$ToDate", ToDate);            
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetSearchDataByDate", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<object> SearchData(Dictionary<String, String> parameters)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetSearchDataByDate", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }
        public static DataTable ExportToExcel_TruckDetails(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null || parameters["$filter"] == "undefined")
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetTruckDetail_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static DataTable ExportToExcel_ContainerStatus(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null || parameters["$filter"] == "undefined")
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetContainerStatus_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static List<Object> GetInvoiceList(int BrandId)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$BrandId", BrandId.ToString());
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetInvoiceList", parameter);
            if (ds.Tables.Count == 1)
            {
                List<dynamic> InvoiceList = CommonMethods.CreateInstanceList(ds.Tables[0]);//             

                list = new List<object> { InvoiceList };
            }
            return list;
        }
        public static List<object> SearchDataInvoice(Dictionary<String, String> parameters)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetSearchDataByInvoice", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }
        public static DataTable ExportToExcel_OrderStatus(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetOrderStatus_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
    }
}
