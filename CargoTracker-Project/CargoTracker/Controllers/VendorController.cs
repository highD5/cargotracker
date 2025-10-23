using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccessLayer;
using System.Data;
using CommonUtility;
using DataAccessLayer.Tables;

namespace CargoTracker.Controllers
{
    public class VendorController : Controller
    {
        // GET: Vendor
        public ActionResult Vendor_View()
        {
            try
            {

                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get vendors
                    ViewBag.VendorsList = DataAccessLayer.Repository.PostLogin.VendorRepo.GetVendorsList();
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

        public ActionResult Vendor_Create(string id=null)
        {

            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get country from application object
                    DataTable dtcountry = (DataTable)(System.Web.HttpContext.Current.Application["dtCountry"]);
                    var listCountry = CommonMethods.CreateInstanceList<Country>(dtcountry);
                    ViewBag.Countries = listCountry;

                    //get vendor type


                    string vendorid = "0";
                    ViewBag.VendorType = DataAccessLayer.Repository.PostLogin.VendorRepo.GetVendorType();
                    if (id != null)
                    {
                        //get vendor by id to edit
                        ViewBag.VendorInfo = DataAccessLayer.Repository.PostLogin.VendorRepo.GetVendorsList(id);
                        ViewBag.vendorid = ViewBag.VendorInfo[0].vendorid;
                    }
                    else
                    {
                        ViewBag.vendorid = "0";
                    }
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

        [HttpPost]
        public JsonResult SaveVendor(FormCollection collection)
        {
            try
            {
                
                    string res = "0";
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);
                    if (parameters.ContainsKey("$chkactive"))
                    {
                        if (parameters["$chkactive"].ToString() == "on")
                        {
                            parameters["$chkactive"] = "1";
                        }
                        else
                        {
                            parameters["$chkactive"] = "0";
                        }
                    }
                    else
                    {
                        parameters.Add("$chkactive", "0");
                    }

                    parameters.Add("$User_id", Session["User_Id"].ToString());

                    res = DataAccessLayer.Repository.PostLogin.VendorRepo.SaveVendor(parameters);

               

              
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
                string type = "vendor";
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