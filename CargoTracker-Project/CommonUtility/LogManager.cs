using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CommonUtility
{
    public class LogManager
    {
        public LogManager(String logDirectory)
        {
            LogMainDirectory = logDirectory;
        }
        public String LogMainDirectory
        {
            get;
            private set;
        }
        public void LogData(String data)
        {
            String logFileName, currentDateTime;
            SetLogPath(LogMainDirectory, out logFileName, out currentDateTime);
            String dataToBeAdded = "----------------- " + currentDateTime + "-----------------" + Environment.NewLine;
            dataToBeAdded += data + Environment.NewLine + Environment.NewLine;
            File.AppendAllText(logFileName, dataToBeAdded);
        }
        public void LogException(Exception e)
        {
            if (e != null)
            {
                String logFileName, currentDateTime;
                SetLogPath(LogMainDirectory, out logFileName, out currentDateTime);

                String dataToBeAdded = "----------------- " + currentDateTime + "-----------------" + Environment.NewLine;
                dataToBeAdded += "Exception Details:" + Environment.NewLine;
                dataToBeAdded += "Message: " + e.Message + Environment.NewLine;
                dataToBeAdded += "Source: " + e.Source + Environment.NewLine;
                dataToBeAdded += "StackTrace: " + e.StackTrace + Environment.NewLine + Environment.NewLine;

                File.AppendAllText(logFileName, dataToBeAdded);
            }
        }
        public void LogException(String userId, String userSyscode, String actionName, String controllerName, Exception e)
        {
            if (e != null)
            {
                String logFileName, currentDateTime;
                SetLogPath(LogMainDirectory, out logFileName, out currentDateTime);

                String dataToBeAdded = "----------------- " + currentDateTime + "-----------------" + Environment.NewLine;
                dataToBeAdded += "Exception Details:" + Environment.NewLine;
                dataToBeAdded += "Message: " + e.Message + Environment.NewLine;
                dataToBeAdded += "Action Method: " + actionName + Environment.NewLine;
                dataToBeAdded += "Controller Class: " + controllerName + Environment.NewLine;
                dataToBeAdded += "Source: " + e.Source + Environment.NewLine;
                dataToBeAdded += "StackTrace: " + e.StackTrace + Environment.NewLine + Environment.NewLine;

                File.AppendAllText(logFileName, dataToBeAdded);
            }
        }
        public string LogException(Dictionary<String, String> titles, Exception e)
        {
            String dataToBeAdded = "";
            if (e != null)
            {
                String logFileName, currentDateTime;
                SetLogPath(LogMainDirectory, out logFileName, out currentDateTime);
                 dataToBeAdded = "----------------- " + currentDateTime + "-----------------" + Environment.NewLine;
                dataToBeAdded += "Exception Details:" + Environment.NewLine;
                dataToBeAdded += "Message: " + e.Message + Environment.NewLine;
                foreach (String key in titles.Keys)
                    dataToBeAdded += key + ": " + titles[key] + Environment.NewLine;
                dataToBeAdded += "StackTrace: " + e.StackTrace + Environment.NewLine + Environment.NewLine;

                //File.AppendAllText(logFileName, dataToBeAdded);
            }
            return dataToBeAdded;
        }
        public void LogExceptionToDB(string connectionString, System.Web.SessionState.HttpSessionState session, Exception exception, string actionMethod, string controller, string UM_User_Syscode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("$Session_Id", session.SessionID);
            parameters.Add("$IsCookieless", session.IsCookieless ? "1" : "0");
            parameters.Add("$IsNewSession", session.IsNewSession? "1" : "0");
            parameters.Add("$Source", exception.Source);
            string stackTrace = Convert.ToString(exception.StackTrace) ?? "";
            parameters.Add("$StackTrace", stackTrace.Length > 2000 ? stackTrace.Substring(0, 2000) : stackTrace);
            parameters.Add("$Message",exception.Message);
            //  string targetSite = Convert.ToString(exception.TargetSite) ?? "";
            //  parameters.Add("$TargetSite", targetSite.Length > 2000 ? targetSite.Substring(0, 2000) : targetSite);
            parameters.Add("$TargetSite", "");
            parameters.Add("$ActionMethod",actionMethod);
            parameters.Add("$Controller", controller);
           // parameters.Add("$CM_Syscode", CM_Syscode);
            parameters.Add("$User_Id", UM_User_Syscode);
            CommonUtility.MySqlManager.ExecuteProcedure(connectionString, "Sp_CreateErrorEntry", parameters);
        }
        public static void LogSchedularToDB(string connectionString, Exception exception, string SchedularType, string message = null)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            if (exception != null)
            {
                parameters.Add("$Source", exception.Source);
                parameters.Add("$StackTrace", exception.StackTrace);
                parameters.Add("$Message", exception.Message);
                parameters.Add("$TargetSite", exception.TargetSite.ToString());
            }
            else {
                parameters.Add("$Source", null);
                parameters.Add("$StackTrace", null);
                parameters.Add("$Message", message);
                parameters.Add("$TargetSite", null);
            }
            parameters.Add("$SchedularType", SchedularType);
            CommonUtility.MySqlManager.ExecuteProcedure(connectionString, "lms_Proc_CreateschedularErrorEntry", parameters);
        }
      
        private void SetLogPath(String logMainDirectory, out String logFileName, out String currentDateTime)
        {
            DateTime dateTime = DateTime.Now;
            String logMonthDirectory = Path.Combine(logMainDirectory, dateTime.ToString("yyyy"), dateTime.ToString("MMMM"));
            if (!Directory.Exists(logMonthDirectory))
                Directory.CreateDirectory(logMonthDirectory);
            logFileName = Path.Combine(logMonthDirectory, dateTime.ToString("dd") + ".txt");
            currentDateTime = dateTime.ToString("ddd, dd MMM yyy HH:mm:ss");
        }
    }
}
