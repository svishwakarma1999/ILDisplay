using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Common
{
    public static class Extension
    {
    }

    public static class CommonHelper
    {
        //public static DataTable LookupValueByName(string UserId, string lookupName, out string status, out string status_dtl)
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        using (LookupMasterService cmDAL = new LookupMasterService())
        //        {
        //            dt = cmDAL.GetlookupByName(UserId, lookupName, out status, out status_dtl);
        //            return dt;
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
        public static class Excel
        {
            public static string GetConnectionStringOledb(string path)
            {
                if (Path.GetExtension(path) == ".xlsx")
                    return @"Provider=Microsoft.Ace.Oledb.12.0;Extended Properties='Excel 12.0;HDR=Yes;IMEX=1';Data Source=" + path + ";";
                else if (Path.GetExtension(path) == ".xls")
                    return @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + path + "; Extended Properties='Excel 8.0;IMEX=1;HDR=YES;'";
                else if (Path.GetExtension(path) == ".xlsb")
                    return @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + path + "; Extended Properties='Excel 12.0;HDR=YES;'";
                else
                    return string.Empty;
            }

            public static string[] GetExcelSheetName(string path)
            {
                string[] _worksheetnames;
                OleDbConnection _conn = new OleDbConnection();
                try
                {
                    _conn.ConnectionString = CommonHelper.Excel.GetConnectionStringOledb(path);
                    _conn.Open();
                    // Get all of the Table names from the Excel workbook
                    DataTable dataTable = _conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    _worksheetnames = new string[dataTable.Rows.Count];
                    //Add the Table name to the string array.
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        _worksheetnames[i] = (string)dataTable.Rows[i]["TABLE_NAME"];
                    }
                    _conn.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    _conn.Close();
                }
                return _worksheetnames;
            }
        }
    }
}