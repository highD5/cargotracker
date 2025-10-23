using CommonUtility;
using DataAccessLayer.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class RemoteUserController : Controller
    {
        // GET: RemoteUser
        public ActionResult RemoteCargoArrival_View()
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    ViewBag.RemoteCargoArrivalList = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoArrivalList(Session["User_Id"].ToString());
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }

                return View();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            finally
            {

            }

        }
        public ActionResult RemoteCargoArrival_Create(string id = null)
        {
            try
            {
                //string id = null;
                ViewBag.CargoArrivalId = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    if (Request.Browser.IsMobileDevice)
                    {
                        ViewBag.IsMobile = "1";
                    }
                    else
                    {
                        ViewBag.IsMobile = "0";
                    }

                    List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoArraivalData("All");

                    if (list.Count > 0)
                    {
                        ViewBag.Shippers = list[0];
                        ViewBag.Brands = list[1];
                        ViewBag.UnloadingLocation = list[2];
                        ViewBag.Origin = list[3];
                    }

                    if (id != null)
                    {
                        //get GetRemoteCargoArraivalData by id to edit
                        ViewBag.RemoteCargoArraivalInfo = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoArrivalList(Session["User_Id"].ToString(), id);
                        ViewBag.CargoArrivalId = ViewBag.RemoteCargoArraivalInfo[0].CargoArrivalId;
                    }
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
        public JsonResult RemoteCargoArrival_Save(FormCollection collection)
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
                        buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(buf), 150, 150);
                        imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                    }



                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    // parameters.Add("$VehiclePhoto", buf);
                    parameters.Add("$ImgSrc", imgSrc);

                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteCargoArrival_Save(parameters);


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
                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    var files = Request.Files;
                    string imgSrc = "";
                    byte[] buf = null;
                    if (parameters["$isUpload"].ToString()=="1")
                    {
                        if (Request.Files.Count > 0)
                        {
                            HttpPostedFileBase file = files[0];
                            var fileName = Path.GetFileName(file.FileName);

                            //convert to binary and get base64 string to save
                            buf = CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream);

                            imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                            buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(buf), 150, 150);
                            imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);

                            parameters["$ImgSrc"] = imgSrc;
                        }
                    }
                    else
                    {
                        //buf = CommonUtility.CommonMethods.CompressImage(parameters["$ImgSrc"].ToString(), 150, 150);
                       

                        // imgSrc = "data:image/png;base64," + Convert.ToBase64String(buf);
                        parameters["$ImgSrc"] = imgSrc;
                    }
                    parameters.Add("$User_id", Session["User_Id"].ToString());



                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteCargoArrival_Save(parameters);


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
        public ActionResult RemoteCargoUnloading_View()
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.RemoteCargoUnloadingList = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoUnloadingList(Session["User_Id"].ToString());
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
        public ActionResult RemoteCargoUnloading_Create(string id = null)
        {
            ViewBag.CargoUnloadingId = "0";
            if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
            {
                if (Request.Browser.IsMobileDevice)
                {
                    ViewBag.IsMobile = "1";
                }
                else
                {
                    ViewBag.IsMobile = "0";
                }
                if (id == null)
                {
                    List<object> list =

        DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoUnloadingData();
                    List<object> list1 = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetUnloadingData();
                    List<object> list2 = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoArraivalData("All");
                    if (list.Count > 0)
                    {
                        ViewBag.VehicleNo = list[0];
                        ViewBag.UnloadingList = list1[0];
                        ViewBag.Shippers = list2[0];
                        ViewBag.Brands = list2[1];
                    }
                }


                if (id != null)
                {
                    List<object> list1 =

        DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoUnloadingData(id);
                    List<object> list2 = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetUnloadingData(id);
                    List<object> list3 = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoArraivalData("All");

                    if (list1.Count > 0)
                    {
                        ViewBag.VehicleNo = list1[0];
                        ViewBag.UnloadingList = list2[0];
                        ViewBag.Shippers = list3[0];
                        ViewBag.Brands = list3[1];



                    }
                    //get GetRemoteCargoArraivalData by id to edit
                    ViewBag.RemoteCargoUnloadingInfo = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoUnloadingList(Session["User_Id"].ToString(), id);
                    ViewBag.CargoUnloadingId = ViewBag.RemoteCargoUnloadingInfo[0].CargoUnloadingId;
                    ViewBag.RecdWt = ViewBag.RemoteCargoUnloadingInfo[0].RECDWT;
                    ViewBag.NetWt = ViewBag.RemoteCargoUnloadingInfo[0].NETTWT;
                }
                else
                {
                    ViewBag.RecdWt = 0;
                    ViewBag.NetWt = 0;
                }

            }

            else
            {
                RedirectToAction("Login", "Home");
            }

            return View();
        }

        [HttpPost]
        public JsonResult RemoteCargoUnloading_Save(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    var files = Request.Files;
                    byte[] buf = null;
                    byte[] buf1 = null;
                    byte[] buf2 = null;

                    string imgSrc = "";
                    string imgSrc1 = "";
                    string imgSrc2 = "";
                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    if (parameters["$mode"].ToString() == "I")
                    {
                        if (Request.Files.Count > 0)
                        {
                            int index = 0;
                            if (parameters.ContainsKey("$isvehicle"))
                            {
                                HttpPostedFileBase file = files[index++];
                                var fileName = Path.GetFileName(file.FileName); ////Getting the Vechicle Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                            }
                             if(parameters.ContainsKey("$issupplier"))
                            {
                                HttpPostedFileBase file1 = files[index++];
                                var fileName1 = Path.GetFileName(file1.FileName);   ////              Getting the Supplier invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);
                            }
                             if(parameters.ContainsKey("$isslip"))
                            {
                                HttpPostedFileBase file2 = files[index++];
                                var fileName2 = Path.GetFileName(file2.FileName);   //// Getting the Weighment Slip Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                            }
                        }
                    }
                    else
                    {

                        if (Request.Files.Count > 0)
                        {
                            int fileIndex = 0;
                            if (!parameters.ContainsKey("$VechlSrc"))
                            {
                                HttpPostedFileBase file = files[fileIndex++];
                                var fileName = Path.GetFileName(file.FileName); //// Getting the Vechicle Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);


                            }
                            if (!parameters.ContainsKey("$SupplierSrc"))
                            {
                                HttpPostedFileBase file1 = files[fileIndex++];

                                var fileName1 = Path.GetFileName(file1.FileName);

                                //// Getting the Supplier invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);

                            }
                            if (!parameters.ContainsKey("$SlipSrc"))
                            {
                                HttpPostedFileBase file2 = files[fileIndex++];
                              //  HttpPostedFileBase file2 = files[0];
                                //HttpPostedFileBase file2 = files[2];
                                var fileName2 = Path.GetFileName(file2.FileName);  //// Getting the Weighment Slip Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                            }
                        }
                        else
                        {
                            imgSrc = parameters["$VechlSrc"].ToString();
                            imgSrc1 = parameters["$SupplierSrc"].ToString();
                            imgSrc2 = parameters["$SlipSrc"].ToString();
                        }
                    }

                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    // parameters.Add("$VEHICLEPHOTOPic", buf);
                    parameters.Add("$Vech_ImgSrc", imgSrc);

                    // parameters.Add("$SUPPLIERINVOICEPic", buf1);
                    parameters.Add("$Supplier_ImgSrc", imgSrc1);

                    // parameters.Add("$WEIGHMENTSLIPPic", buf2);
                    parameters.Add("$WeighmentSlip_ImgSrc", imgSrc2);

                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteCargoUnloading_Save(parameters);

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
        public JsonResult RemoteCargoUnloading_SaveWebCam(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    parameters.Add("$User_id", Session["User_Id"].ToString());

                    var files = Request.Files;
                    byte[] buf = null;
                    byte[] buf1 = null;
                    byte[] buf2 = null;

                    string imgSrc = "";
                    string imgSrc1 = "";
                    string imgSrc2 = "";
                    int index = 0;

                    #region upload_clik_vechile 
                    if (parameters["$isUpload"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$isvehicle"))
                            {
                                HttpPostedFileBase file = files[index++];
                                var fileName = Path.GetFileName(file.FileName); ////Getting the Vechicle Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                                parameters["$Vech_ImgSrc"] = imgSrc;
                            }

                        }
                    }
                    else
                    {
                        if (parameters["$Vech_ImgSrc"].ToString() != "0")
                        {

                            buf = CommonUtility.CommonMethods.CompressImage(parameters["$Vech_ImgSrc"].ToString(), 150, 150);
                            imgSrc = "data:image/png;base64," + Convert.ToBase64String(buf);//parameters["$Vech_ImgSrc"].ToString();
                            parameters["$Vech_ImgSrc"] = imgSrc;
                        }
                        else
                        {
                            parameters["$Vech_ImgSrc"] = "0";
                        }
                    }
                    #endregion


                    #region upload_clik_invoicesupplier 
                    if (parameters["$isUpload1"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$issupplier"))
                            {
                                HttpPostedFileBase file1 = files[index++];
                                var fileName1 = Path.GetFileName(file1.FileName);   ////              Getting the Supplier invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);
                                parameters["$Supplier_ImgSrc"] = imgSrc1;
                            }

                        }
                    }
                    else
                    {
                        if (parameters["$Supplier_ImgSrc"].ToString() != "0")
                        {
                             buf1 = CommonUtility.CommonMethods.CompressImage(parameters["$Supplier_ImgSrc"].ToString(), 150, 150);
                            imgSrc1 = "data:image/png;base64," + Convert.ToBase64String(buf1);// parameters["$Supplier_ImgSrc"].ToString();
                            parameters["$Supplier_ImgSrc"] = imgSrc1;

                        }
                        else
                        {
                            parameters["$Supplier_ImgSrc"] = "0";
                        }
                    }
                    #endregion

                    #region upload_clik_slip 
                    if (parameters["$isUpload2"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$isslip"))
                            {
                                HttpPostedFileBase file2 = files[index++];
                                var fileName2 = Path.GetFileName(file2.FileName);   //// Getting the Weighment Slip Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                                parameters["$WeighmentSlip_ImgSrc"] = imgSrc2;
                            }

                        }
                    }
                    else
                    {
                        if (parameters["$WeighmentSlip_ImgSrc"].ToString() != "0")
                        {
                            buf2 = CommonUtility.CommonMethods.CompressImage(parameters["$WeighmentSlip_ImgSrc"].ToString(), 150, 150);
                            imgSrc2 = "data:image/png;base64," + Convert.ToBase64String(buf2); //parameters["$WeighmentSlip_ImgSrc"].ToString();
                            parameters["$WeighmentSlip_ImgSrc"] = imgSrc2;
                        }
                        else
                        {
                            parameters["$WeighmentSlip_ImgSrc"] = "0";
                        }
                    }
                    #endregion




                    
                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteCargoUnloading_Save(parameters);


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
        public ActionResult RemoteContainerStuffing_View()
        {
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    ViewBag.RemoteContainerStuffingList = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteContainerStuffingList(Session["User_Id"].ToString());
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
        public ActionResult RemoteContainerStuffing_Create(string id = null)
        {
            try
            {
                ViewBag.ContainerStuffingId = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    if (Request.Browser.IsMobileDevice)
                    {
                        ViewBag.IsMobile = "1";
                    }
                    else
                    {
                        ViewBag.IsMobile = "0";
                    }
                    List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteContainerStuffing("All");

                    if (list.Count > 0)
                    {
                        ViewBag.Shippers = list[0];
                        ViewBag.Brands = list[1];
                        ViewBag.Shipperinvoice = list[2];
                        ViewBag.ContainerNo = list[3];
                    }
                }
                if (id != null)
                {
                    //get GetRemoteCargoArraivalData by id to edit
                    ViewBag.RemoteContainerStuffingInfo = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteContainerStuffingList(Session["User_Id"].ToString(), id);
                    ViewBag.ContainerStuffingId = ViewBag.RemoteContainerStuffingInfo[0].ContainerStuffingId;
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
        public JsonResult RemoteContainerStuffing_Save(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    var files = Request.Files;
                    byte[] buf = null;
                    byte[] buf1 = null;
                    byte[] buf2 = null;

                    string imgSrc = "";
                    string imgSrc1 = "";
                    string imgSrc2 = "";
                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    if (parameters["$NoBags"].ToString().Trim() == "")
                    {
                        parameters["$NoBags"] = "0";
                    }

                    if (parameters["$mode"].ToString() == "I")
                    {
                        if (Request.Files.Count > 0)
                        {

                            int index = 0;
                            if (parameters.ContainsKey("$isliner"))
                            {
                                HttpPostedFileBase file = files[index++];
                                var fileName = Path.GetFileName(file.FileName);   //// Getting the LinerSeal Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);

                            }

                            if (parameters.ContainsKey("$iscustom"))
                            {
                                HttpPostedFileBase file1 = files[index++];
                                var fileName1 = Path.GetFileName(file1.FileName);   ////                    Getting the CustomSeal invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);
                            }

                            if (parameters.ContainsKey("$isfumi"))
                            {
                                HttpPostedFileBase file2 = files[index++];
                                var fileName2 = Path.GetFileName(file2.FileName);   ////         Getting the CustomSeal invoice Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                            }

                            }
                    }
                    else
                    {
                        if (Request.Files.Count > 0)
                        {
                            int fileIndex = 0;

                            if (!parameters.ContainsKey("$LinerSrc"))
                            {
                                


                                HttpPostedFileBase file = files[fileIndex++];
                                // HttpPostedFileBase file = files[0];
                                var fileName = Path.GetFileName(file.FileName); ////         Getting the Vechicle Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                            }

                            if (!parameters.ContainsKey("$CustomSrc"))
                            {
                                HttpPostedFileBase file1 = files[fileIndex++];
                               // HttpPostedFileBase file1 = files[1];
                                var fileName1 = Path.GetFileName(file1.FileName);

                                //// Getting the Supplier invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);
                            }

                            if (!parameters.ContainsKey("$FumigationSrc"))
                            {
                                HttpPostedFileBase file2 = files[fileIndex++];
                                //HttpPostedFileBase file2 = files[2];
                                var fileName2 = Path.GetFileName(file2.FileName);

                                //// Getting the Weighment Slip Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                            }


                        }
                        else
                        {
                            imgSrc = parameters["$LinerSrc"].ToString();
                            imgSrc1 = parameters["$CustomSrc"].ToString();
                            imgSrc2 = parameters["$FumigationSrc"].ToString();
                        }
                    }



                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    // parameters.Add("$LINERSEALPHOTO", buf);
                    parameters.Add("$LinerImgSrc", imgSrc);

                    // parameters.Add("$CONTAINERPHOTO", buf1);
                    parameters.Add("$CustomImgSrc", imgSrc1);

                    // parameters.Add("$Fumigationphoto", buf2);
                    parameters.Add("$FumigationImgSrc", imgSrc2);



                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteContainerStuffing_Save(parameters);
                    //Session["NewOrderId"] = res;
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
        public JsonResult RemoteContainerStuffing_SaveWebCam(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    Dictionary<String, object> parameters = new Dictionary<String, object>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    parameters.Add("$User_id", Session["User_Id"].ToString());

                    if (parameters["$NoBags"].ToString().Trim() == "")
                    {
                        parameters["$NoBags"] = "0";
                    }

                        var files = Request.Files;
                    byte[] buf = null;
                    byte[] buf1 = null;
                    byte[] buf2 = null;

                    string imgSrc = "";
                    string imgSrc1 = "";
                    string imgSrc2 = "";
                    int index = 0;

                    #region upload_clik_vechile 
                    if (parameters["$isUpload"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$isliner"))
                            {
                                HttpPostedFileBase file = files[index++];
                                var fileName = Path.GetFileName(file.FileName);   //// Getting the LinerSeal Filename
                                buf = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file.InputStream)), 150, 150);
                                imgSrc = "data:image/" + fileName.Substring(fileName.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf);
                                parameters["$LinerImgSrc"] = imgSrc;

                            }

                        }
                    }
                    else
                    {
                        if (parameters["$LinerImgSrc"].ToString() != "0")
                        {

                            buf = CommonUtility.CommonMethods.CompressImage(parameters["$LinerImgSrc"].ToString(), 150, 150);
                            imgSrc = "data:image/png;base64," + Convert.ToBase64String(buf);//parameters["$LinerImgSrc"].ToString();
                            parameters["$LinerImgSrc"] = imgSrc;
                        }
                        else
                        {
                            parameters["$LinerImgSrc"] = "0";
                        }
                    }
                    #endregion


                    #region upload_clik_invoicesupplier 
                    if (parameters["$isUpload1"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$iscustom"))
                            {
                                HttpPostedFileBase file1 = files[index++];
                                var fileName1 = Path.GetFileName(file1.FileName);   ////                    Getting the CustomSeal invoice Filename
                                buf1 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file1.InputStream)), 150, 150);
                                imgSrc1 = "data:image/" + fileName1.Substring(fileName1.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf1);
                                parameters["$CustomImgSrc"] = imgSrc1;
                            }

                        }
                    }
                    else
                    {

                        if (parameters["$CustomImgSrc"].ToString() != "0")
                        {

                           buf1 = CommonUtility.CommonMethods.CompressImage(parameters["$CustomImgSrc"].ToString(), 150, 150);

                            imgSrc1 = "data:image/png;base64," + Convert.ToBase64String(buf1);//parameters["$CustomImgSrc"].ToString();
                            parameters["$CustomImgSrc"] = imgSrc1;
                        }
                        else
                        {
                            parameters["$CustomImgSrc"] = "0";
                        }
                    }
                    #endregion

                    #region upload_clik_slip 
                    if (parameters["$isUpload2"].ToString() == "1")
                    {
                        if (Request.Files.Count > 0)
                        {

                            if (parameters.ContainsKey("$isfumi"))
                            {
                                HttpPostedFileBase file2 = files[index++];
                                var fileName2 = Path.GetFileName(file2.FileName);   ////         Getting the CustomSeal invoice Filename
                                buf2 = CommonUtility.CommonMethods.CompressImage(Convert.ToBase64String(CommonUtility.CommonMethods.ConvertStreamToByteArray(file2.InputStream)), 150, 150);
                                imgSrc2 = "data:image/" + fileName2.Substring(fileName2.LastIndexOf('.') + 1) + ";base64," + Convert.ToBase64String(buf2);
                                parameters["$FumigationImgSrc"] = imgSrc2;
                            }

                        }
                    }
                    else
                    {
                        if (parameters["$FumigationImgSrc"].ToString() != "0")
                        {

                             buf2 = CommonUtility.CommonMethods.CompressImage(parameters["$FumigationImgSrc"].ToString(), 150, 150);

                             imgSrc2 = "data:image/png;base64," + Convert.ToBase64String(buf2);//parameters["$FumigationImgSrc"].ToString();
                            parameters["$FumigationImgSrc"] = imgSrc2;
                        }
                        else
                        {
                            parameters["$FumigationImgSrc"] = "0";
                        }
                    }
                    #endregion

                    res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.RemoteContainerStuffing_Save(parameters);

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
        public JsonResult GetContainers(string orderId, string shipperid, string BrandId)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetContainers("GetContainer", orderId, shipperid, BrandId);
                return Json(new { ContainerList = list[0] },

        JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public JsonResult GetBrandBy_Shipper(string shipperid)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetBrandBy_Shipper("getbrand", shipperid);
                return Json(new { brandlist = list[0] },

        JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public JsonResult GetInvoiceBy_Shipper_Brand(string shipperid, string BrandId)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetInvoiceBy_Shipper_Brand("GetInvoice", shipperid, BrandId);
                return Json(new { InvList = list[0] },

        JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public JsonResult GetLinCstSealBy_Container(string orderContainerID)
        {
            try
            {

                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetLinCstSealBy_Container(orderContainerID);
                return Json(new { list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public JsonResult GetBrandNamesByShipper(string shipperid)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetBrandNamesByShipper("getbrand", shipperid);
                return Json(new { brandlist = list[0] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public JsonResult GetShipperNamesByUn(string UNId)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetBrandNamesByShipper("getshipper", UNId);
                return Json(new { brandlist = list[0] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public JsonResult GetVehicleNo(string shipperid, string Brandid, string unloadingid)
        {
            try
            {
                List<object> list = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetRemoteCargoUnloadingData(null, shipperid, Brandid, unloadingid);
                return Json(new { VehicleList = list[0] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public JsonResult GetNoofBagsArrived(string CargoArrrivalId)
        {
            try
            {
                string res = DataAccessLayer.Repository.PostLogin.RemoteCargoArraival.GetBagsArrived(CargoArrrivalId);
                return Json(new { BagsCount = res }, JsonRequestBehavior.AllowGet);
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