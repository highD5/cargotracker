using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;
using System.Web;

namespace DataAccessLayer.Repository.PostLogin
{
     public class OrderRepo
    {

        public static string GetNewRefNo(string type)
        {
            string res = "";
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetAllCreateOrder_Data",parameters);
            if(ds.Tables[0].Rows.Count==0)
            {
                res = "1";
            }
            else
            {
                res = ds.Tables[0].Rows[0][0].ToString();
                res = Convert.ToString(Convert.ToInt32(res) + 1);
            }
          
            return res;
        }

        public static List<Object> GetOrderCreateData(string type)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetAllCreateOrder_Data", parameter);
            if (ds.Tables.Count == 7)
            {
                List<dynamic> shippers = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> fumigationCompany = CommonMethods.CreateInstanceList(ds.Tables[1]);//
                List<dynamic> fumigationTypes = CommonMethods.CreateInstanceList(ds.Tables[2]);//
                List<dynamic> Gelsupplier = CommonMethods.CreateInstanceList(ds.Tables[3]);//
                List<dynamic> Surveyor = CommonMethods.CreateInstanceList(ds.Tables[4]);//

                List<dynamic> varieties = CommonMethods.CreateInstanceList(ds.Tables[5]);//
                List<dynamic> brands = CommonMethods.CreateInstanceList(ds.Tables[6]);//

                System.Web.HttpContext.Current.Session["dtbrand"] = ds.Tables[6];

                


                list = new List<object> { shippers, fumigationCompany, fumigationTypes, Gelsupplier, Surveyor, varieties, brands };
            }
            return list;
        }

