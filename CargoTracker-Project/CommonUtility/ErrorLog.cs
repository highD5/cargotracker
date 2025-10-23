using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.IO;
namespace CommonUtility
{
  public  class ErrorLog
    {
    

       //static string sFilePath = ConfigurationManager.AppSettings["LogFilePath"];
        static string LogFilePath = ConfigurationManager.AppSettings["Error_log_filepath"].ToString();
        static string logFilePath, logType;
        public static void SetLogType(string type)
        {
            logType = type;
        }
        public static void WriteLog(string sMsg)
        {

            logFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFilePath, logType, "LogFile" + "-" + DateTime.Today.ToString("ddMMyyyy") + "." + "txt");
            
            if (logFilePath.Equals(""))
                return;
            // Create the Log file directory if it does not exists
            DirectoryInfo logDirInfo = null;
            FileInfo logFileInfo = new FileInfo(logFilePath);
            logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
            if (!logDirInfo.Exists)
                logDirInfo.Create();
            // Create the Log file directory if it does not exists

            if (!logFileInfo.Exists)
            {
                // fileStream = logFileInfo.Create();


                TextWriter fTW = new StreamWriter(logFilePath, true);
                try
                {
                    fTW.WriteLine(DateTime.Now.ToString() + "\t" + sMsg);
                    Console.WriteLine(sMsg);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Message: " + e.Message.ToString()
                                        + "\n Source: " + e.Source.ToString()
                                        + "\n StackTrace: " + e.StackTrace.ToString()
                                        + "\n InnerException: " + e.InnerException.ToString()
                                        + "\n Data: " + e.Data.ToString());
                }
                finally
                {
                    fTW.Close();
                }


            }
            else
            {
                TextWriter fTW = new StreamWriter(logFilePath, true);
                try
                {
                    if (sMsg.Contains("Main Execution Start") == true)
                    {
                        fTW.WriteLine(Environment.NewLine + DateTime.Now.ToString() + "\t" + sMsg);
                    }
                    else
                    {
                        fTW.WriteLine(DateTime.Now.ToString() + "\t" + sMsg);
                    }
                    Console.WriteLine(sMsg);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Message: " + e.Message.ToString()
                                        + "\n Source: " + e.Source.ToString()
                                        + "\n StackTrace: " + e.StackTrace.ToString()
                                        + "\n InnerException: " + e.InnerException.ToString()
                                        + "\n Data: " + e.Data.ToString());
                }
                finally
                {
                    fTW.Close();
                }
            }

        }

    }
}
