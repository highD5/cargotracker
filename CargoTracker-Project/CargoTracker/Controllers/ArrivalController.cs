using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace CargoTracker.Controllers
{
    public class ArrivalController : Controller
    {
        // GET: Arrival
        public ActionResult Arrival_AdminView()
        {
            ViewBag.CargoArrivalId = "0";
            List<object> list = DataAccessLayer.Repository.PostLogin.Arrival.GetRemoteCargoArraivalData("All");

            if (list.Count > 0)
            {
                ViewBag.Shippers = list[0];
                ViewBag.Brands = list[1];

            }
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.Arrival.GetRemoteCargoArrivalList("0", "View");
                }
                else
                {
                    RedirectToAction("Login", "Home");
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

        public ActionResult Arrival_AdminCreate(string id = null)
        {
            try
            {

                ViewBag.CargoArrivalId = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    List<object> list = DataAccessLayer.Repository.PostLogin.Arrival.GetArraivalData("All");

                    if (list.Count > 0)
                    {
                        ViewBag.Shippers = list[0];
                        ViewBag.Brands = list[1];
                        ViewBag.UnloadingLocation = list[2];
                        ViewBag.Origin = list[3];
                    }
                }
                if (id != null)
                {
                    //get GetRemoteCargoArraivalData by id to edit
                    ViewBag.RemoteCargoArraivalInfo = DataAccessLayer.Repository.PostLogin.Arrival.GetRemoteCargoArrivalList(id, "View");
                    ViewBag.CargoArrivalId = ViewBag.RemoteCargoArraivalInfo[0].CargoArrivalId;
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
        [HttpPost]
        public JsonResult GetVechileToShow(string ArrivalId)
        {
            try
            {
                
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.Arrival.GetRemoteCargoArrivalList(ArrivalId, "Image");
                }
                return Json(new { src = ViewBag.RemoteCargoArrivalList[0].Imgsrc }, JsonRequestBehavior.AllowGet);
            }
            catch( Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public JsonResult GetContainerToShow(string ContainerStuffingId, string type)
        {
            try
            {

                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.Arrival.GetImageContainer(ContainerStuffingId, type);
                }
                return Json(new { src = ViewBag.RemoteCargoArrivalList[0].Imgsrc }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public JsonResult ArrivalAdmin_Save(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    var files = Request.Files;
                    string imgSrc = "";
                    byte[] buf = null;
                    if (Request.Files.Count > 0)
                    {
                        HttpPostedFileBase file = files[0];
                        var fileName = Path.GetFileName(file.FileName);

                        //convert to binary and get base64 string to save
                        buf = CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream);

                        imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                    }



                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    parameters.Add("$VehiclePhoto", buf);
                    parameters.Add("$ImgSrc", imgSrc);

                    res = DataAccessLayer.Repository.PostLogin.Arrival.ArrivalAdmin_Save(parameters);


                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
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

        public JsonResult RemoteCargoArrival_SaveWebCam(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                     byte[] buf; string imgSrc;
                    var files = Request.Files;


                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    if (files != null && files.Count > 0)
                    {
                        HttpPostedFileBase file = files[0];
                        var fileName = Path.GetFileName(file.FileName);
                        buf = CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream);
                        parameters.Add("$User_id", Session["User_Id"].ToString());
                        parameters.Add("$VehiclePhoto", buf);
                        imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                        parameters["$ImgSrc"] = imgSrc;
                    }
                    else
                    {
                       // buf = Convert.FromBase64String(parameters["$ImgSrc"].ToString());
                        buf = CommonUtility.CommonMethods.CompressImage(parameters["$ImgSrc"].ToString(), 200, 200);
                        parameters.Add("$User_id", Session["User_Id"].ToString());
                        parameters.Add("$VehiclePhoto", buf);
                        imgSrc = "data:image/png;base64," + parameters["$ImgSrc"].ToString();
                        parameters["$ImgSrc"] = imgSrc;
                    }

                   

                    res = DataAccessLayer.Repository.PostLogin.Arrival.ArrivalAdmin_Save(parameters);


                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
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
                //VarietiesController mVarietiesController = null;
                string type = "Arrival";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }
                    DataTable table = DataAccessLayer.Repository.PostLogin.Arrival.ExportToExcel(parameters, type);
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
                    List<dynamic> RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.Arrival.SearchData(parameters);
                    ViewBag.RemoteCargoArrivalList = RemoteCargoArrivalList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_ArrivalDetailsByFilter");
        }
    }
}