        public static String SaveOrder(Dictionary<String, String> parameters)
        {
            String result = String.Empty;
            try
            {
                // Debug: Log all parameters being sent
                System.Diagnostics.Debug.WriteLine("=== SP_SaveOrder Parameters ===");
                foreach (var param in parameters)
                {
                    System.Diagnostics.Debug.WriteLine($"{param.Key}: '{param.Value}'");
                }
                
                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveOrder", parameters);
                
                System.Diagnostics.Debug.WriteLine($"SP_SaveOrder returned {ds.Tables.Count} tables");
                if (ds.Tables.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"First table has {ds.Tables[0].Rows.Count} rows");
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = ds.Tables[0].Rows[0][0].ToString();
                        System.Diagnostics.Debug.WriteLine($"SP_SaveOrder result: {result}");
                    }
                    else
                    {
                        result = "0"; // No data returned
                        System.Diagnostics.Debug.WriteLine("SP_SaveOrder returned no rows");
                    }
                }
                else
                {
                    result = "0"; // No tables returned
                    System.Diagnostics.Debug.WriteLine("SP_SaveOrder returned no tables");
                }
            }
            catch (Exception ex)
            {
                // Log the error
                result = "0";
                System.Diagnostics.Debug.WriteLine($"SP_SaveOrder Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"SP_SaveOrder StackTrace: {ex.StackTrace}");
                throw new Exception("Error in SaveOrder: " + ex.Message, ex);
            }

            return result;
        }

        public static String SaveBrandDetasils(Dictionary<String, String> parameters, out List<dynamic> list)
        {
            list = new List<dynamic>();
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveOrderBrandDetails", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            list = CommonMethods.CreateInstanceList(ds.Tables[1]);

            return result;
        }

        public static String SaveOrderContainer(Dictionary<String, String> parameters)//,out List<dynamic> list)
        {
           // list = new List<dynamic>();
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveOrderContainer", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            //list = CommonMethods.CreateInstanceList(ds.Tables[1]);

            return result;
        }

        public static String SavebrandwiseContainer(Dictionary<String, String> parameters)//,out List<dynamic> list)
        {
            // list = new List<dynamic>();
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SavebrandwiseContainer", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            //list = CommonMethods.CreateInstanceList(ds.Tables[1]);

            return result;
        }

        public static List<object> GetOrderList(string id = null)
        {
            List<object> resultList = new List<object>();
            
            System.Diagnostics.Debug.WriteLine($"GetOrderList called with orderId: {id ?? "null"}");
            
            if (string.IsNullOrEmpty(id))
            {
                // Use SP_GetAllOrders to get all orders (no parameters needed)
                Dictionary<String, String> emptyParams = new Dictionary<String, String>();
                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetAllOrders", emptyParams);
                
                System.Diagnostics.Debug.WriteLine($"Direct query returned {ds.Tables.Count} tables");
                if (ds.Tables.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"First table has {ds.Tables[0].Rows.Count} rows");
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        System.Diagnostics.Debug.WriteLine("Sample row data:");
                        for (int i = 0; i < Math.Min(3, ds.Tables[0].Rows.Count); i++)
                        {
                            System.Diagnostics.Debug.WriteLine($"Row {i}: orderId={ds.Tables[0].Rows[i]["orderId"]}, ShipperInvoiceNo={ds.Tables[0].Rows[i]["ShipperInvoiceNo"]}");
                        }
                    }
                    resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
                }
            }
            else
            {
                // Get specific order using stored procedure
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                parameters.Add("$orderId", id);
                
                DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetOrderList", parameters);
                
                System.Diagnostics.Debug.WriteLine($"SP_GetOrderList returned {ds.Tables.Count} tables");
                if (ds.Tables.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"First table has {ds.Tables[0].Rows.Count} rows");
                    resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
                }
            }
            
            System.Diagnostics.Debug.WriteLine($"GetOrderList returning {resultList.Count} orders");
            return resultList;
        }

        public static string DeleteOrderBrand(string id)
        {
            String result = String.Empty;
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$OrderBrandsId", id);
            parameters.Add("$type", "brand");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_DeleteOpertionOrders", parameters);
            result = ds.Tables[0].Rows[0][0].ToString();

            return result;
        }

        public static string DeleteContainerBy_Id(string id)
        {
            String result = String.Empty;
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$OrderBrandsId", id);
            parameters.Add("$type", "container");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_DeleteOpertionOrders", parameters);
            result = ds.Tables[0].Rows[0][0].ToString();

            return result;
        }

        public static List<object> GetOrderBrandBy_Id(string type,string id = null, string orderid = null, string shipperid= null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderBrandId", id);
            parameters.Add("$orderId", orderid);
            parameters.Add("$shipperId", shipperid);
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetOrderBrandBy_Id", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<object> GetBrandwiseContainer(string type, string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderBrandId", id);
            parameters.Add("$orderId", "0");
            parameters.Add("$shipperId", "0");
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetOrderBrandBy_Id", parameters);
            List<dynamic> orderBrandlist = CommonMethods.CreateInstanceList(ds.Tables[0]);//
            List<dynamic> orderContainerList = CommonMethods.CreateInstanceList(ds.Tables[1]);//
            List<dynamic> bindingList = CommonMethods.CreateInstanceList(ds.Tables[2]);//
            List<dynamic> bindingColorList = CommonMethods.CreateInstanceList(ds.Tables[3]);//
            resultList = new List<object> { orderBrandlist, orderContainerList, bindingList, bindingColorList };
            return resultList;
        }


        



        public static List<Object> GetOrderListForEdit(string id,out string totalContainer)
        {
            List<Object> list = new List<object>();
            totalContainer = "0";
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$orderId", id);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetOrderList", parameter);
            if (ds.Tables.Count == 3)
            {
                List<dynamic> orders = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> orderbrands = CommonMethods.CreateInstanceList(ds.Tables[1]);//

                totalContainer =ds.Tables[2].Rows[0][0].ToString();//





                list = new List<object> { orders, orderbrands };
            }
            return list;
        }
        public static DataTable ExportToExcel(Dictionary<String, String> parameters, string type)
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
            //if (parameters["$BillFrmDt"] == null)
            //{
            //    parameters["$BillFrmDt"] = "";
            //}
            //if (parameters["$BillToDt"] == null)
            //{
            //    parameters["$BillToDt"] = "";
            //}
            //if (parameters["$Status"] == null)
            //{
            //    parameters["$Status"] = "";
            //}
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetOrders_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }
        public static List<object> SearchData(Dictionary<String, String> parameters)
        {
            //list in which all the tasks will hold
            List<object> searchlList = new List<object>();
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetOrderSearchData", parameters);
            if (ds.Tables.Count > 0)
                searchlList = CommonMethods.CreateInstanceList(ds);
            return searchlList;

        }
    }
}
