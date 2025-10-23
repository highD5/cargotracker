using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class BrandsController : Controller
    {
        // GET: Brands
        public ActionResult Brands_View()
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get vendors
                    ViewBag.BrandList = DataAccessLayer.Repository.PostLogin.BrandRepo.GetBrandsList();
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

        public ActionResult Brands_Create(string id = null)
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    //get vendor type
                    string vendorid = "0";
                    ViewBag.VarityType = DataAccessLayer.Repository.PostLogin.BrandRepo.GetVarityType();
                    if (id != null)
                    {
                        //get vendor by id to edit
                        ViewBag.BrandInfo = DataAccessLayer.Repository.PostLogin.BrandRepo.GetBrandsList(id);
                        ViewBag.brandId = ViewBag.BrandInfo[0].BrandId;
                    }
                    else
                    {
                        ViewBag.brandId = "0";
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
        public JsonResult SaveBrand(FormCollection collection)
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

                res = DataAccessLayer.Repository.PostLogin.BrandRepo.SaveBrand(parameters);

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
        public JsonResult DeleteBrand(int brid)
        {
            try
            {
                string res = "0";

                ViewBag.Res = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList(brid.ToString(), "B");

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
                string type = "brand";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {


                    Dictionary<String, String> parameters = new Dictionary<String, String>();


                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }



                    DataTable table = DataAccessLayer.Repository.PostLogin.VarietyRepo.ExportToExcel(parameters,type);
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

        public ActionResult webcam()
        {
            return View();
        }

        public string UploadWebCamImage(string imageData)
        {
            string filename = Server.MapPath("~/UploadWebcamImages/webcam_") + DateTime.Now.ToString().Replace("/", "-").Replace(" ", "_").Replace(":", "") + ".png";
            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    byte[] data = Convert.FromBase64String(imageData);
                    bw.Write(data);
                    bw.Close();
                }
            }
            return "success";
        }
    }
}