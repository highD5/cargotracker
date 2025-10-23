using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
namespace CommonUtility
{
    public static class MySqlManager
    {
        static MySqlManager()
        { }
        public static DataSet ExecuteProcedure(String ConnectionString, String procedureName, Dictionary<String, String> parameters = null)


        {
           
            
            if (ConnectionString != null && ConnectionString.Trim() != "")
            {
                DataSet ds = new DataSet();
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(procedureName, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (KeyValuePair<String, String> keyValue in parameters)
                            {
                                MySqlParameter param = new MySqlParameter(keyValue.Key, keyValue.Value);
                                command.Parameters.Add(param);
                            }
                        }
                        command.CommandType = CommandType.StoredProcedure;
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(ds);
                        }
                    }
                }
                return ds;
            }
            else
                throw new System.Exception("Connection String Not Initialized");
        }

        public static DataSet ExecuteProcedureObj(String ConnectionString, String procedureName, Dictionary<String, object> parameters = null)
        {
            if (ConnectionString != null && ConnectionString.Trim() != "")
            {
             
                DataSet ds = new DataSet();
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(procedureName, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (KeyValuePair<String, object> keyValue in parameters)
                            {
                                MySqlParameter param = new MySqlParameter(keyValue.Key, keyValue.Value);
                                command.Parameters.Add(param);
                            }
                        }
                        command.CommandType = CommandType.StoredProcedure;
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(ds);
                        }
                    }
                }
                return ds;
            }
            else
                throw new System.Exception("Connection String Not Initialized");
        }


        public static DataSet ExecuteProcedure(String ConnectionString, String procedureName, String keyValues)
        {

            if (ConnectionString != null && ConnectionString.Trim() != "")
            {
               
                DataSet ds = new DataSet();
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(procedureName, connection))
                    {
                        if (keyValues != null)
                        {
                            String[] arrParameters = keyValues.Split(new String[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (String keyValue in arrParameters)
                            {
                                String[] keyValueSplit = keyValue.Split(new String[] { "=" }, StringSplitOptions.RemoveEmptyEntries);
                                if (keyValueSplit.Length == 2)
                                {
                                    MySqlParameter parameter = new MySqlParameter(keyValueSplit[0].Trim(), keyValueSplit[1].Trim());
                                    command.Parameters.Add(parameter);
                                }
                                else
                                {

                                    MySqlParameter parameter = new MySqlParameter(keyValueSplit[0].Trim(), DBNull.Value);
                                    command.Parameters.Add(parameter);
                                }
                            }
                        }
                        command.CommandType = CommandType.StoredProcedure;
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(ds);
                        }
                    }
                }
                return ds;
            }
            else
                throw new System.Exception("Connection String Not Initialized");
        }
        public static DataTable ExecuteSelectCommand(String ConnectionString, String query)
        {
            if (ConnectionString != null && ConnectionString.Trim() != "")
            {
               
                DataTable dataTable = new DataTable();
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
                return dataTable;
            }
            else
                throw new System.Exception("Connection String Not Initialized");
        }
        public static int ExecuteDmlCommand(String ConnectionString, String query)
        {
            int rowsAffected = 0;
            if (ConnectionString != null && ConnectionString.Trim() != "")
            {
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.CommandType = CommandType.Text;
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
                return rowsAffected;
            }
            else
                throw new System.Exception("Connection String Not Initialized");
        }

        internal static DataSet ExecuteProcedure(object connectionString, string v, Dictionary<string, string> para)
        {
            throw new NotImplementedException();
        }
    }
}
