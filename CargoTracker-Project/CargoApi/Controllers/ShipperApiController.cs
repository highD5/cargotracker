using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Results;
using DataAccessLayer.Tables;

namespace CargoApi.Controllers
{
    public class ShipperApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]Shipper sh)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(sh);

                res = DataAccessLayer.Repository.PostLogin.ShipperRepo.SaveShipper(parameters);
                return new JsonResult<string>(res, new JsonSerializerSettings(), Encoding.UTF8, this);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        //update by id
        public IHttpActionResult Put(int id, [FromBody]Shipper sh)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(sh);

                res = DataAccessLayer.Repository.PostLogin.ShipperRepo.SaveShipper(parameters);
                return new JsonResult<string>(res, new JsonSerializerSettings(), Encoding.UTF8, this);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        //get all data
        public List<object> Get()
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.ShipperRepo.GetShipperList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.ShipperRepo.GetShipperList(id.ToString());

            return list2;
        }
    }
}

public class Shipper
{

    public string shipperName { get; set; }

    public string shipAddress { get; set; }

    public string shipIEC { get; set; }

    public string shipGST { get; set; }

    public string shipPhone { get; set; }

    public string shipPhoneOp { get; set; }

    public string shiEmail { get; set; }

    public string shipUserId { get; set; }
    public string shipPass { get; set; }



    public int chkactive { get; set; }
    public int shipperId { get; set; }

    public int ddlPhonecodeOp { get; set; }

    public int ddlPhonecode { get; set; }

    public int ddlcity { get; set; }

    public int ddlstate { get; set; }

    public int ddlcountry { get; set; }

    public int User_Id { get; set; }

    public string mode { get; set; }
}