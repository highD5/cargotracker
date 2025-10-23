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
    public class VarietyApiController : ApiController
    {

       
        public IHttpActionResult Post([FromBody]varieties vs)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(vs);

                res = DataAccessLayer.Repository.PostLogin.VarietyRepo.SaveVariety(parameters);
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

        public IHttpActionResult Put(int id,[FromBody]varieties vs)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(vs);

                res = DataAccessLayer.Repository.PostLogin.VarietyRepo.SaveVariety(parameters);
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


        public List<object> Get()
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList();

            return list2;
        }

        // GET api/values/5
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.VarietyRepo.GetVarietyList(id.ToString());
            
            return list2;
        }

    }
}

public class varieties
{
    public int varietyId { get; set; }

    public string varityName { get; set; }

    public string varityDescp { get; set; }

    public int chkActive { get; set; }

    public int Createdby { get; set; }

    public DateTime CreateDate { get; set; }

    public int ModifiedBy { get; set; }

    public DateTime ModifiedDate { get; set; }

    public int User_id { get; set; }

    public string mode { get; set; }
}