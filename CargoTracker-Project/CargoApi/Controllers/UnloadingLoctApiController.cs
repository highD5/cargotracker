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
    public class UnloadingLoctApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]unloadingLoct ul)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(ul);

                res = DataAccessLayer.Repository.PostLogin.UNLocationRepo.SaveUNLocation(parameters);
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
        public IHttpActionResult Put(int id, [FromBody]unloadingLoct ul)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(ul);

                res = DataAccessLayer.Repository.PostLogin.UNLocationRepo.SaveUNLocation(parameters);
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
            List<object> list2 = DataAccessLayer.Repository.PostLogin.UNLocationRepo.GetUnLocationList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.UNLocationRepo.GetUnLocationList(id.ToString());

            return list2;
        }
    }
}
public class unloadingLoct
{

    public string UnlctnName { get; set; }

    public string UnlctnDescp { get; set; }

    public int chkActive { get; set; }
    public int UNL_Id { get; set; }


    public int User_id { get; set; }

    public string mode { get; set; }
}