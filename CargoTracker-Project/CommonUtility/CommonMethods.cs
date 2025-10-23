using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;
using System.Reflection.Emit;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CommonUtility
{
    public static class CommonMethods
    {
        
        public static byte[] ConvertStreamToByteArray(System.IO.Stream fileBase)
        {
            byte[] buf = new byte[fileBase.Length];
            fileBase.Read(buf, 0, buf.Length);
            return buf;
        }
        public static void SaveByteArrayToFile(string fileLocation, byte[] byteArray)
        {
            FileInfo fileInfo = new FileInfo(fileLocation);
            if (fileInfo.Directory.Exists)
            {
                File.WriteAllBytes(fileLocation, byteArray);
            }
            else
                throw new Exception(fileInfo.Directory.FullName + " directory not exists");
        }
        /// <summary>
        /// Creates the Instance List of DataTable rows
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        /// 


        public static List<dynamic> CreateInstanceList(DataTable dataTable, bool makeTypeNullable = false)
        {
            List<dynamic> instanceList = new List<dynamic>();
            if (dataTable != null)
            {
                Dictionary<String, Type> properties = new Dictionary<String, Type>();
                foreach (DataColumn column in dataTable.Columns)
                    properties.Add(column.ColumnName, makeTypeNullable ? MakeNullableType(column.DataType) : column.DataType);

                Type type = DynamicTypeGenerator.CreateType(properties);
                PropertyInfo[] propertiesInfo = type.GetProperties();
                foreach (DataRow row in dataTable.Rows)
                {
                    dynamic instance = Activator.CreateInstance(type);
                    foreach (PropertyInfo property in propertiesInfo)
                    {
                        String propertyName = property.Name;
                        try
                        {
                            if (row[propertyName] != DBNull.Value)
                                property.SetValue(instance, Convert.ChangeType(row[propertyName], property.PropertyType));
                        }
                        catch { }
                    }
                    instanceList.Add(instance);
                }
            }
            return instanceList;
        }
        public static List<object> CreateInstanceList(DataSet dataSet, bool makeTypeNullable = false)
        {
            List<object> instanceList = new List<object>();
            if (dataSet != null && dataSet.Tables.Count > 0)
            {
                foreach (DataTable dataTable in dataSet.Tables)
                    instanceList.Add(CreateInstanceList(dataTable, makeTypeNullable));
            }
            return instanceList;
        }
        /// <summary>
        /// Creates Instance List of DataTable Rows
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        public static List<T> CreateInstanceList<T>(DataTable dataTable)
        {
            Type type = typeof(T);
            List<T> instanceList = new List<T>();
            if (dataTable.Rows.Count > 0)
            {
                PropertyInfo[] properties = type.GetProperties();
                //List<string> tableColumnNames = new List<string>();
                //foreach (DataColumn column in dataTable.Columns)
                //    tableColumnNames.Add(column.ColumnName);
                //PropertyInfo[] properties = type.GetProperties().Where(prop => tableColumnNames.Contains(prop.Name)).ToArray();
                foreach (DataRow row in dataTable.Rows)
                {
                    T instance = (T)Activator.CreateInstance(type);
                    foreach (PropertyInfo property in properties)
                    {
                        String propertyName = property.Name;
                        try
                        {
                            if (row[propertyName] != DBNull.Value)
                                property.SetValue(instance, Convert.ChangeType(row[propertyName], property.PropertyType));
                        }
                        catch { }
                    }
                    instanceList.Add(instance);
                }
            }
            return instanceList;
        }
        public static T CreateInstance<T>(DataRow dataRow)
        {
            Type type = typeof(T);
            T instance = (T)Activator.CreateInstance(type);
            if (dataRow != null)
            {
                PropertyInfo[] properties = type.GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    String propertyName = property.Name;
                    try
                    {
                        if (dataRow[propertyName] != DBNull.Value)
                            property.SetValue(instance, Convert.ChangeType(dataRow[propertyName], property.PropertyType));
                    }
                    catch { }
                }
            }
            return instance;
        }
        public static String ConvertToJson<T>(T obj)
        {
            System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            String jsonString = javaScriptSerializer.Serialize(obj);
            return jsonString;
        }
        public static String ConvertToJson<T>(List<T> list)
        {
            System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            String jsonString = javaScriptSerializer.Serialize(list);
            return jsonString;
        }
        public static Object ConvertJsonToObject(String jsonString)
        {
            Object obj = null;
            try
            {
                System.Web.Script.Serialization.JavaScriptSerializer javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                obj = javaScriptSerializer.DeserializeObject(jsonString);
            }
            catch { }
            return obj;
            
        }

        public static List<List<String>> ConvertCSVToList(String content)
        {
            List<List<String>> list = new List<List<string>>();
            String[] lines = content.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                List<String> lstRow = new List<String>();
                String[] row = lines[i].Split(',');
                for (int j = 0; j < row.Length; j++)
                    lstRow.Add(row[j]);
                list.Add(lstRow);
            }
            return list;
        }
        public static Type MakeNullableType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type.IsValueType)
                type = typeof(Nullable<>).MakeGenericType(type);
            return type;
        }

        public static string GetFullPath(params string[] path)
        {
            string fullPath = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string i in path)
                fullPath = System.IO.Path.Combine(fullPath, i);
            return fullPath;
        }
        public static byte[] CompressImage(string imgBase64, int newWidth, int newHeight)
        {
            byte[] buf = Convert.FromBase64String(imgBase64);
            Stream strm = new MemoryStream(buf);
            using (var image = System.Drawing.Image.FromStream(strm))
            {
                // Print Original Size of file (Height or Width)   
                var thumbImg = new Bitmap(newWidth, newHeight);
                var thumbGraph = Graphics.FromImage(thumbImg);
                thumbGraph.CompositingQuality = CompositingQuality.Default;
                   thumbGraph.SmoothingMode = SmoothingMode.Default;
                 thumbGraph.InterpolationMode = InterpolationMode.Low;
                //thumbGraph.CompositingQuality = CompositingQuality.HighQuality;
                //   thumbGraph.SmoothingMode = SmoothingMode.HighQuality;
                // thumbGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var imgRectangle = new Rectangle(0, 0, newWidth, newHeight);
                thumbGraph.DrawImage(image, imgRectangle);
                // Save the file  
                //string targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "compressed.jpg");
                //thumbImg.Save(targetPath, image.RawFormat);

                ImageConverter converter = new ImageConverter();
                return (byte[])converter.ConvertTo(thumbImg, typeof(byte[]));
            }
        }
    }
    public static class FileManager
    {
        public static string ImageFile(string directory)
        {
            string filePath = string.Empty;
            if (Directory.Exists(directory))
                filePath = Directory.GetFiles(directory).FirstOrDefault(IsImageFile);
            return filePath;
        }

        public static string TextFile(string directory)
        {
            string filePath = string.Empty;
            if (Directory.Exists(directory))
                filePath = Directory.GetFiles(directory).FirstOrDefault(IsTextFile);
            return filePath;
        }

        static Func<string, bool> IsImageFile
        {
            get {
                return s => {
                    s = s.ToLower();
                    return s.EndsWith(".jpg") || s.EndsWith(".png") || s.EndsWith(".jpeg");
                };
            }
        }
        static Func<string, bool> IsTextFile
        {
            get
            {
                return s => {
                    s = s.ToLower();
                    return s.EndsWith(".txt");
                };
            }
        }

     


    }
}
