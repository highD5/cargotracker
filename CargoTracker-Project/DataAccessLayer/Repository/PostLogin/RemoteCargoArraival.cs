using System;
using System.Collections.Generic;
using System.Data;
using CommonUtility;


namespace DataAccessLayer.Repository.PostLogin
{
    public class RemoteCargoArraival
    {
        public static List<Object> GetRemoteCargoArraivalData(string type)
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

        public static String RemoteCargoArrival_Save(Dictionary<String, object> parameters)
        {
            String result = String.Empty;
            parameters.Add("$IsCam", "1");
            DataSet ds = MySqlManager.ExecuteProcedureObj(GlobalVariables.ConnectionString, "SP_SaveRemoteCargoArraivl", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();


            return result;
        }

        public static List<object> GetRemoteCargoArrivalList(string UserId, string id = null)
        {           
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$CargoArrivalId", id);
            parameters.Add("$User_id", UserId);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetRemoteCargoArrivalList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<Object> GetRemoteCargoUnloadingData(string id= null,string shipperId = null,string BrandId= null,string UnloadingId = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
             parameter.Add("$CargoArrivalId" ,id);
            parameter.Add("$shipperId", shipperId);
            parameter.Add("$BrandId", BrandId);
            parameter.Add("$UnloadingId", UnloadingId);
            
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetVehicleList", parameter);
            if (ds.Tables.Count == 1)
            {
                List<dynamic> VehicleNo = CommonMethods.CreateInstanceList(ds.Tables[0]);//             

                list = new List<object> { VehicleNo};
            }
            return list;
        }

        public static string GetBagsArrived(string id)
        {
            string res = "0";
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$CargoArrivalId", id);

            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetBagsArrived", parameter);
            if (ds.Tables.Count == 1)
            {
                res = ds.Tables[0].Rows[0][0].ToString();
            }
            return res;
        }
        public static List<Object> GetUnloadingData(string id = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            // parameter.Add("$type");
            parameter.Add("$CargoUnloadingId", id);
            //parameter.Add("$User_id", UserId);

            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetUnloadingLocationList", parameter);
            if (ds.Tables.Count == 1)
            {
                List<dynamic> UnloadingList = CommonMethods.CreateInstanceList(ds.Tables[0]);//             

                list = new List<object> { UnloadingList };
            }
            return list;
        }

        public static List<Object> GetShipperData(string id = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            // parameter.Add("$type");
            parameter.Add("$CargoUnloadingId", id);
            //parameter.Add("$User_id", UserId);

            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetShipperList", parameter);
            if (ds.Tables.Count == 1)
            {
                List<dynamic> ShipperList = CommonMethods.CreateInstanceList(ds.Tables[0]);//             

                list = new List<object> { ShipperList };
            }
            return list;
        }
        public static String RemoteCargoUnloading_Save(Dictionary<String, object> parameters)
        {
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedureObj(GlobalVariables.ConnectionString, "SP_SaveRemoteCargoUnloading", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();
            return result;
        }
        public static List<object> GetRemoteCargoUnloadingList(string UserId, string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$CargoUnloadingId", id);
            parameters.Add("$User_id", UserId);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetRemoteCargoUnloadingList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static List<Object> GetRemoteContainerStuffing(string type)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId","0");
            parameter.Add("$BrandId", "0");
            parameter.Add("$orderid", "0");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteContainerStuffingCreate_Data", parameter);
            if (ds.Tables.Count == 4)
            {
                List<dynamic> Shippers = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[1]);//
                List<dynamic> Shipperinvoice = CommonMethods.CreateInstanceList(ds.Tables[2]);//
                List<dynamic> ContainerNo = CommonMethods.CreateInstanceList(ds.Tables[3]);//

                System.Web.HttpContext.Current.Session["dtContainer"] = ds.Tables[3];

                list = new List<object> { Shippers, Brands, Shipperinvoice, ContainerNo };
            }
            return list;
        }

        public static List<Object> GetBrandBy_Shipper(string type,string shipperid,string BrandId = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId", shipperid);
            parameter.Add("$BrandId", BrandId);
            parameter.Add("$orderid", "0");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteContainerStuffingCreate_Data", parameter);
            if (ds.Tables.Count == 1)
            {
               
                List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                //List<dynamic> Shipperinvoice = CommonMethods.CreateInstanceList(ds.Tables[1]);//
               

                list = new List<object> { Brands };
            }
            return list;
        }
        public static List<Object> GetInvoiceBy_Shipper_Brand(string type, string shipperid, string BrandId = null)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId", shipperid);
            parameter.Add("$BrandId", BrandId);
            parameter.Add("$orderid", "0");
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteContainerStuffingCreate_Data", parameter);
            if (ds.Tables.Count == 1)
            {

                //List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> Shipperinvoice = CommonMethods.CreateInstanceList(ds.Tables[0]);//


                list = new List<object> {Shipperinvoice };
            }
            return list;
        }
        public static List<Object> GetContainers(string type, string orderId, string shipperid, string BrandId)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId", shipperid);
            parameter.Add("$BrandId", BrandId);
            parameter.Add("$orderId", orderId);
          //  parameter.Add("$BrandId", BrandId);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteContainerStuffingCreate_Data", parameter);
            if (ds.Tables.Count == 1)
            {

                //List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[0]);//
                List<dynamic> GetContainer = CommonMethods.CreateInstanceList(ds.Tables[0]);//


                list = new List<object> { GetContainer };
            }
            return list;
        }
        public static String RemoteContainerStuffing_Save(Dictionary<String, object> parameters)
        {
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedureObj(GlobalVariables.ConnectionString, "SP_SaveRemoteContainerStuffing", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();


            return result;
        }
        public static List<object> GetRemoteContainerStuffingList(string Userid,string id = null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$ContainerStuffingId", id);
            parameters.Add("$User_id", Userid);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetRemoteContainerStuffingList", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<object> GetLinCstSealBy_Container(string orderContainerID)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$orderContainerID", orderContainerID);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetLinearCustomByContainer", parameters);
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }
        public static List<Object> GetBrandNamesByShipper(string type, string shipperid)
        {
            List<Object> list = new List<object>();
            Dictionary<String, String> parameter = new Dictionary<string, string>();
            parameter.Add("$type", type);
            parameter.Add("$shipperId", shipperid);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "GetRemoteCargoCreate_Data", parameter);
            if (ds.Tables.Count == 1)
            {
                List<dynamic> Brands = CommonMethods.CreateInstanceList(ds.Tables[0]);//
               
                list = new List<object> { Brands};
            }
            return list;
        }
    }
}
