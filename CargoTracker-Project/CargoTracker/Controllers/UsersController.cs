using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using CommonUtility;
using DataAccessLayer.Tables;

namespace CargoTracker.Controllers
{
    public class UsersController : Controller
    {
        // GET: Users
        public ActionResult Users_View()
        {
            if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
            {
                //get country from application object
                DataTable dtcountry = (DataTable)(System.Web.HttpContext.Current.Application["dtCountry"]);
                var listCountry = CommonMethods.CreateInstanceList<Country>(dtcountry);
                ViewBag.Countries = listCountry;
                //getUserList
                ViewBag.UserList = DataAccessLayer.Repository.PostLogin.UsersRepo.GetUsersList();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

          
            return View();
        }

        [HttpPost]
        public JsonResult SaveUser(FormCollection collection)
        {
            try
            {
                string res = "0";
                Dictionary<String, String> parameters = new Dictionary<String, String>();
                foreach (var key in collection.Keys)
                    parameters.Add("$" + key, collection[key.ToString()]);
                if (parameters.ContainsKey("$chkUActive"))
                {
                    if (parameters["$chkUActive"].ToString() == "on")
                    {
                        parameters["$chkUActive"] = "1";
                    }
                    else
                    {
                        parameters["$chkUActive"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$chkUActive", "0");
                }


                #region addrights
                if (parameters.ContainsKey("$office_Cargo_arrival"))
                {
                    if (parameters["$office_Cargo_arrival"].ToString() == "on")
                    {
                        parameters["$office_Cargo_arrival"] = "1";
                    }
                    else
                    {
                        parameters["$office_Cargo_arrival"] = "0";
                    }
                }
               else
                {
                    parameters.Add("$office_Cargo_arrival", "0");
                }

                if (parameters.ContainsKey("$office_Cargo_Unloading"))
                {
                    if (parameters["$office_Cargo_Unloading"].ToString() == "on")
                    {
                        parameters["$office_Cargo_Unloading"] = "1";
                    }
                    else
                    {
                        parameters["$office_Cargo_Unloading"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$office_Cargo_Unloading", "0");
                }

                if (parameters.ContainsKey("$office_Manage_Master"))
                {
                    if (parameters["$office_Manage_Master"].ToString() == "on")
                    {
                        parameters["$office_Manage_Master"] = "1";
                    }
                    else
                    {
                        parameters["$office_Manage_Master"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$office_Manage_Master", "0");
                }

                if (parameters.ContainsKey("$office_Manage_User"))
                {
                    if (parameters["$office_Manage_User"].ToString() == "on")
                    {
                        parameters["$office_Manage_User"] = "1";
                    }
                    else
                    {
                        parameters["$office_Manage_User"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$office_Manage_User", "0");
                }

                if (parameters.ContainsKey("$remote_arrivalport"))
                {
                    if (parameters["$remote_arrivalport"].ToString() == "on")
                    {
                        parameters["$remote_arrivalport"] = "1";
                    }
                    else
                    {
                        parameters["$remote_arrivalport"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$remote_arrivalport", "0");
                }

                if (parameters.ContainsKey("$remote_unloadingport"))
                {
                    if (parameters["$remote_unloadingport"].ToString() == "on")
                    {
                        parameters["$remote_unloadingport"] = "1";
                    }
                    else
                    {
                        parameters["$remote_unloadingport"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$remote_unloadingport", "0");
                }

                if (parameters.ContainsKey("$remote_contstuffing"))
                {
                    if (parameters["$remote_contstuffing"].ToString() == "on")
                    {
                        parameters["$remote_contstuffing"] = "1";
                    }
                    else
                    {
                        parameters["$remote_contstuffing"] = "0";
                    }
                }
                else
                {
                    parameters.Add("$remote_contstuffing", "0");
                }

                #endregion addrights

                parameters.Add("$sessionUserId", Session["User_Id"].ToString()); 
                res = DataAccessLayer.Repository.PostLogin.UsersRepo.SaveUser(parameters);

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
        public JsonResult GetUserInfo_ById(string id)
        {
            try
            {
                string res = "0";

                ViewBag.UserInfo = DataAccessLayer.Repository.PostLogin.UsersRepo.GetUsersList(id);
                return Json(new { data=ViewBag.UserInfo }, JsonRequestBehavior.AllowGet);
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
                //VarietiesController mVarietiesController = null;
                string type = "User";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.UsersRepo.ExportToExcel(parameters, type);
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