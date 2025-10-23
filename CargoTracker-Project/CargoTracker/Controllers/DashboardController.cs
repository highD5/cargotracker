using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Dashboard
        public ActionResult Admin_Index()
        {
            List<object> list = DataAccessLayer.Repository.PostLogin.Arrival.GetRemoteCargoArraivalData("All");

            if (list.Count > 0)
            {
                ViewBag.Shippers = list[0];
                ViewBag.Brands = list[1];

            }
            try
            {
                //if (FromDate != null && ToDate != null)
                //{
                //    ViewBag.ShipperWiseDetailsList = DataAccessLayer.Repository.PostLogin.Dashboard.GetSearchInfoList(FromDate, ToDate);
                //}
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    DataSet ds = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminArrivalList();
                    ViewBag.RemoteCargoArrivalList = ds.Tables[0];
                    ViewBag.ShipperWiseDetailsList = ds.Tables[1];
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }

                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public ActionResult Customer_Index()
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                    ViewBag.RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminArrivalListCutomer(Session["User_Id"].ToString());
                    ViewBag.CustomerArrivalList = DataAccessLayer.Repository.PostLogin.Dashboard.GetCustomerArrivalList(Session["User_Id"].ToString());
                    watch.Stop();
                    Console.WriteLine(watch.ElapsedMilliseconds);
                    // ViewBag.ShipperWiseDetailsList = DataAccessLayer.Repository.PostLogin.Dashboard.GetShipperWiseList();
                }

                else
                {
                    return RedirectToAction("Login", "Home");
                }
                
                
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public ActionResult Customer_Container_Status(string Bid, string oid)
        {
            try
            {
                if (Bid != null)
                {
                    ViewBag.CustContainerInfo = DataAccessLayer.Repository.PostLogin.Dashboard.GetCustomerContainerList(Bid, oid, "info");
                    ViewBag.BrandId = ViewBag.CustContainerInfo[0].BrandId;
                    ViewBag.orderid = ViewBag.CustContainerInfo[0].orderId;
                }
                ViewBag.CustContainerStatus = DataAccessLayer.Repository.PostLogin.Dashboard.GetCustomerContainerList(Bid, Convert.ToString(ViewBag.OrderId), "status");
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public ActionResult Customer_Truck_Status(string Bid, string oid)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    if (Bid != null)
                    {

                        ViewBag.CustomerTruckInfo = DataAccessLayer.Repository.PostLogin.Dashboard.GetCustomerContainerList(Bid, oid, "info");
                        ViewBag.BrandId = ViewBag.CustomerTruckInfo[0].BrandId;
                        ViewBag.orderid = ViewBag.CustomerTruckInfo[0].orderId;
                    }
                    ViewBag.TruckStatus = DataAccessLayer.Repository.PostLogin.Dashboard.GetCustomerTruckStatus(Convert.ToString(ViewBag.BrandId), Convert.ToString(ViewBag.orderid));

                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public ActionResult Remote_Index()
        {
            return View();
        }

        public ActionResult Admin_container_status(string id=null, string shipperid = null)
        {
            try
            {
                if (id != null)
                {
                    List<object> list = DataAccessLayer.Repository.PostLogin.Dashboard.GetInvoiceList( Convert.ToInt32(id));
                    ViewBag.AdminContainerInfo = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminContainerList(id, shipperid, "info");
                    ViewBag.BrandId = ViewBag.AdminContainerInfo[0].BrandId;
                    ViewBag.ShipperId = ViewBag.AdminContainerInfo[0].ShipperId;
                    //shipperid = ViewBag.ShipperId;
                    if (list.Count > 0)
                    {
                        ViewBag.GetInvoiceList = list[0];
                       
                    }

                }

                ViewBag.ContainerStatus = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminContainerList(id, Convert.ToString(ViewBag.ShipperId), "status");
                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }
        public ActionResult Admin_truck_details(string id = null,string shipperid = null)
        {
            try
            {
                if (id != null)
                {
                    ViewBag.AdminContainerInfo = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminContainerList(id, shipperid, "info");
                    ViewBag.BrandId = ViewBag.AdminContainerInfo[0].BrandId;
                    ViewBag.ShipperId = ViewBag.AdminContainerInfo[0].ShipperId;
                }
                ViewBag.TruckStatus = DataAccessLayer.Repository.PostLogin.Dashboard.GetAdminTruckStatusList(Convert.ToString(ViewBag.BrandId), Convert.ToString(ViewBag.ShipperId));

                return View();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        public String ExportToExcel_Arrival(FormCollection collection)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                //VarietiesController mVarietiesController = null;
                string type = "ShipperWise";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.Dashboard.ExportToExcel_Arrival(parameters, type);
                    csvSavedLocationPath = new VarietiesController().ListToExcel(table, type, Server, Request);
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return "http://" + csvSavedLocationPath;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public String ExportToExcel_Shipper(FormCollection collection, string FromDate, string ToDate, string ShipperId,string BrandId)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                //VarietiesController mVarietiesController = null;
                string type = "AdminArrival";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.Dashboard.ExportToExcel_Shipper(parameters, type);
                    csvSavedLocationPath = new VarietiesController().ListToExcel(table, type, Server, Request);
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return "http://" + csvSavedLocationPath;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        //public ActionResult GetDataByDate(string FromDate, string ToDate)
        //{
        //    try
        //    {
        //        if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
        //        {
        //            ViewBag.ShipperWiseDetailsList = DataAccessLayer.Repository.PostLogin.Dashboard.GetSearchInfoList(FromDate, ToDate);
        //        }
        //        else
        //        {
        //            return RedirectToAction("Login" , "Home");
        //        }
        //        return View();
        //    }
        //    catch(Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }

        //}

        public PartialViewResult SearchData(FormCollection collection)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    List<dynamic> ShipperList = DataAccessLayer.Repository.PostLogin.Dashboard.SearchData(parameters);
                    ViewBag.ShipperWiseDetailsList = ShipperList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_shipperwisefilterView");
        }
        public String ExportToExcel_TruckDetails(FormCollection collection,string BrandId, string ShipperId)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "Truck_Details";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {


                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }



                    DataTable table = DataAccessLayer.Repository.PostLogin.Dashboard.ExportToExcel_TruckDetails(parameters, type);
                    csvSavedLocationPath = new VarietiesController().ListToExcel(table, type, Server, Request);
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return "http://" + csvSavedLocationPath;




            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public String ExportToExcel_ContainerStatus(FormCollection collection, string BrandId, string ShipperId)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "Container_Status";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {


                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }



                    DataTable table = DataAccessLayer.Repository.PostLogin.Dashboard.ExportToExcel_ContainerStatus(parameters, type);
                    csvSavedLocationPath = new VarietiesController().ListToExcel(table, type, Server, Request);
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return "http://" + csvSavedLocationPath;




            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public PartialViewResult SearchDataInvoice(FormCollection collection)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    List<dynamic> InvoiceList = DataAccessLayer.Repository.PostLogin.Dashboard.SearchDataInvoice(parameters);
                    ViewBag.InvoiceList = InvoiceList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_ContainerStatusDetailsByFilter");
        }
        public String ExportToExcel_OrderStatus(FormCollection collection)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                //VarietiesController mVarietiesController = null;
                string type = "OrderStatus";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.Dashboard.ExportToExcel_OrderStatus(parameters, type);
                    csvSavedLocationPath = new VarietiesController().ListToExcel(table, type, Server, Request);
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return "http://" + csvSavedLocationPath;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
    }
}