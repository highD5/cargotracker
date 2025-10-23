using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CommonUtility;

namespace DataAccessLayer.Repository.PostLogin
{
    public class VarietyRepo
    {
        public static String SaveVariety(Dictionary<String, String> parameters)
        {
            String result = String.Empty;
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_SaveVariety", parameters);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].Rows[0][0].ToString();


            return result;
        }

        public static List<object> GetVarietyList(string id = null,string mode=null)
        {
            List<object> resultList = new List<object>();
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters.Add("$varietyid", id);
            parameters.Add("$mode", mode);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetVarityList", parameters);


          
            resultList = CommonMethods.CreateInstanceList(ds.Tables[0]);
            return resultList;
        }

        public static DataTable ExportToExcel(Dictionary<String, String> parameters,string type)
        {
            DataTable table = new DataTable();
            if (parameters["$filter"] == null)
            {
                parameters["$filter"] = "";
            }
            parameters.Add("$type", type);
            DataSet ds = MySqlManager.ExecuteProcedure(GlobalVariables.ConnectionString, "SP_GetVarityList_Excel", parameters);
            if (ds.Tables.Count > 0)
                table = ds.Tables[0];
            return table;
        }

        public static bool CreateCSV(DataTable dt, string saveLocation)
        {
            string[] excludesColumns = new string[] { "srno" };
            String csvContent = String.Empty;


            if (dt != null)
            {
                int columnCount = dt.Columns.Count;
                String columns = String.Empty, rows = String.Empty;
                foreach (DataColumn columnName in dt.Columns)
                {
                    if (!excludesColumns.Contains(columnName.ColumnName.Trim()))
                    {
                        String[] split = columnName.ColumnName.Split(new string[] { "_" }, StringSplitOptions.RemoveEmptyEntries).Select(item => { return item[0].ToString().ToUpper() + item.Substring(1); }).ToArray();
                        String colName = String.Join(" ", split);
                        columns += "\"" + colName + "\"" + ",";
                    }
                }
                columns = columns.Replace("COM ", "").Trim();
                columns = columns.Substring(0, columns.Length - 1) + Environment.NewLine;

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < columnCount; i++)
                        if (!excludesColumns.Contains(dt.Columns[i].ColumnName.Trim()))
                            rows += "\"" + row[i] + "\"" + ",";
                    rows = rows.Substring(0, rows.Length - 1) + Environment.NewLine;
                }






                csvContent = columns + rows;
                System.IO.File.AppendAllText(saveLocation, csvContent);
                return true;
            }
            else
                return false;
        }
    }
}
