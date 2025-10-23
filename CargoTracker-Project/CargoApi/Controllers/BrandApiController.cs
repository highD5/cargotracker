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
    public class BrandApiController : ApiController
    {
        //insert
        public IHttpActionResult Post([FromBody]Brands bs)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(bs);

                res = DataAccessLayer.Repository.PostLogin.BrandRepo.SaveBrand(parameters);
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
        public IHttpActionResult Put(int id, [FromBody]Brands bs)
        {
            try
            {
                string res = "";
                Dictionary<String, String> parameters = CargoApi.CommonMethod.CommonApiMerhods.addToParameters(bs);

                res = DataAccessLayer.Repository.PostLogin.BrandRepo.SaveBrand(parameters);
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
            List<object> list2 = DataAccessLayer.Repository.PostLogin.BrandRepo.GetBrandsList();

            return list2;
        }

        // get data by id
        public List<object> Get(int id)
        {
            List<object> list2 = DataAccessLayer.Repository.PostLogin.BrandRepo.GetBrandsList(id.ToString());

            return list2;
        }

    }
}

public class Brands
{
  public int varityType { get; set; }

    public string BrandName { get; set; }

    public string BrandDecp { get; set; }

    public int chkactive { get; set; }
    public int brandId { get; set; }


    public int User_id { get; set; }

    public string mode { get; set; }
}
