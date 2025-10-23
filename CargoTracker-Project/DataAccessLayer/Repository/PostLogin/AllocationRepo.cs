using CommonUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository.PostLogin
{
    public  class AllocationRepo
    {
        //public static List<Object> GetList(string id = null)
        //{
        //    List<Object> list = new List<object>();
        //    Dictionary<String, String> parameters = new Dictionary<String, String>();
        //    parameters.Add("$orderid", id);
        //    parameters.Add("$shipperid", null);
        //    parameters.Add("$brandid", null);
        //    parameters.Add("$type", "pageload");
        //    DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
        //    if(ds.Tables.Count==3)
        //    {
        //        List<dynamic> Allocatedata = CommonMethods.CreateInstanceList(ds.Tables[0]);//
        //        List<dynamic> ddlshipper = CommonMethods.CreateInstanceList(ds.Tables[1]);//
        //        List<dynamic> ddlbrand = CommonMethods.CreateInstanceList(ds.Tables[2]);//
        //    }

        //    list = new List<object> { Allocatedata, ddlshipper };
        //    return list;
        //}

        public static List<object> GetList(string id = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderid", id);
            parameters.Add("$shipperid", null);
            parameters.Add("$brandid", null);
            parameters.Add("$type", "pageload");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
            list = CommonMethods.CreateInstanceList(ds.Tables[0]);

            return list;
        }

        public static List<object> GetAllocationList(string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderid", id);
            parameters.Add("$shipperid", null);
            parameters.Add("$brandid", null);
            parameters.Add("$type", "allocationview");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);

            return resultList;
        }

        public static List<object> GetInfoByInvoice(string id,string brandid)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderid", id);
            parameters.Add("$shipperid", null);
            parameters.Add("$brandid", brandid);
            parameters.Add("$type", "invoice");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<object> GetInvoiceList(string shipperid,string brandid, string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderid", id);
            parameters.Add("$shipperid", shipperid);
            parameters.Add("$brandid", brandid);
            parameters.Add("$type", "ddlinvoice");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<Object> GetInvoiceList2(string shipperid, string brandid, string id = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderid", id);
            parameters.Add("$shipperid", shipperid);
            parameters.Add("$brandid", brandid);
            parameters.Add("$type", "geteditdata");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetCargoAllo", parameters);
            List<dynamic> shipperddl = CommonMethods.CreateInstanceList(ds.Tables[0]);//
            List<dynamic> editdata = CommonMethods.CreateInstanceList(ds.Tables[1]);//
            list = new List<object> { shipperddl, editdata };
            return list;
        }

        public static List<Object> SaveAllocation(Dictionary<String, String> parameters)//,out List<dynamic> list)
        {
            List<Object> list = new List<object>();
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveAllocation", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            List<dynamic> res = CommonMethods.CreateInstanceList(ds.Tables[0]);//
            List<dynamic> newdata = CommonMethods.CreateInstanceList(ds.Tables[1]);//
            list = new List<object> { res, newdata };
            return list;
        }

        public static DataTable ExportToExcel(Dictionary<String, String> parameters)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null || parameters["$filter"] == "undefined")
            {
                parameters["$filter"] = "";
            }
            if (parameters["$ddlshipper"] == null)
            {
                parameters["$ddlshipper"] = "";
            }
            if (parameters["$ddlbrand"] == null)
            {
                parameters["$ddlbrand"] = "";
            }
            if (parameters["$status"] == null)
            {
                parameters["$status"] = "";
            }
            if (parameters["$frmdate"] == null)
            {
                parameters["$frmdate"] = "";
            }
            if (parameters["$todate"] == null)
            {
                parameters["$todate"] = "";
            }
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAllocate_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }

        public static DataTable ExportToExcel_View(Dictionary<String, String> parameters, string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            //if (parameters["$ddlshipper"] == null)
            //{
            //    parameters["$ddlshipper"] = "";
            //}
            //if (parameters["$ddlbrand"] == null)
            //{
            //    parameters["$ddlbrand"] = "";
            //}
            //if (parameters["$status"] == null)
            //{
            //    parameters["$status"] = "";
            //}
            //if (parameters["$frmdate"] == null)
            //{
            //    parameters["$frmdate"] = "";
            //}
            //if (parameters["$todate"] == null)
            //{
            //    parameters["$todate"] = "";
            //}
            //if (parameters["$source"] == null)
            //{
            //    parameters["$source"] = "";
            //}
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAllocate_View_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }

        public static List<object> SearchAllocattion(Dictionary<String, String> parameters)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();

           
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SearchAllocate", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }

        public static List<object> SearchViewAllocation_Data(Dictionary<String, String> parameters,string type)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();
           // parameters.Add("$type", "View");

            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "ViewAllocationSearch", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }

        public static String DeleteById(string allocationId)//,out List<dynamic> list)
        {
           
            String result = String.Empty;
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$allocationId", allocationId);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_DeleteAllocations", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            //list = CommonMethods.CreateInstanceList(ds.Tables[1]);

            return result;
        }
        public static List<Object> GetAllocationData(string type)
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
    }
}
