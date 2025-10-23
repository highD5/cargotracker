using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class ShippingLinesController : Controller
    {
        // GET: ShippingLines
        public ActionResult ShippingLines_View()
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get varieties
                    ViewBag.ShippingList = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.GetShippingList();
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
        public ActionResult ShippingLines_Create(string id = null)
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    if (id != null)
                    {
                        //get vendor by id to edit
                        ViewBag.shippingInfo = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.GetShippingList(id);
                        ViewBag.shippingid = ViewBag.shippingInfo[0].ShippingLineId;
                    }
                    else
                    {
                        ViewBag.shippingid = "0";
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
        public JsonResult SaveShippingline(FormCollection collection)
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


                res = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.SaveShippingline(parameters);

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

        public String ExportToExcel(FormCollection collection)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "shipline";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {


                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }



                    DataTable table = DataAccessLayer.Repository.PostLogin.VarietyRepo.ExportToExcel(parameters, type);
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