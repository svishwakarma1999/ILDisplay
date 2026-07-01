using System;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;


namespace DisplayTrackingSystem.Common
{
    public static class Helpers
    {        

        public static void LogEvent(string LogName, string SourceName, string Message, System.Diagnostics.EventLogEntryType logType)
        {
            if (!String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["EnableLog"]) && System.Configuration.ConfigurationManager.AppSettings["EnableLog"].ToString().Equals("Y"))
            {
                try
                {
                    var pth = System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath;
                    string strPath = System.Configuration.ConfigurationManager.AppSettings["LogPath"].ToString() + "\\" + DateTime.Today.ToString("yyyyMMdd") + ".txt";
                    string path = pth + strPath;
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(path, true))
                    {
                        string strTime = DateTime.Now.ToString("yyyyMMdd hh:mm:ss tt");
                        string message = LogName + "-Log\t" + SourceName + "-Event\t" + strTime + "\t\n" + Message;
                        writer.WriteLine(message);
                        writer.WriteLine("\n");
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public static void CallLogEvent(string LogName, string SourceName, string Message, System.Diagnostics.EventLogEntryType logType)
        {
            if (!String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["EnableLog"]) && System.Configuration.ConfigurationManager.AppSettings["EnableLog"].ToString().Equals("Y"))
            {
                try
                {
                    var pth = System.Web.Hosting.HostingEnvironment.ApplicationPhysicalPath;
                    string strPath = System.Configuration.ConfigurationManager.AppSettings["LogPath"].ToString() + "\\" + DateTime.Today.ToString("yyyyMMdd") + "Call" + ".txt";
                    string path = pth + strPath;
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(path, true))
                    {
                        string strTime = DateTime.Now.ToString("yyyyMMdd hh:mm:ss tt");
                        string message = LogName + "-Log\t" + SourceName + "-Event\t" + strTime + "\t\n" + Message;
                        writer.WriteLine(message);
                        writer.WriteLine("\n");
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public static DataTable ListModelToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Defining type of data column gives proper data table 
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        public static string ConvertArryToString(string[] arrayList)
        {
            if (arrayList != null)
            {
                //return string.Join(",", arrayList);

                string tempStr = "";
                foreach (var item in arrayList)
                {
                    if (!string.IsNullOrEmpty(item) && item.Trim() != "undefined")
                    {
                        tempStr = tempStr + item + ",";
                    }
                }
                return (tempStr.Length > 0 && tempStr.EndsWith(",")) ? tempStr.Remove(tempStr.Length - 1, 1) : tempStr;
            }
            else
                return string.Empty;
        }

        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        //if (pro.Name == "CreatedDate")
                        if (pro.Name.Contains("Date"))
                            pro.SetValue(obj, dr[column.ColumnName] == DBNull.Value ? null : dr[column.ColumnName], null);
                        else
                            pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }


        #region Validation Helpers

        public static bool IsValidDate1(string dateStr)
        {
            string[] formats = { "d-M-yyyy", "dd-M-yyyy", "dd-MM-yyyy", "d-MM-yyyy" };

            DateTime temp;
            if (DateTime.TryParseExact(dateStr, formats, new CultureInfo("en-US"), DateTimeStyles.None, out temp))
                return true;
            else
                return false;
        }
        public static bool IsValidDate2(string dateStr)
        {
            string[] formats = { "M/d/yyyy", "M/dd/yyyy", "MM/d/yyyy", "MM/dd/yyyy" };

            DateTime temp;
            if (DateTime.TryParseExact(dateStr, formats, new CultureInfo("en-US"), DateTimeStyles.None, out temp))
                return true;
            else
                return false;
        }
        public static bool IsValidDate(string dateStr)
        {
            string[] formats = { "dd/MM/yyyy hh:mm:ss" };

            DateTime temp;
            if (DateTime.TryParseExact(dateStr, formats, new CultureInfo("en-US"), DateTimeStyles.None, out temp))
                return true;
            else
                return false;
        }


        public static bool IsValidEmail(string email)
        {
            try
            {
                if (!string.IsNullOrEmpty(email))
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Stream to Byte Array

        public static byte[] ConvertStreamToBytes(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }

        #endregion

         
    }
}