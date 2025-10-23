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
    public class ShippingLineApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]shippingLine sl)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(sl);

                res = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.SaveShippingline(parameters);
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
        public IHttpActionResult Put(int id, [FromBody]shippingLine sl)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(sl);

                res = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.SaveShippingline(parameters);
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
            List<object> list2 = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.GetShippingList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.ShippingLineRepo.GetShippingList(id.ToString());

            return list2;
        }
    }
}

public class shippingLine
{ 

    public string shippingName { get; set; }

    public string shippingDescp { get; set; }

    public int chkActive { get; set; }
    public int ShippingLineId { get; set; }


    public int User_id { get; set; }

    public string mode { get; set; }
}