using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DataAccessLayer.Tables;
using System.Reflection;

namespace CargoApi.CommonMethod
{
    public class CommonApiMerhods
    {
        public static Dictionary<String, String> addToParameters<T>(T obj)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (obj != null)
            {
                Type type = typeof(T);
                PropertyInfo[] properties = type.GetProperties();
                foreach (PropertyInfo property in properties)
                    parameters.Add("$" + property.Name, property.GetValue(obj).ToString());
            }
            return parameters;
        }
    }
}