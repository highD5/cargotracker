using CommonUtility;
using DataAccessLayer.Tables;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CargoTracker.Controllers
{
    public class OrderController : Controller
    {
        // GET: Order
        public ActionResult Order_View()
        {
            //get orderList
            try
            {
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                    var orderList = DataAccessLayer.Repository.PostLogin.OrderRepo.GetOrderList();
                    ViewBag.OrderList = orderList;
                    
                    // Debug: Log the number of orders retrieved
                    System.Diagnostics.Debug.WriteLine($"Order_View: Retrieved {orderList.Count} orders");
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

        public ActionResult Order_Create(string id=null)
        {
            try
            {
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    string totalContainer = "0";
                    if (id != null)
                    {
                        ViewBag.orderId = id;
                        ViewBag.NewOrderId = id;
                        //get vendor by id to edit
                        List<object> list2 = DataAccessLayer.Repository.PostLogin.OrderRepo.GetOrderListForEdit(id, out totalContainer);
                        ViewBag.OrderInfo = list2[0];
                        ViewBag.OrderBrandInfo = list2[1];
                        ViewBag.TotalContainer = totalContainer;
                        Session["NewOrderId"] = id;
                        ViewBag.IsUpdate = 1;
                    }
                    else
                    {
                        //getNew Ref No
                        ViewBag.NewOrderId = DataAccessLayer.Repository.PostLogin.OrderRepo.GetNewRefNo("RefNo");
                        ViewBag.orderId = 0;
                        ViewBag.TotalContainer = 0; ViewBag.OrderInfo = null;
                        ViewBag.IsUpdate = 0;

                    }
                    //get Shippers fungamationComp FungimationType GelSupplier Surveyor
                    List<object> list = DataAccessLayer.Repository.PostLogin.OrderRepo.GetOrderCreateData("All");

                    if (list.Count > 0)
                    {
                        ViewBag.Shippers = list[0];
                        ViewBag.FumigationComp = list[1];
                        ViewBag.FumigationType = list[2];
                        ViewBag.GelSupplier = list[3];
                        ViewBag.Surveyor = list[4];

                        ViewBag.Variety = list[5];
                        ViewBag.Brands = list[6];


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
        public JsonResult SaveOrder(FormCollection collection)
        {
            try
            {
                string res = "0";
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                  
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    
                    // Add all 22 required parameters for SP_SaveOrder in the exact order expected
                    parameters.Add("$orderId", collection["orderId"] ?? "0");
                    parameters.Add("$shipInvoiceNo", collection["shipInvoiceNo"] ?? "");
                    parameters.Add("$shipInvoiceDate", collection["shipInvoiceDate"] ?? "");
                    parameters.Add("$ddlshipper", collection["ddlshipper"] ?? "0");
                    parameters.Add("$ddlfumicompany", collection["ddlfumicompany"] ?? "0");
                    parameters.Add("$FumigType", collection["FumigType"] ?? "");
                    parameters.Add("$ddlgelvendor", collection["ddlgelvendor"] ?? "0");
                    parameters.Add("$gelpacket", collection["gelpacket"] ?? "0");
                    parameters.Add("$ddlsurveyor", collection["ddlsurveyor"] ?? "0");
                    parameters.Add("$shipBillNo", collection["shipBillNo"] ?? "");
                    parameters.Add("$shipBillDate", collection["shipBillDate"] ?? "");
                    parameters.Add("$BLNO", collection["BLNO"] ?? "");
                    parameters.Add("$POD", collection["POD"] ?? "");
                    parameters.Add("$orderRemark", collection["orderRemark"] ?? "");
                    parameters.Add("$InvoiceStatus", collection["InvoiceStatus"] ?? "1");
                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    parameters.Add("$mode", collection["mode"] ?? "I");
                    parameters.Add("$taxinvNo", collection["taxinvNo"] ?? "");
                    parameters.Add("$taxInvDate", collection["taxInvDate"] ?? "");
                    parameters.Add("$BLsuppNo", collection["BLsuppNo"] ?? "");
                    parameters.Add("$BOSDate", collection["BOSDate"] ?? "");
                    parameters.Add("$PVDate", collection["PVDate"] ?? "");

                    // Debug: Log parameters being sent
                    System.Diagnostics.Debug.WriteLine("Parameters being sent to SP_SaveOrder:");
                    foreach (var param in parameters)
                    {
                        System.Diagnostics.Debug.WriteLine($"{param.Key}: {param.Value}");
                    }

                    res = DataAccessLayer.Repository.PostLogin.OrderRepo.SaveOrder(parameters);
                    Session["NewOrderId"] = res;
                   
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

        [HttpPost]
        public JsonResult SaveBrandDetasils(FormCollection collection)
        {
            try
            {
                string res = "0";
                int totatalcontainer = 0;
                List<dynamic> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                   
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    parameters.Add("$orderid", Session["NewOrderId"].ToString());
                    string d = parameters["$OrderBrandsId"].ToString();
                    parameters.Add("$mode", parameters["$OrderBrandsId"].ToString() == "0" ? "I" : "U");


                    res = DataAccessLayer.Repository.PostLogin.OrderRepo.SaveBrandDetasils(parameters, out list);
                    if(parameters["$mode"].ToString()!="U")
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            totatalcontainer = totatalcontainer + Convert.ToInt32(list[i].ContainerCount);
                        }
                    }
                    else
                    {
                        totatalcontainer = Convert.ToInt32(list[0].TotalContainerCount);
                    }

                   
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }



              
               
             

                return Json(new { result = res ,list=list,totalContainer= totatalcontainer}, JsonRequestBehavior.AllowGet);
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
        public JsonResult SaveOrderContainer(FormCollection collection)
        {
            try
            {
                string res = "0";
                List<dynamic> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    Dictionary<String, String> parameters2 = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);
                    parameters.Add("$User_id", Session["User_Id"].ToString());
                    List<string> orderContainerIdList = new List<string>();
                    List<string> ContainerNameList = parameters.Where(p => p.Key.StartsWith("$ContainerName_")).Select(i => i.Value).ToList();
                    List<string> ContainerDateList = parameters.Where(p => p.Key.StartsWith("$ContainerDetailsDate_")).Select(i => i.Value).ToList();
                    List<string> LinerSealList = parameters.Where(p => p.Key.StartsWith("$LinerSeal_")).Select(i => i.Value).ToList();
                    List<string> CustomSealList = parameters.Where(p => p.Key.StartsWith("$CustomSeal_")).Select(i => i.Value).ToList();
                    orderContainerIdList = parameters.Where(p => p.Key.StartsWith("$ordercontainerId_")).Select(i => i.Value).ToList();
                    //List<string> orderIdList = parameters.Where(p => p.Key.StartsWith("$orderId_")).Select(i => i.Value).ToList();
                   
                  
                   
                    int Count = ContainerNameList.Count;//Convert.ToInt32(parameters["$Count"]);
                    for (int i=0;i<Count;i++)
                    {
                        parameters2.Add("$ContainerName", ContainerNameList[i]);
                        parameters2.Add("$ContainerDetailsDate", ContainerDateList[i]);
                        parameters2.Add("$LinerSeal", LinerSealList[i]);
                        parameters2.Add("$CustomSeal", CustomSealList[i]);
                        parameters2.Add("$ordercontainerId", orderContainerIdList[i] == "0" ? "0" : orderContainerIdList[i]);
                        parameters2.Add("$User_id", Session["User_Id"].ToString());
                        parameters2.Add("$orderid", Session["NewOrderId"].ToString());
                        //parameters2.Add("$orderid", orderIdList[i]);
                        parameters2.Add("$mode", orderContainerIdList[i] =="0"? "I" : "U");
                        res = DataAccessLayer.Repository.PostLogin.OrderRepo.SaveOrderContainer(parameters2);//, out list);
                        parameters2.Clear();
                    }
                    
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

        [HttpPost]
        public JsonResult SavebrandwiseContainer(FormCollection collection)
        {
            try
            {
                string res = "0";
                List<dynamic> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    Dictionary<String, String> parameters = new Dictionary<String, String>();

                    Dictionary<String, String> parameters2 = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                        parameters.Add("$" + key, collection[key.ToString()]);

                    List<string> lblConNumberList = parameters.Where(p => p.Key.StartsWith("$lblConNumber")).Select(p => p.Value).ToList();
                    List<string> bagsList = parameters.Where(p => p.Key.StartsWith("$bags")).Select(p => p.Value).ToList();
                    List<string> orderbrandContainerIdList = parameters.Where(p => p.Key.StartsWith("$orderbrandcontainerId_")).Select(i => i.Value).ToList();
                    List<string> checkedList = parameters.Where(p => p.Key.StartsWith("$isChecked_")).Select(i => i.Value).ToList();
                    int Count = Convert.ToInt32(parameters["$Count"]);
                    
                    for (int i = 0; i < lblConNumberList.Count; i++)
                    {
                        parameters2.Add("$contName", lblConNumberList[i]);
                        parameters2.Add("$bagscount", bagsList[i]);
                        parameters2.Add("$varietyid", parameters["$varietyid"].ToString());
                        parameters2.Add("$orderbrandcontainerId", orderbrandContainerIdList[i] == "0" ? "0" : orderbrandContainerIdList[i]);
                        parameters2.Add("$brandid", parameters["$brandid"].ToString());
                        parameters2.Add("$User_id", Session["User_Id"].ToString());
                        parameters2.Add("$orderId", Session["NewOrderId"].ToString());
                        parameters2.Add("$checked", checkedList[i]);
                        parameters2.Add("$mode", orderbrandContainerIdList[i] == "0" ? "I" : "U");
                        res = DataAccessLayer.Repository.PostLogin.OrderRepo.SavebrandwiseContainer(parameters2);//, out list);
                        parameters2.Clear();
                    }
                    //for (int i = 0; i < Count; i++)
                    //{
                    //    parameters2.Add("$contName", parameters["$lblConNumber_" + i + ""].ToString());
                    //    parameters2.Add("$bagscount", parameters["$bags_" + i + ""].ToString());
                    //    parameters2.Add("$varietyid", parameters["$varietyid"].ToString());
                    //    parameters2.Add("$brandid", parameters["$brandid"].ToString());
                    //    parameters2.Add("$User_id", Session["User_Id"].ToString());
                    //    parameters2.Add("$orderId", Session["NewOrderId"].ToString());
                    //    parameters2.Add("$mode", parameters["$mode"].ToString());
                    //    res = DataAccessLayer.Repository.PostLogin.OrderRepo.SavebrandwiseContainer(parameters2);//, out list);
                    //    parameters2.Clear();
                    //}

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

        [HttpPost]
        public JsonResult GetOrderBrandBy_Id(string id,string orderid,string shipperid)
        {
           
            try
            {
                List<dynamic> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {
                   

                    list = DataAccessLayer.Repository.PostLogin.OrderRepo.GetOrderBrandBy_Id("brand",id, orderid, shipperid);
                   
                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return Json(new { list = list }, JsonRequestBehavior.AllowGet);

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
        public JsonResult GetOrderContainer_ById()
        {

            try
            {
                List<dynamic> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    list = DataAccessLayer.Repository.PostLogin.OrderRepo.GetOrderBrandBy_Id("container",Session["NewOrderId"].ToString());

                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return Json(new { list = list }, JsonRequestBehavior.AllowGet);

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
        public JsonResult GetBrandwiseContainer(string id)
        
{

            try
            {
                List<object> list = new List<dynamic>();
                if (Session["User_Id"] != null && Session["User_Id"].ToString() != "")
                {

                    list = DataAccessLayer.Repository.PostLogin.OrderRepo.GetBrandwiseContainer("getbrandContainer", id);

                }
                else
                {
                    RedirectToAction("Login", "Home");
                }
                return Json(new { orderBrandlist = list[0], orderContainerList=list[1], bindingList =list[2], bindingColorList = list[3] }, JsonRequestBehavior.AllowGet);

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
        public JsonResult DeleteContainerBy_Id(string id)
        {
            try
            {
                string res = "0";
                res = DataAccessLayer.Repository.PostLogin.OrderRepo.DeleteContainerBy_Id(id);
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
        public JsonResult DeleteOrderBrand(string id)
        {
            try
            {
                string res = "0";
                res = DataAccessLayer.Repository.PostLogin.OrderRepo.DeleteOrderBrand(id);
                return Json(new { result = res }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }

        public JsonResult getbrands(string varietyId)
        {
            try
            {
                DataTable dtbrands = (DataTable)(System.Web.HttpContext.Current.Session["dtbrand"]);
                var list = CommonMethods.CreateInstanceList<Brand>(dtbrands).Where(i => i.VarietyId == Convert.ToInt32(varietyId)).ToList();
                return Json(list, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        public String ExportToExcel(FormCollection collection, string FromDate, string ToDate, string BillFrmDt, string BillToDt, string Status)
        {
            try
            {
                String csvSavedLocationPath = String.Empty;
                string type = "Order";
                if (Session["User_id"] != null && Session["User_id"].ToString().Trim() != "")
                {
                    Dictionary<String, String> parameters = new Dictionary<String, String>();
                    foreach (var key in collection.Keys)
                    {
                        parameters.Add("$" + key, collection[key.ToString()] == "" ? null : collection[key.ToString()]);
                    }

                    DataTable table = DataAccessLayer.Repository.PostLogin.OrderRepo.ExportToExcel(parameters, type);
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
                    List<dynamic> OrderList = DataAccessLayer.Repository.PostLogin.OrderRepo.SearchData(parameters);
                    ViewBag.OrderList = OrderList[0];
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

            }
            return PartialView("_OrderDetailsByFilter");
        }
    }
}