using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class VarietiesController : Controller
    {
        // GET: Varieties
        public ActionResult Varieties_View()
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get varieties
                    ViewBag.VarietiesList = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList(null,"x");
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
                

                return View();
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
          
        }
        public ActionResult Varieties_Create(string id = null)
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    if (id != null)
                    {
                        //get vendor by id to edit
                        ViewBag.varietyInfo = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList(id,"x");
                        ViewBag.varietyid = ViewBag.varietyInfo[0].varietyId;
                    }
                    else
                    {
                        ViewBag.varietyid = "0";
                    }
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

        [HttpPost]
        public JsonResult SaveVarity(FormCollection collection)
        {
            try
            {
                string res = "0";
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                foreach (var key in collection.Keys)
                    parameters.Add("$" + key, collection[key.ToString()]);
                if (parameters.ContainsKey("$chkActive"))
                {
                    if (parameters["$chkActive"].ToString() == "on")
                    {
                        parameters["$chkActive"] = "1";
                    }
                    else
                    {
                        parameters["$chkActive"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$chkActive", "0");
                }
                parameters.Add("$User_id", Session["User_Id"].ToString());


                res = DataAccessLayer.Repository.PostLogin.VarietyRepo.SaveVariety(parameters);

                return Json(new { result = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }


        [HttpPost]
        public JsonResult DeleteVar(int varid)
        {
            try
            {
                string res = "0";
                
                ViewBag.Res = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList(varid.ToString(),"D");

                return Json(new { result = ViewBag.Res[0].res }, JsonRequestBehavior.AllowGet);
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
                string type = "variety";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                   

                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                 


                    DataTable table = DataAccessLayer.Repository.PostLogin.VarietyRepo.ExportToExcel(parameters, type);
                    csvSavedLocationPath = ListToExcel(table, type, Server, Request);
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


        public  String ListToExcel(DataTable table,string type, HttpServerUtilityBase Server, HttpRequestBase Request)
        {
            try
            {
                String csvSavedLocation = String.Empty;
                string NAME = "";
                if (type == "variety") 
                {
                  NAME = "Varieties";
                }
                else if (type == "brand")
                {
                  NAME = "Brands";
                }
                else if (type == "shipline")
                {
                    NAME = "Shipinglines";
                }
                else if (type == "UNL")
                {
                    NAME = "Unloading_Locations";
                }
                else if (type == "vendor")
                {
                    NAME = "Vendors";
                }
                else if (type == "shipper")
                {
                    NAME = "Shippers";
                }
                else if (type == "ShipperWise")
                {
                    NAME = "ShipperWise";
                }
                else if (type == "ShipperWise")
                {
                    NAME = "AdminArrival";
                }
                else if (type == "AdminArrival")
                {
                    NAME = "Arrivals";
                }
                else if (type == "User")
                {
                    NAME = "Users";
                }
                else if (type == "Order")
                {
                    NAME = "Orders";
                }
                else if(type=="Allocate")
                {
                    NAME = "Allocate";
                }
                else if (type == "Allocate_View")
                {
                    NAME = "Allocate_View";
                }
                else if (type == "Arrival")
                {
                    NAME = "Arrival";
                }
                else if (type == "Truck_Details")
                {
                    NAME = "Truck Details";
                }
                else if (type == "Container_Status")
                {
                    NAME = "Container Status";
                }
                else if (type == "OrderStatus")
                {
                    NAME = "Order Status";
                }
                string url = System.IO.Path.Combine(""+NAME+"-" + System.DateTime.Now.ToString("yyyyMMddHHmmss")  + ".csv");
                string workbookPath = System.IO.Path.Combine(Server.MapPath("~"), "ExportToExcel");
                if (!System.IO.Directory.Exists(workbookPath))
                {
                    System.IO.Directory.CreateDirectory(workbookPath);
                }
                workbookPath = System.IO.Path.Combine(workbookPath, url);
                DataAccessLayer.Repository.PostLogin.VarietyRepo.CreateCSV(table, workbookPath);
                csvSavedLocation = System.IO.Path.Combine(Request.Url.Authority, "ExportToExcel", url);


                return csvSavedLocation;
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