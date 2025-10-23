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
    public class UserApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]User u)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(u);

                res = DataAccessLayer.Repository.PostLogin.UsersRepo.SaveUser(parameters);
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
        public IHttpActionResult Put(int id, [FromBody]User u)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(u);

                res = DataAccessLayer.Repository.PostLogin.UsersRepo.SaveUser(parameters);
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
            List<object> list2 = DataAccessLayer.Repository.PostLogin.UsersRepo.GetUsersList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.UsersRepo.GetUsersList(id.ToString());

            return list2;
        }
    }
}

public class User
{

    public string UName { get; set; }

    public string UEmailId { get; set; }

    public string UmobileNo { get; set; }

    public string Upassword { get; set; }
   


    public int chkUActive { get; set; }
    public int UNL_Id { get; set; }

    public int office_Cargo_arrival { get; set; }

    public int office_Cargo_Unloading { get; set; }

    public int office_Manage_Master { get; set; }

    public int office_Manage_User { get; set; }

    public int remote_arrivalport { get; set; }

    public int remote_unloadingport { get; set; }

    public int remote_contstuffing { get; set; }

    public int ddlPhonecode { get; set; }


    public int sessionUserId { get; set; }

    public int UserId { get; set; }

    public string mode { get; set; }
}