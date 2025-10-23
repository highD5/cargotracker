using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CommonUtility;
using DataAccessLayer.Tables;

namespace CargoTracker.Controllers
{
    public class ShippersController : Controller
    {
        // GET: Shippers
        public ActionResult Shippers_View()
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get varieties
                    ViewBag.ShipperList = DataAccessLayer.Repository.PostLogin.ShipperRepo.GetShipperList();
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
        public ActionResult Shippers_Create(string id = null)
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get country from application object
                    DataTable dtcountry = (DataTable)(System.Web.HttpContext.Current.Application["dtCountry"]);
                    var listCountry = CommonMethods.CreateInstanceList<Country>(dtcountry);
                    ViewBag.Countries = listCountry;

                    if (id != null)
                    {
                        //get vendor by id to edit
                        ViewBag.shipperInfo = DataAccessLayer.Repository.PostLogin.ShipperRepo.GetShipperList(id);
                        ViewBag.shipperId = ViewBag.shipperInfo[0].ShipperId;
                        ViewBag.currentCountryId = ViewBag.shipperInfo[0].CountryId;
                    }
                    else
                    {
                        ViewBag.shipperId = "0";
                        ViewBag.currentCountryId = null;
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
        public JsonResult SaveShipper(FormCollection collection)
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


                res = DataAccessLayer.Repository.PostLogin.ShipperRepo.SaveShipper(parameters);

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
        public JsonResult GetStatesByCountry(String country_id)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString().Trim() != "")
                {
                    DataTable dtCountry = (DataTable)(System.Web.HttpContext.Current.Application["dtCountry"]);
                    DataTable dtstate = (DataTable)(System.Web.HttpContext.Current.Application["dtState"]);
                    var list = CommonMethods.CreateInstanceList<State>(dtstate).Where(i => i.CountryId == Convert.ToInt32(country_id)).ToList();
                    Country country = CommonMethods.CreateInstanceList<Country>(dtCountry).FirstOrDefault(i => i.CountryId == Convert.ToInt32(country_id));
                    return Json(new { States = list, Phone_Code = country.PhoneCode }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { data = "sessionOut" }, JsonRequestBehavior.AllowGet);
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
        public JsonResult GetCitiesByState(String state_id)
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString().Trim() != "")
                {
                    DataTable dtcity = (DataTable)(System.Web.HttpContext.Current.Application["dtCity"]);

                    var list = CommonMethods.CreateInstanceList<City>(dtcity).Where(i => i.StateId == Convert.ToInt32(state_id));//DataAccessLayer.Repository.PostLogin.CommonRepo.GetCitiesByStates(Convert.ToInt32(state_id));
                    return Json(list, JsonRequestBehavior.AllowGet);
                }
                else
                    return Json(new { data = "sessionOut" }, JsonRequestBehavior.AllowGet);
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
                string type = "shipper";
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