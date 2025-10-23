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
    public class VendorApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]vendors ve)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(ve);

                res = DataAccessLayer.Repository.PostLogin.VendorRepo.SaveVendor(parameters);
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
        public IHttpActionResult Put(int id, [FromBody]vendors ve)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(ve);

                res = DataAccessLayer.Repository.PostLogin.VendorRepo.SaveVendor(parameters);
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
            List<object> list2 = DataAccessLayer.Repository.PostLogin.VendorRepo.GetVendorsList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.VendorRepo.GetVendorsList(id.ToString());

            return list2;
        }
    }
}

public class vendors
{
    public int VendorType { get; set; }

    public string vendorName { get; set; }

    public string Address { get; set; }

    public string vendorMobile { get; set; }

    public string Email { get; set; }

    public int chkactive { get; set; }
    public int vendorId { get; set; }

    public int ddlPhonecode { get; set; }
    public int User_id { get; set; }

    public string mode { get; set; }
}