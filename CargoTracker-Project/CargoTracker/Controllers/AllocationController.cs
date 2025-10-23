using DataAccessLayer.Tables;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class AllocationController : Controller
    {
        // GET: Allocation
        public ActionResult Allocation_View()
        {
            //get orderList
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetAllocationData("All");

                if (list.Count > 0)
                {
                    ViewBag.Shippers = list[0];
                    ViewBag.Brands = list[1];

                }
                
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.AllocateList = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetAllocationList();
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            catch(Exception ex)
            {
                throw ex;

            }
            finally
            {

            }

           

            return View();
        }

        public ActionResult Allocate_Create()
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetAllocationData("All");

                if (list.Count > 0)
                {
                    ViewBag.Shippers = list[0];
                    ViewBag.Brands = list[1];

                }
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get vendors

                    ViewBag.AllocateList = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetList();

                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
            finally
            {

            }
           
            return View();
        }

        public JsonResult GetInforById(string orderid,string brandid)
        {
            List<dynamic> list = new List<dynamic>();
            try
            {
                list = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetInfoByInvoice(orderid, brandid);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return Json(new { list = list }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInvoiceList(string shipperid,string brandid)
        {
            List<dynamic> list = new List<dynamic>();
            try
            {
                list = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetInvoiceList(shipperid, brandid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return Json(new { list = list }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInvoiceList2(string shipperid, string brandid)
        {
            List<dynamic> list = new List<dynamic>();
            try
            {
                list = DataAccessLayer.Repository.PostLogin.AllocationRepo.GetInvoiceList2(shipperid, brandid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return Json(new { ddlshipper = list[0],editdata=list[1] }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //public JsonResult SaveAllocation(List<CargoAllocation> allocation)
        public JsonResult SaveAllocation(CargoAllocation[] allocation)
        {
            string res = "";
            List<dynamic> list = new List<dynamic>();
            try
            {
                if(allocation.Count()>0)
                {

                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    for(int i=1;i< allocation.Count();i++)
                    {
                        parameters.Add("$orderid",allocation[i].orderid.ToString());
                        parameters.Add("$AllocateQty", allocation[i].AllocateQty.ToString());
                        parameters.Add("$BalanceQty", allocation[i].BalanceQty.ToString());
                        parameters.Add("$shipperid", allocation[i].shipperid.ToString());
                        parameters.Add("$brandid", allocation[i].brandid.ToString());
                        parameters.Add("$AvailbleQty", allocation[i].AvailbleQty.ToString());
                        parameters.Add("$mode", "I");
                        parameters.Add("$User_id", Session["User_Id"].ToString());
                        list = DataAccessLayer.Repository.PostLogin.AllocationRepo.SaveAllocation(parameters);//, out list);
                        parameters.Clear();
                    }

                }

                return Json(new { result = list[0], allocatedata = list[1] }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

           
        }


        public JsonResult UpdateAllocation(CargoAllocation[] allocation)
        {
            string res = "";
            try
            {
                List<dynamic> list = new List<dynamic>();
                if (allocation.Count() > 0)
                {

                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    for (int i = 1; i < allocation.Count(); i++)
                    {
                        parameters.Add("$orderid", allocation[i].orderid.ToString());
                        parameters.Add("$AllocateQty", allocation[i].AllocateQty.ToString());
                        parameters.Add("$BalanceQty", allocation[i].BalanceQty.ToString());
                        parameters.Add("$shipperid", allocation[i].shipperid.ToString());
                        parameters.Add("$brandid", allocation[i].brandid.ToString());
                        parameters.Add("$AvailbleQty", allocation[i].AvailbleQty.ToString());
                        parameters.Add("$mode", "U");
                        parameters.Add("$User_id", Session["User_Id"].ToString());
                        list = DataAccessLayer.Repository.PostLogin.AllocationRepo.SaveAllocation(parameters);//, out list);
                        parameters.Clear();
                    }

                }
                return Json(new { result = list[0], allocatedata = list[1] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }


        }

        public String ExportToExcel(FormCollection collection)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "Allocate";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {


                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }



                    DataTable table = DataAccessLayer.Repository.PostLogin.AllocationRepo.ExportToExcel(parameters);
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

        public String ExportToExcel_View(FormCollection collection)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "Allocate_View";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.AllocationRepo.ExportToExcel_View(parameters, type);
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

        public PartialViewResult SearchAllocation(FormCollection collection)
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
                    parameters.Add("$User_Id", Convert.ToInt32(Session["User_Id"]).ToString());
                    parameters.Add("$type", "create");

                    //parameters["$toDate"] = Convert.ToDateTime(parameters["$toDate"]).AddDays(1).ToString("dd-MMM-yyyy");
                    List<dynamic> AllocateList = DataAccessLayer.Repository.PostLogin.AllocationRepo.SearchAllocattion(parameters);
                    ViewBag.AllocateList = AllocateList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_searchAllocateCreate");
        }
        public PartialViewResult SearchViewAllocation_Data(FormCollection collection)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    string type = "View";
                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    parameters.Add("$User_Id", Convert.ToInt32(Session["User_Id"]).ToString());
                    //parameters.Add("$type", "View");

                    //parameters["$toDate"] = Convert.ToDateTime(parameters["$toDate"]).AddDays(1).ToString("dd-MMM-yyyy");
                    List<dynamic> AllocateList = DataAccessLayer.Repository.PostLogin.AllocationRepo.SearchViewAllocation_Data(parameters, type);
                    ViewBag.AllocateList = AllocateList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_SearchAllocationView");
        }

        public JsonResult DeleteById(string allocationId)
        {
            string res = "0";
            try
            {
                res = DataAccessLayer.Repository.PostLogin.AllocationRepo.DeleteById(allocationId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return Json(new { result = res }, JsonRequestBehavior.AllowGet);
        }
    }
}