using DisplayTrackingSystem.Common;
using DisplayTrackingSystem.Models;
using DisplayTrackingSystem.Services;
using Microsoft.Owin.Security.OAuth;
using Oracle.ManagedDataAccess.Client;
using PASystem.API.Filter;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.DynamicData;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.UI.WebControls;

namespace DisplayTrackingSystem.Controllers
{
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
  //[Authorize]
  public class ExcelController : ApiController
    {
        private DisplayService _repo = null;
        private ReportService _repot = null;
        public ExcelController()
        {
            _repo = new DisplayService();
            _repot = new ReportService();
        }

        public string GenerateRandomNo()
        {
            int _min = 10;
            int _max = 99;
            Random _rdm = new Random();
            string es = DateTime.UtcNow.Ticks.ToString() + "" + _rdm.Next(_min, _max);
            return Convert.ToString(es);
        }

        #region displayPolicy
        // Upload Display Policy Exel File With Validation
        [HttpPost]
        public async Task<HttpResponseMessage> UploadDisplayPolicyExcel()
        {
            DataTable dt = new DataTable();

            string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");            
            string result = string.Empty;
            DateTime dts = DateTime.Now;
            StringBuilder fphypth = new StringBuilder();
            StringBuilder fpth = new StringBuilder();

            fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
            fpth.Append("/Uploads/");
            try
            {
                CRFDocMaster o = new CRFDocMaster();
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
                }

                var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
                NameValueCollection fd = provider.FormData;

                o.USER = fd["USER"];
                o.ROLE = fd["ROLE"];
                o.CFR_RECID = Convert.ToInt64(fd["CFR_RECID"]);
                o.DETAILS_TYPE = fd["DETAILS_TYPE"];
                DataTable dtResult = new DataTable();
                IList<HttpContent> files = provider.Files;
                HttpContent file1 = files.Count > 0 ? files[0] : null;
                if (files.Count > 0)
                {
                    var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
                    var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
                    var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
                    string[] ext = fileName.Split('.');
                    string extType = ext[ext.Length - 1];
                    //string fn = "TP_" + USER + "_" + DateTime.Now.Ticks + "." + extType;
                    string fn = "DISPLAYPOLICY.xlsx";

                    fpth.Append("/" + fn);
                    o.FILE_PATH = fpth.ToString();
                    fphypth.Append("\\" + fn);
                    if (File.Exists(fphypth.ToString()))
                        File.Delete(fphypth.ToString());

                    byte[] fileBytes = new byte[0];
                    if (file1 != null)
                    {
                        fileBytes = await file1.ReadAsByteArrayAsync();
                    }
                    File.WriteAllBytes(fphypth.ToString(), fileBytes);
                    DateTime od_date;
                    var oddate = HttpContext.Current.Request.Form["DATE"];
                    IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
                    od_date = DateTime.Today;
                    var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

                    
                    dtResult = ImportDisplayPolicyExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
                }

                if (dtResult != null && dtResult.Rows.Count > 0)
                {

          int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
          int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
          int TotalRecord = dtResult.Rows.Count;

          

          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult,successRecord= sUCCESScount,failedRecord= fAILEDrECORD,totalRecord= TotalRecord });
                }
                else {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "Invalid File Format." });
                }
                //if (result == "1")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully" });

                //}
                //else if (result == "-1")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Please Select Only .xlsx Or .xls File." });
                //}
                //else if (result == "-2")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid excel columns order or columns name found." });
                //}
                //else if (result == "-3")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Something went wrong please try again." });

                //}
                //else
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Something went wrong please try again." });
                //}

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
            }
            finally
            {
                dt.Dispose();
                fphypth.Clear();
                fpth.Clear();
            }
        }
        public DataTable ImportDisplayPolicyExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
        {
            string conection_string = string.Empty;
            if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
            {
                // bool delfile = CommonHelper.IsAppSettingEnable("SaveCodeCombinationFiles");
                string filelocation = string.Empty;
                string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);
                string[] newSheet = new string[SheetName.Length];
                int sheetNos = 0;
                int excelRow = 0;
                bool isSavedSuccessfully = false;
                long time = DateTime.Now.Ticks;
                String SequenceId = Convert.ToString(GenerateRandomNo());
                foreach (string sheet in SheetName)
                {
                    if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
                    {
                        newSheet[sheetNos] = sheet;
                        sheetNos++;
                    }
                }
                //Check Sheet is availabe or not
                if (newSheet.Length > 0)
                {                    
                    string ExcelQuery = "Select * From [Upload format$]";
                    conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (ValidateDisplayPolicyColumns(dt))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            #region To be UnCommented
                            //Sequence from Database                            
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                excelRow = i + 2;
                                string BILLTOCODE = Convert.ToString(dt.Rows[i]["BILL_TO_CODE"]).Trim();
                                string BILLTONAME = Convert.ToString(dt.Rows[i]["BILL_TO_NAME"]).Trim();
                                string BRANCH = Convert.ToString(dt.Rows[i]["BRANCH"]).Trim();
                                string BRANCHTYPE = Convert.ToString(dt.Rows[i]["BRANCHTYPE"]).Trim();
                                string CHANNEL = Convert.ToString(dt.Rows[i]["CHANNELNAME"]).Trim();
                                string PRODUCT = Convert.ToString(dt.Rows[i]["PRODUCT"]).Trim();
                                string GRADE = Convert.ToString(dt.Rows[i]["GRADENAME"]).Trim();
                                string MODEL = Convert.ToString(dt.Rows[i]["MODELNO"]).Trim();
                                string EFFECTIVEFROM = Convert.ToDateTime(dt.Rows[i]["EFFECTIVE_FROM_DT"]).ToString("dd/MMM/yyyy").Trim();
                                string EFFECTIVETO = Convert.ToDateTime(dt.Rows[i]["EFFECTIVE_TO_DT"]).ToString("dd/MMM/yyyy").Trim();
                                //string EFFECTIVEFROM = Convert.ToString(dt.Rows[i]["EFFECTIVE_FROM_DT"]).Trim();
                                //string EFFECTIVETO = Convert.ToString(dt.Rows[i]["EFFECTIVE_TO_DT"]).Trim();
                                string DISPLAYDISCOUNT1 = Convert.ToString(dt.Rows[i]["DISPLAY_DISCOUNT"]).Trim();
                                string DPVALUE1 = Convert.ToString(dt.Rows[i]["DP_VALUE1"]).Trim();
                                string DISPLAYDISCOUNT2 = Convert.ToString(dt.Rows[i]["DISPLAY_DISCOUNT1"]).Trim();
                                string DPVALUE2 = Convert.ToString(dt.Rows[i]["DP_VALUE2"]).Trim();
                                string DISPLAYDISCOUNT3 = Convert.ToString(dt.Rows[i]["DISPLAY_DISCOUNT2"]).Trim();
                                string DPVALUE3 = Convert.ToString(dt.Rows[i]["DP_VALUE3"]).Trim();
                                DataTable dtStage = new DataTable();
                                string status = string.Empty;
                                string status_dtl = string.Empty;
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                if (BILLTOCODE != "" && BRANCH!="")
                {
                  dtStage = _repo.SaveDISPLAYPOLICYREMINDERStage(BILLTOCODE, BILLTONAME, BRANCH, BRANCHTYPE, CHANNEL, PRODUCT, GRADE, MODEL, EFFECTIVEFROM, EFFECTIVETO, DISPLAYDISCOUNT1, DPVALUE1, DISPLAYDISCOUNT2, DPVALUE2, DISPLAYDISCOUNT3, DPVALUE3, od_date, USER, ROLE, SequenceId, out status, out status_dtl);

                  if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                  {
                    isSavedSuccessfully = true;
                  }
                  else
                  {
                    isSavedSuccessfully = false;
                    break;
                  }
                }
                            }
                            if (isSavedSuccessfully == true)
                            {
                                string status = string.Empty;
                                string statusDetails = string.Empty;
                                //    //Move correct data from stage table to Base table and log errors if any
                                //    //status = outletMasterBal.ChannelBillToProcessUploadRecord(sessionId, user, out statusDetails);
                                DataTable dtBase = new DataTable();
                                dtBase = _repo.ProcessDisplayPolicy(SequenceId,out status, out statusDetails);
                                return dtBase;

                                //if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                                //{
                                //    return "1";
                                //}
                                //else
                                //{
                                //    return "-3";
                                //    //        Portal.Alert(statusDetails, AlertStatus.Error);
                                //}

                            }
                            #endregion
                        }

                    }
                    else
                    {
                        return new DataTable() ;
                    }

                }

            }
            else
            {
                return new DataTable();
            }
            return new DataTable();
        }
        private bool ValidateDisplayPolicyColumns(DataTable dt)
        {
            bool f = false;
            if (dt.Rows.Count > 0)
            {
                if (dt.Columns[0].ToString().Equals("BRANCH") && dt.Columns[1].ToString().Equals("BRANCHTYPE")
                    && dt.Columns[2].ToString().Equals("CHANNELNAME") && dt.Columns[3].ToString().Equals("PRODUCT")
                    && dt.Columns[4].ToString().Equals("GRADENAME") && dt.Columns[5].ToString().Equals("MODELNO")
                    && dt.Columns[6].ToString().Equals("BILL_TO_CODE") && dt.Columns[7].ToString().Equals("BILL_TO_NAME")
                    && dt.Columns[8].ToString().Equals("EFFECTIVE_FROM_DT") && dt.Columns[9].ToString().Equals("EFFECTIVE_TO_DT")
                    && dt.Columns[10].ToString().Equals("DISPLAY_DISCOUNT") && dt.Columns[11].ToString().Equals("DP_VALUE1")
                    && dt.Columns[12].ToString().Equals("DISPLAY_DISCOUNT1") && dt.Columns[13].ToString().Equals("DP_VALUE2")
                    && dt.Columns[14].ToString().Equals("DISPLAY_DISCOUNT2") && dt.Columns[15].ToString().Equals("DP_VALUE3"))
                {
                    f = true;
                }
                else
                {
                    f = false;                    
                }
            }
            return f;
        }


        #endregion

        #region displayrEQUEST

        [HttpPost]
        public async Task<HttpResponseMessage> UploadDisplayRequestExcel()
        {
            DataTable dt = new DataTable();

            string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
            string result = string.Empty;
            DateTime dts = DateTime.Now;
            StringBuilder fphypth = new StringBuilder();
            StringBuilder fpth = new StringBuilder();

            fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
            fpth.Append("/Uploads/");
            try
            {
                CRFDocMaster o = new CRFDocMaster();
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
                }

                var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
                NameValueCollection fd = provider.FormData;

                o.USER = fd["USER"];
                o.ROLE = fd["ROLE"];
                o.CFR_RECID = Convert.ToInt64(fd["CFR_RECID"]);
                o.DETAILS_TYPE = fd["DETAILS_TYPE"];

                IList<HttpContent> files = provider.Files;
                HttpContent file1 = files.Count > 0 ? files[0] : null;
                DataTable dtResult = new DataTable();
                if (files.Count > 0)
                {
                    var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
                    var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
                    var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
                    string[] ext = fileName.Split('.');
                    string extType = ext[ext.Length - 1];                    
                    string fn = "DISPLAYREQUEST.xlsx";

                    fpth.Append("/" + fn);
                    o.FILE_PATH = fpth.ToString();
                    fphypth.Append("\\" + fn);
                    if (File.Exists(fphypth.ToString()))
                        File.Delete(fphypth.ToString());

                    byte[] fileBytes = new byte[0];
                    if (file1 != null)
                    {
                        fileBytes = await file1.ReadAsByteArrayAsync();
                    }
                    File.WriteAllBytes(fphypth.ToString(), fileBytes);
                    DateTime od_date;
                    var oddate = HttpContext.Current.Request.Form["DATE"];
                    IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
                    od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
                    var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

                    var BAMId = Convert.ToString(HttpContext.Current.Request.Form["BAMId"]);
                    var BMId = Convert.ToString(HttpContext.Current.Request.Form["BMId"]);
                    var RBHId = Convert.ToString(HttpContext.Current.Request.Form["RBHId"]);
                    
                    dtResult = ImportDisplayRequestExcel(fphypth.ToString(), fn, od_date, USER, ROLE,BAMId, BMId, RBHId);
                }
                if (dtResult != null && dtResult.Rows.Count > 0)
                {

                    int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
                    int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
                    int TotalRecord = dtResult.Rows.Count;


                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult, successRecord = sUCCESScount, failedRecord = fAILEDrECORD, totalRecord = TotalRecord });
                }
                else {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Something went wrong please try again." });
                }
                //if (result == "1")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully" });

                //}
                //else if (result == "-1")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Please Select Only .xlsx Or .xls File." });
                //}
                //else if (result == "-2")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid excel columns order or columns name found." });
                //}
                //else if (result == "-3")
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Something went wrong please try again." });

                //}
                //else
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Something went wrong please try again." });
                //}

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
            }
            finally
            {
                dt.Dispose();
                fphypth.Clear();
                fpth.Clear();
            }
        }
        public DataTable ImportDisplayRequestExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE,string BAMId,string BMId,string RBHId)
        {
            string conection_string = string.Empty;
            if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
            {                
                string filelocation = string.Empty;
                string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

                long time = DateTime.Now.Ticks;
                String SequenceId = Convert.ToString(GenerateRandomNo());

                string[] newSheet = new string[SheetName.Length];
                int sheetNos = 0;
                int excelRow = 0;
                bool isSavedSuccessfully = false;
                foreach (string sheet in SheetName)
                {
                    if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
                    {
                        newSheet[sheetNos] = sheet;
                        sheetNos++;
                    }
                }
                //Check Sheet is availabe or not
                if (newSheet.Length > 0)
                {
                    string ExcelQuery = "Select * From [Upload format$]";
                    conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (ValidateDisplayRequestColumns(dt))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            #region To be UnCommented
                           
                            string errormessage = string.Empty;

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                excelRow = i + 2;
                                string bRANCH = Convert.ToString(dt.Rows[i]["BRANCH"]).Trim();
                                string HeadercODE = "1bH";
                                string BILLTOCODE = Convert.ToString(dt.Rows[i]["BILLTOCODE"]).Trim();
                                string GTMCODE = Convert.ToString(dt.Rows[i]["GTMCODE"]).Trim();
                                string PRODUCT = Convert.ToString(dt.Rows[i]["PRODUCT"]).Trim().ToUpper(); 
                                string SIZECAPACITY = Convert.ToString(dt.Rows[i]["SIZE"]).Trim().ToUpper(); 
                                string MODEL = Convert.ToString(dt.Rows[i]["MODEL"]).Trim().ToUpper();
                                string BillingUnit = Convert.ToString(dt.Rows[i]["DisplayBillingUnit"]).Trim();
                                string BillingUnits = Convert.ToString(dt.Rows[i]["BillingUnit"]).Trim();
                                DataTable dtStage = new DataTable();

                                //DataTable dtcheck = _repo.CheckHeaderCodeIsValidOrNot(HeadercODE);
                                //if (dtcheck.Rows.Count == 0)
                                //{
                                //    errormessage = "Header Code is not valid";
                                //}
                                string status = string.Empty;
                                string status_dtl = string.Empty;
                                dtStage = _repo.SaveDISPLAYREQUESTREMINDERStage(bRANCH,HeadercODE, BILLTOCODE, GTMCODE, PRODUCT,  MODEL, SIZECAPACITY, od_date, USER, ROLE, SequenceId, errormessage, BillingUnit, BillingUnits, out status, out status_dtl);                                
                                if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                                {
                                    isSavedSuccessfully = true;
                                }
                                else
                                {
                                    isSavedSuccessfully = false;
                                    break;
                                }
                            }
                            if (isSavedSuccessfully == true)
                            {
                                string status = string.Empty;
                                string statusDetails = string.Empty;                                
                                DataTable dtBase = new DataTable();

                                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));

                                dtBase = _repo.ProcessDisplayRequest(SequenceId, _userId, BAMId, BMId, RBHId, out status, out statusDetails);
                                return dtBase;                                
                            }
                            #endregion
                        }

                    }
                    else
                    {
                        return new DataTable();
                    }

                }

            }
            else
            {
                return new DataTable();
            }
            return new DataTable();
        }
        private bool ValidateDisplayRequestColumns(DataTable dt)
        {
            bool f = false;
            if (dt.Rows.Count > 0)
            {
                if (dt.Columns[0].ToString().Equals("BRANCH") && dt.Columns[1].ToString().Equals("BILLTOCODE")
                    && dt.Columns[2].ToString().Equals("GTMCODE") && dt.Columns[3].ToString().Equals("PRODUCT")
                    && dt.Columns[4].ToString().Equals("SIZE") 
                    && dt.Columns[5].ToString().Equals("MODEL")
                    && dt.Columns[6].ToString().Equals("DisplayBillingUnit")
                    //////&& dt.Columns[8].ToString().Equals("BALANCEQUANTITY")

                    )
                {
                    f = true;
                }
                else
                {
                    f = false;                    
                }
            }
            return f;
        }
        #endregion

        #region Planogram
        // Upload Planogram Excel
        [HttpPost]
    public async Task<HttpResponseMessage> UploadPlanogramExcel()
    {
      DataTable dt = new DataTable();

      string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
      string result = string.Empty;
      DateTime dts = DateTime.Now;
      StringBuilder fphypth = new StringBuilder();
      StringBuilder fpth = new StringBuilder();

      fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
      fpth.Append("/Uploads/");
      try
      {
        CRFDocMaster o = new CRFDocMaster();
        if (!Request.Content.IsMimeMultipartContent())
        {
          return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
        }

        var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
        NameValueCollection fd = provider.FormData;

        o.USER = fd["USER"];
        o.ROLE = fd["ROLE"];
        o.CFR_RECID = Convert.ToInt64(fd["CFR_RECID"]);
        o.DETAILS_TYPE = fd["DETAILS_TYPE"];

        IList<HttpContent> files = provider.Files;
        HttpContent file1 = files.Count > 0 ? files[0] : null;
        DataTable dtResult = new DataTable();
        if (files.Count > 0)
        {
          var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
          var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
          var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
          string[] ext = fileName.Split('.');
          string extType = ext[ext.Length - 1];          
          string fn = "Planogram.xlsx";

          fpth.Append("/" + fn);
          o.FILE_PATH = fpth.ToString();
          fphypth.Append("\\" + fn);
          if (File.Exists(fphypth.ToString()))
            File.Delete(fphypth.ToString());

          byte[] fileBytes = new byte[0];
          if (file1 != null)
          {
            fileBytes = await file1.ReadAsByteArrayAsync();
          }
          File.WriteAllBytes(fphypth.ToString(), fileBytes);
          DateTime od_date;
          var oddate = HttpContext.Current.Request.Form["DATE"];
          IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
          od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
          var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

                    var BAMId = Convert.ToString(HttpContext.Current.Request.Form["BAMId"]);
                    var BMId = Convert.ToString(HttpContext.Current.Request.Form["BMId"]);
                    var RBHId = Convert.ToString(HttpContext.Current.Request.Form["RBHId"]);

                    dtResult = ImportPlanogramExcel(fphypth.ToString(), fn, od_date, USER, ROLE, BAMId, BMId,RBHId);
        }
        if (dtResult != null && dtResult.Rows.Count > 0)
        {

          int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
          int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
          int TotalRecord = dtResult.Rows.Count;


          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult, successRecord = sUCCESScount, failedRecord = fAILEDrECORD,totalRecord= TotalRecord });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
        }        

      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
      }
      finally
      {
        dt.Dispose();
        fphypth.Clear();
        fpth.Clear();
      }
    }
    public DataTable ImportPlanogramExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE, string BAMId, string BMId, string RBHId)
    {
      string conection_string = string.Empty;
      if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
      {        
        string filelocation = string.Empty;
        string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

        long time = DateTime.Now.Ticks;
        String SequenceId = Convert.ToString(GenerateRandomNo());

        string[] newSheet = new string[SheetName.Length];
        int sheetNos = 0;
        int excelRow = 0;
        bool isSavedSuccessfully = false;
        foreach (string sheet in SheetName)
        {
          if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
          {
            newSheet[sheetNos] = sheet;
            sheetNos++;
          }
        }
        //Check Sheet is availabe or not
        if (newSheet.Length > 0)
        {
          string ExcelQuery = "Select * From [Upload format$]";
          conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
          OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
          DataTable dt = new DataTable();
          adapter.Fill(dt);
          if (ValidatePlanogramColumns(dt))
          {
            if (dt.Rows.Count > 0)
            {
              #region To be UnCommented
              //Sequence from Database                            
              for (int i = 0; i < dt.Rows.Count; i++)
              {
                excelRow = i + 2;
                string ENTRYDATE = DateTime.Today.ToString();
                string BILLTOCODE = Convert.ToString(dt.Rows[i]["Bill_To_Code"]).Trim();
                string Branch = Convert.ToString(dt.Rows[i]["BRANCH"]).Trim();
                string GTMCODE = Convert.ToString(dt.Rows[i]["GTM_Code"]).Trim();
                string PROUCTID = Convert.ToString(dt.Rows[i]["Product_Name"]).Trim().ToUpper(); 
                string SIZECAPACITY = Convert.ToString(dt.Rows[i]["Size"]).Trim().ToUpper() ; 
                string Quantity = Convert.ToString(dt.Rows[i]["QUANTITY"]).Trim();
                                //string rawValidityDate = Convert.ToString(dt.Rows[i]["VALIDITY_DATE"]).Trim();
                                //string ValidityDate = string.Empty;

                                //DateTime dtDate;

                                //if (DateTime.TryParse(rawValidityDate, out dtDate))
                                //{
                                //    // Output: 21-03-2035
                                //    ValidityDate = dtDate.ToString("dd-MM-yyyy");
                                //}
                                //else
                                //{
                                //    ValidityDate = rawValidityDate;
                                //}
                                string rawValidityDate = Convert.ToString(dt.Rows[i]["VALIDITY_DATE"]).Trim();
                                string ValidityDate = string.Empty;

                                if (!string.IsNullOrEmpty(rawValidityDate))
                                {
                                    DateTime dtDate;

                                    if (DateTime.TryParse(rawValidityDate, out dtDate))
                                    {
                                        // "1/7/2050 12:00:00 AM" → "07-01-2050"
                                        ValidityDate = dtDate.ToString("dd-MM-yyyy");
                                    }
                                    else if (double.TryParse(rawValidityDate, out double serialNumber))
                                    {
                                        // Excel serial "54826" → "07-02-2050"
                                        dtDate = DateTime.FromOADate(serialNumber);
                                        ValidityDate = dtDate.ToString("dd-MM-yyyy");
                                    }
                                    else
                                    {
                                        ValidityDate = rawValidityDate; // as-is
                                    }
                                }
                                string Model = string.Empty; // Convert.ToString(dt.Rows[i]["MODEL"]).Trim();                
                DataTable dtStage = new DataTable();
                string status = string.Empty;
                string status_dtl = string.Empty;
                if (BILLTOCODE != "" && PROUCTID!="")
                {
                  dtStage = _repo.SavePLANOGRAMStage(ENTRYDATE, BILLTOCODE, GTMCODE, PROUCTID, SIZECAPACITY, Quantity, ValidityDate, Model, Branch, od_date, USER, ROLE, SequenceId, out status, out status_dtl);
                  if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                  {
                    isSavedSuccessfully = true;
                  }
                  else
                  {
                    isSavedSuccessfully = false;
                    break;
                  }
                }
              }
              if (isSavedSuccessfully == true)
              {
                string status = string.Empty;
                string statusDetails = string.Empty;                
                DataTable dtBase = new DataTable();

                                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                                

                dtBase = _repo.ProcessPlanogram(SequenceId, _userId, BAMId, BMId, RBHId, out status, out statusDetails);
                return dtBase;                

              }
              #endregion
            }

          }
          else
          {
            return new DataTable();
          }

        }

      }
      else
      {
        return new DataTable();
      }
      return new DataTable();
    }
    private bool ValidatePlanogramColumns(DataTable dt)
    {
      bool f = false;
      if (dt.Rows.Count > 0)
      {
        if (dt.Columns[0].ToString().Equals("BRANCH") && dt.Columns[1].ToString().Equals("Bill_To_Code")
            && dt.Columns[2].ToString().Equals("GTM_Code") && dt.Columns[3].ToString().Equals("Product_Name")
            && dt.Columns[4].ToString().Equals("QUANTITY")
            && dt.Columns[5].ToString().Equals("VALIDITY_DATE") && dt.Columns[6].ToString().Equals("Size")
            )
        {
          f = true;
        }
        else
        {
          f = false;
        }
      }
      return f;
    }
    #endregion


    #region SSE

    [HttpPost]
    public async Task<HttpResponseMessage> UploadSSEExcel()
    {
      DataTable dt = new DataTable();

      string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
      string result = string.Empty;
      DateTime dts = DateTime.Now;
      StringBuilder fphypth = new StringBuilder();
      StringBuilder fpth = new StringBuilder();

      fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
      fpth.Append("/Uploads/");
      try
      {
        CRFDocMaster o = new CRFDocMaster();
        if (!Request.Content.IsMimeMultipartContent())
        {
          return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
        }

        var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
        NameValueCollection fd = provider.FormData;
        

        IList<HttpContent> files = provider.Files;
        HttpContent file1 = files.Count > 0 ? files[0] : null;
        DataTable dtResult = new DataTable();
        string fn = string.Empty;
        if (files.Count > 0)
        {
          var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
          var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
          var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
          string[] ext = fileName.Split('.');
          string extType = ext[ext.Length - 1];
           fn = "SSE_" + DateTime.Now.Ticks + "." + extType;
          //string fn = "SSE.xlsx";

          fpth.Append("/" + fn);
          o.FILE_PATH = fpth.ToString();
          fphypth.Append("\\" + fn);
          if (File.Exists(fphypth.ToString()))
            File.Delete(fphypth.ToString());

          byte[] fileBytes = new byte[0];
          if (file1 != null)
          {
            fileBytes = await file1.ReadAsByteArrayAsync();
          }
          File.WriteAllBytes(fphypth.ToString(), fileBytes);
          DateTime od_date;
          var oddate = HttpContext.Current.Request.Form["DATE"];
          IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
          od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
          var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

          dtResult = ImportSSEExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
        }

        string status = string.Empty;
        string status_dtl = string.Empty;
        DataTable resultt = new DisplayService().SaveFileDetail(fn, "SSE", out status, out status_dtl);

        //if (dtResult != null && dtResult.Rows.Count > 0)
        //{          
        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult });
        //}
        //else
        //{
        //  return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
        //}

      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
      }
      finally
      {
        dt.Dispose();
        fphypth.Clear();
        fpth.Clear();
      }
    }
    public DataTable ImportSSEExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
    {
      string conection_string = string.Empty;
      if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
      {
        // bool delfile = CommonHelper.IsAppSettingEnable("SaveCodeCombinationFiles");
        string filelocation = string.Empty;
        string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

        long time = DateTime.Now.Ticks;        

        string[] newSheet = new string[SheetName.Length];
        int sheetNos = 0;
        int excelRow = 0;
        bool isSavedSuccessfully = false;
        foreach (string sheet in SheetName)
        {
          if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
          {
            newSheet[sheetNos] = sheet;
            sheetNos++;
          }
        }
        //Check Sheet is availabe or not
        if (newSheet.Length > 0)
        {
          string ExcelQuery = "Select * From [SSE 3004$]";
          conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
          OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
          DataTable dt = new DataTable();
          adapter.Fill(dt);
          if (ValidateSSEColumns(dt))
          {
            if (dt.Rows.Count > 0)
            {
              #region To be UnCommented
              //Sequence from Database                            
              for (int i = 0; i < dt.Rows.Count; i++)
              {
                excelRow = i + 2;
                string zone = Convert.ToString(dt.Rows[i]["ZONE"]).Trim();
                string ro = Convert.ToString(dt.Rows[i]["RO"]).Trim();
                string bo = Convert.ToString(dt.Rows[i]["BO"]).Trim();
                string empId = Convert.ToString(dt.Rows[i]["Emp# Id"]).Trim();
                string empName = Convert.ToString(dt.Rows[i]["Emp Name"]).Trim();
                string mobileNo = Convert.ToString(dt.Rows[i]["Mobile No#"]).Trim();
                string profile = Convert.ToString(dt.Rows[i]["Profile"]).Trim();
                string outletParentcode = Convert.ToString(dt.Rows[i]["Outlet Parent Code"]).Trim();
                string outletName = Convert.ToString(dt.Rows[i]["Outlet Name"]).Trim();
                string outletCategory = Convert.ToString(dt.Rows[i]["Outlet Category"]).Trim();
                string gtmCode = Convert.ToString(dt.Rows[i]["GTM Code"]).Trim();
                string date = Convert.ToString(dt.Rows[i]["Date"]).Trim();
                string productName = Convert.ToString(dt.Rows[i]["Product Name"]).Trim();
                string subproduct = Convert.ToString(dt.Rows[i]["SUBPRODUCT"]).Trim();
                string Model = Convert.ToString(dt.Rows[i]["MODEL"]).Trim();
                string modelSerial = Convert.ToString(dt.Rows[i]["MODELSERIAL"]).Trim();
                string type = Convert.ToString(dt.Rows[i]["TYPE"]).Trim();
                string displayqty = Convert.ToString(dt.Rows[i]["DISPLAY_QTY"]).Trim();
                string competierName = Convert.ToString(dt.Rows[i]["COMPETITOR_NAME"]).Trim();
                string targetName = Convert.ToString(dt.Rows[i]["TARGETGRADE_NAME"]).Trim();
                string sstatus = Convert.ToString(dt.Rows[i]["STATUS"]).Trim();
                DataTable dtStage = new DataTable();
                string status = string.Empty;
                string status_dtl = string.Empty;

                //try
                //{
                //  OracleConnection oracleConnection = new OracleConnection(Variables.strOracleCS);

                //  oracleConnection.Open();
                //  using (OracleBulkCopy bulkCopy = new OracleBulkCopy(oracleConnection))
                //  {
                //    bulkCopy.DestinationTableName = qualifiedTableName;
                //    bulkCopy.WriteToServer(dataTable);
                //  }
                //  oracleConnection.Close();
                //  oracleConnection.Dispose();
                //}
                //catch (Exception ex)
                //{
                // // Utility.db.Log.Write(Utility.db.Log.Level.Error, "Utility", "db:WriteToServer: " + ex.Message);
                //  throw;
                //}

                if (zone != String.Empty && empName != String.Empty)
                {
                  dtStage = _repo.SaveSSE(zone, ro, bo, empId, empName, mobileNo, profile, outletParentcode, outletName, outletCategory, gtmCode, date, productName,                    subproduct, Model, modelSerial, type, displayqty, competierName, targetName, sstatus, USER, out status, out status_dtl);
                  if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                  {
                    isSavedSuccessfully = true;
                  }
                  else
                  {
                    isSavedSuccessfully = false;
                    break;
                  }
                }
              }


              return new DataTable();

              #endregion
            }

          }
          else
          {
            return new DataTable();
          }

        }

      }
      else
      {
        return new DataTable();
      }
      return new DataTable();
    }
    private bool ValidateSSEColumns(DataTable dt)
    {
      bool f = false;
      if (dt.Rows.Count > 0)
      {
        if (dt.Columns[0].ToString().Equals("ZONE") && dt.Columns[1].ToString().Equals("RO") && dt.Columns[2].ToString().Equals("BO")
            && dt.Columns[3].ToString().Equals("Emp# Id") && dt.Columns[4].ToString().Equals("Emp Name")
            && dt.Columns[5].ToString().Equals("Mobile No#") && dt.Columns[6].ToString().Equals("Profile")
            && dt.Columns[7].ToString().Equals("Outlet Parent Code") && dt.Columns[8].ToString().Equals("Outlet Name")
            && dt.Columns[9].ToString().Equals("Outlet Category") && dt.Columns[10].ToString().Equals("GTM Code")
            && dt.Columns[11].ToString().Equals("Date") && dt.Columns[12].ToString().Equals("Product Name")
            && dt.Columns[13].ToString().Equals("SUBPRODUCT") && dt.Columns[14].ToString().Equals("MODEL")
            && dt.Columns[15].ToString().Equals("MODELSERIAL") && dt.Columns[16].ToString().Equals("TYPE")
            && dt.Columns[17].ToString().Equals("DISPLAY_QTY") && dt.Columns[18].ToString().Equals("COMPETITOR_NAME")
            && dt.Columns[19].ToString().Equals("TARGETGRADE_NAME") && dt.Columns[20].ToString().Equals("STATUS")
            )
        {
          f = true;
        }
        else
        {
          f = false;
        }
      }
      return f;
    }
    #endregion
    
    #region Merchandiser

    [HttpPost]
    public async Task<HttpResponseMessage> UploadMerchandiserExcel()
    {
      DataTable dt = new DataTable();

      string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
      string result = string.Empty;
      DateTime dts = DateTime.Now;
      StringBuilder fphypth = new StringBuilder();
      StringBuilder fpth = new StringBuilder();

      

      fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
      fpth.Append("/Uploads/");
      try
      {
        CRFDocMaster o = new CRFDocMaster();
        if (!Request.Content.IsMimeMultipartContent())
        {
          return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
        }

        var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
        NameValueCollection fd = provider.FormData;


        IList<HttpContent> files = provider.Files;
        HttpContent file1 = files.Count > 0 ? files[0] : null;
        DataTable dtResult = new DataTable();
        string fn = "";
        if (files.Count > 0)
        {
          var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
          var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
          var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
          string[] ext = fileName.Split('.');
          string extType = ext[ext.Length - 1];
          fn = "SSE_" + DateTime.Now.Ticks + "." + extType;
          //string fn = "SSE.xlsx";

          fpth.Append("/" + fn);
          o.FILE_PATH = fpth.ToString();
          fphypth.Append("\\" + fn);
          if (File.Exists(fphypth.ToString()))
            File.Delete(fphypth.ToString());

          byte[] fileBytes = new byte[0];
          if (file1 != null)
          {
            fileBytes = await file1.ReadAsByteArrayAsync();
          }
          File.WriteAllBytes(fphypth.ToString(), fileBytes);
          DateTime od_date;
          var oddate = HttpContext.Current.Request.Form["DATE"];
          IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
          od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
          var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

          dtResult = ImportMerchandiserExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
        }
        //if (dtResult != null && dtResult.Rows.Count > 0)
        //{
        string status = string.Empty;
        string status_dtl = string.Empty;
        DataTable resultt = new DisplayService().SaveFileDetail(fn, "Merchandiser", out status, out status_dtl);
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult });
        //}
        //else
        //{
        //  return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
        //}

      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
      }
      finally
      {
        dt.Dispose();
        fphypth.Clear();
        fpth.Clear();
      }
    }
    public DataTable ImportMerchandiserExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
    {
      string conection_string = string.Empty;
      if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
      {
        // bool delfile = CommonHelper.IsAppSettingEnable("SaveCodeCombinationFiles");
        string filelocation = string.Empty;
        string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

        long time = DateTime.Now.Ticks;

        string[] newSheet = new string[SheetName.Length];
        int sheetNos = 0;
        int excelRow = 0;
        bool isSavedSuccessfully = false;
        foreach (string sheet in SheetName)
        {
          if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
          {
            newSheet[sheetNos] = sheet;
            sheetNos++;
          }
        }
        //Check Sheet is availabe or not
        if (newSheet.Length > 0)
        {
          string ExcelQuery = "Select * From [Barcode 2104$]";
          conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
          OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
          DataTable dt = new DataTable();
          adapter.Fill(dt);
          if (ValidateMerchandiserColumns(dt))
          {
            if (dt.Rows.Count > 0)
            {
              #region To be UnCommented
              //Sequence from Database                            
              for (int i = 0; i < dt.Rows.Count; i++)
              {
                excelRow = i + 2;                
                string ro = Convert.ToString(dt.Rows[i]["RO"]).Trim();
                string bo = Convert.ToString(dt.Rows[i]["BO"]).Trim();
                string AM_NAME = Convert.ToString(dt.Rows[i]["AM NAME"]).Trim();
                string OUTLET_NAME = Convert.ToString(dt.Rows[i]["OUTLET NAME"]).Trim();
                string OUTLET_CODE = Convert.ToString(dt.Rows[i]["OUTLET CODE"]).Trim();
                string BILLING_CODE = Convert.ToString(dt.Rows[i]["BILLING CODE"]).Trim();
                string CHANNEL = Convert.ToString(dt.Rows[i]["CHANNEL"]).Trim();
                string LOCATION = Convert.ToString(dt.Rows[i]["LOCATION"]).Trim();
                string BARCODE = Convert.ToString(dt.Rows[i]["BARCODE"]).Trim();
                string MODEL = Convert.ToString(dt.Rows[i]["MODEL"]).Trim();
                string PRODUCT = Convert.ToString(dt.Rows[i]["PRODUCT"]).Trim();
                string CATEGORY = Convert.ToString(dt.Rows[i]["CATEGORY"]).Trim();
                string DISPLAY_COUNT = Convert.ToString(dt.Rows[i]["DISPLAY COUNT"]).Trim();
                string RECORDCREATIONTIME = Convert.ToString(dt.Rows[i]["RECORDCREATIONTIME"]).Trim();
                
                DataTable dtStage = new DataTable();
                string status = string.Empty;
                string status_dtl = string.Empty;
                if (ro != String.Empty && bo != String.Empty)
                {
                  dtStage = _repo.SaveMerchandiser(ro, bo, AM_NAME, OUTLET_NAME, OUTLET_CODE, BILLING_CODE, CHANNEL, LOCATION, BARCODE, MODEL, PRODUCT, CATEGORY, DISPLAY_COUNT, RECORDCREATIONTIME, "1", out status, out status_dtl);
                  if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                  {
                    isSavedSuccessfully = true;
                  }
                  else
                  {
                    isSavedSuccessfully = false;
                    break;
                  }
                }
              }

              return new DataTable();
              #endregion
            }

          }
          else
          {
            return new DataTable();
          }

        }

      }
      else
      {
        return new DataTable();
      }
      return new DataTable();
    }
    private bool ValidateMerchandiserColumns(DataTable dt)
    {
      bool f = false;
      if (dt.Rows.Count > 0)
      {
        if (dt.Columns[0].ToString().Equals("RO") && dt.Columns[1].ToString().Equals("BO") && dt.Columns[2].ToString().Equals("AM NAME")
            && dt.Columns[3].ToString().Equals("OUTLET NAME") && dt.Columns[4].ToString().Equals("OUTLET CODE")
            && dt.Columns[5].ToString().Equals("BILLING CODE") && dt.Columns[6].ToString().Equals("CHANNEL")
            && dt.Columns[7].ToString().Equals("LOCATION") && dt.Columns[8].ToString().Equals("BARCODE")
            && dt.Columns[9].ToString().Equals("MODEL") && dt.Columns[10].ToString().Equals("PRODUCT")
            && dt.Columns[11].ToString().Equals("CATEGORY") && dt.Columns[12].ToString().Equals("DISPLAY COUNT")
            && dt.Columns[13].ToString().Equals("RECORDCREATIONTIME") 
            )
        {
          f = true;
        }
        else
        {
          f = false;
        }
      }
      return f;
    }
    #endregion

    #region EPApproval EXCEl

    [HttpGet]
    public HttpResponseMessage GetEpApprovalRequestExcel(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEPApprovalExcelList(UserId, Role, Status, Branch, FromDate, ToDate, Model, Product);

        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
      }
      finally
      {
        dt.Dispose();
      }
    }

    [HttpGet]
    public HttpResponseMessage GetEpApprovalPlanogranExcel(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEPApprovalPlanogramExcel(UserId, Role, Status, Branch, FromDate, ToDate, Model, Product);

        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
      }
      finally
      {
        dt.Dispose();
      }
    }

    [HttpGet]
    public HttpResponseMessage GetEOLApprovalExcel(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEolApprovalExcel(UserId, Role, Status, Branch, FromDate, ToDate, Model,Product);

        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
      }
      finally
      {
        dt.Dispose();
      }
    }


    [HttpGet]
    public HttpResponseMessage GetLastUploadedFile(string FileType)
    {
      DataTable dt = new DataTable();
      try
      {        
        dt = _repo.GetLastUPloadedFile(FileType);

        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Detail Below", data = dt });
      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
      }
      finally
      {
        dt.Dispose();
      }
    }
        #endregion


        #region AMC

        //Upload AMC EXCEL
    [HttpPost]
    public async Task<HttpResponseMessage> UploadAMCExcel()
    {
      DataTable dt = new DataTable();

      string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
      string result = string.Empty;
      DateTime dts = DateTime.Now;
      StringBuilder fphypth = new StringBuilder();
      StringBuilder fpth = new StringBuilder();

      fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
      fpth.Append("/Uploads/");
      try
      {
        CRFDocMaster o = new CRFDocMaster();
        if (!Request.Content.IsMimeMultipartContent())
        {
          return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
        }

        var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
        NameValueCollection fd = provider.FormData;


        IList<HttpContent> files = provider.Files;
        HttpContent file1 = files.Count > 0 ? files[0] : null;
        DataTable dtResult = new DataTable();
        string fn = string.Empty;
        if (files.Count > 0)
        {
          var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
          var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
          var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
          string[] ext = fileName.Split('.');
          string extType = ext[ext.Length - 1];
          fn = "SSE_" + DateTime.Now.Ticks + "." + extType;
          //string fn = "SSE.xlsx";

          fpth.Append("/" + fn);
          o.FILE_PATH = fpth.ToString();
          fphypth.Append("\\" + fn);
          if (File.Exists(fphypth.ToString()))
            File.Delete(fphypth.ToString());

          byte[] fileBytes = new byte[0];
          if (file1 != null)
          {
            fileBytes = await file1.ReadAsByteArrayAsync();
          }
          File.WriteAllBytes(fphypth.ToString(), fileBytes);
          DateTime od_date;
          var oddate = HttpContext.Current.Request.Form["DATE"];
          IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
          od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
          var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

          dtResult = ImportAMCExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
        }

        //string status = string.Empty;
        //string status_dtl = string.Empty;
        //DataTable resultt = new DisplayService().SaveFileDetail(fn, "SSE", out status, out status_dtl);



        if (dtResult != null && dtResult.Rows.Count > 0)
        {

          int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
          int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
          int TotalRecord = dtResult.Rows.Count;


          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult, successRecord = sUCCESScount, failedRecord = fAILEDrECORD, totalRecord = TotalRecord });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
        }

      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
      }
      finally
      {
        dt.Dispose();
        fphypth.Clear();
        fpth.Clear();
      }
    }
    public DataTable ImportAMCExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
    {
      string conection_string = string.Empty;
      if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
      {
        // bool delfile = CommonHelper.IsAppSettingEnable("SaveCodeCombinationFiles");
        string filelocation = string.Empty;
        string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

        long time = DateTime.Now.Ticks;
        String SequenceId = Convert.ToString(GenerateRandomNo());
        string[] newSheet = new string[SheetName.Length];
        int sheetNos = 0;
        int excelRow = 0;
        bool isSavedSuccessfully = false;
        foreach (string sheet in SheetName)
        {
          if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
          {
            newSheet[sheetNos] = sheet;
            sheetNos++;
          }
        }
        //Check Sheet is availabe or not
        if (newSheet.Length > 0)
        {
          string ExcelQuery = "Select * From [Sheet1$]";
          conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
          OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
          DataTable dt = new DataTable();
          adapter.Fill(dt);
          if (ValidateAMCColumns(dt))
          {
            if (dt.Rows.Count > 0)
            {
              #region To be UnCommented
              //Sequence from Database                            
              for (int i = 0; i < dt.Rows.Count; i++)
              {

                Guid guid = Guid.NewGuid();

                excelRow = i + 2;
                string MobileNo = Convert.ToString(dt.Rows[i]["Mobile no#"]).Trim();
                string PhonenO = Convert.ToString(dt.Rows[i]["Phone no#"]).Trim();
                string CustomerName = Convert.ToString(dt.Rows[i]["Customer Name"]).Trim();
                string Email = Convert.ToString(dt.Rows[i]["E-mail id"]).Trim();
                string GstCode = Convert.ToString(dt.Rows[i]["GST No#"]).Trim();
                string SSECode = Convert.ToString(dt.Rows[i]["SSE Code"]).Trim();
                string ProductCagegory = Convert.ToString(dt.Rows[i]["Product Category"]).Trim();
                string ModelCode = Convert.ToString(dt.Rows[i]["Model Code"]).Trim();
                string TechGrade = Convert.ToString(dt.Rows[i]["Tech Grade"]).Trim();
                string SerialNo = Convert.ToString(dt.Rows[i]["Serial no#"]).Trim();
                string InvoiceNo = Convert.ToString(dt.Rows[i]["Invoice no#"]).Trim();
                string State = Convert.ToString(dt.Rows[i]["State"]).Trim();
                string District = Convert.ToString(dt.Rows[i]["District"]).Trim();
                string PinCode = Convert.ToString(dt.Rows[i]["Pin Code"]).Trim();
                string Address = Convert.ToString(dt.Rows[i]["Address"]).Trim();
                string ProductPurchaseDate = Convert.ToString(dt.Rows[i]["Product Purchase date"]).Trim();
                string HLPPlanCode = Convert.ToString(dt.Rows[i]["HLP Plan Code"]).Trim();
                string AMCStartDate = Convert.ToString(dt.Rows[i]["AMC Start date"]).Trim();
                string AMCEndDate = Convert.ToString(dt.Rows[i]["AMC End date"]).Trim();
                string paymentMethod = Convert.ToString(dt.Rows[i]["Payment Method"]).Trim();
                DataTable dtStage = new DataTable();
                string status = string.Empty;
                string status_dtl = string.Empty;

                string ErrorMessage = "NIL";
                Regex regex = new Regex(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$");
                if (!string.IsNullOrEmpty(GstCode))
                {
                  if (!regex.IsMatch(GstCode))
                  {
                    ErrorMessage = "Gst No is Not Valid";
                  }
                }
                else
                {
                  ErrorMessage = "Gst No is Empty";
                }
                Regex regex1 = new Regex("^([0-9]{10})$");

                if (!regex1.IsMatch(MobileNo))
                {
                  ErrorMessage = "Mobile No is not Valid";
                }
                if (!isValidEmail(Email))
                {
                  ErrorMessage = "Email Id is not Valid";
                }

                dtStage = _repo.SaveACE(MobileNo, PhonenO, CustomerName, Email, GstCode, SSECode, ProductCagegory, ModelCode, TechGrade, SerialNo, InvoiceNo, State, District, PinCode, Address, ProductPurchaseDate, HLPPlanCode, AMCStartDate, AMCEndDate, paymentMethod, guid.ToString(), SequenceId, ErrorMessage, USER, out status, out status_dtl);
                if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                {
                  isSavedSuccessfully = true;
                }
                else
                {
                  isSavedSuccessfully = false;
                  break;
                }
              }
              if (isSavedSuccessfully == true)
              {
                string status = string.Empty;
                string statusDetails = string.Empty;
                DataTable dtBase = new DataTable();
                dtBase = _repo.ProcessAMC(SequenceId, out status, out statusDetails);
                return dtBase;
              }
              #endregion
            }

          }
          else
          {
            return new DataTable();
          }

        }

      }
      else
      {
        return new DataTable();
      }
      return new DataTable();
    }
    private bool ValidateAMCColumns(DataTable dt)
    {
      bool f = false;
      if (dt.Rows.Count > 0)
      {
        if (dt.Columns[0].ToString().Equals("Mobile no#") && dt.Columns[1].ToString().Equals("Phone no#") && dt.Columns[2].ToString().Equals("Customer Name")
            && dt.Columns[3].ToString().Equals("E-mail id") && dt.Columns[4].ToString().Equals("GST No#")
            && dt.Columns[5].ToString().Equals("SSE Code") && dt.Columns[6].ToString().Equals("Product Category")
            && dt.Columns[7].ToString().Equals("Model Code") && dt.Columns[8].ToString().Equals("Tech Grade")
            && dt.Columns[9].ToString().Equals("Serial no#") && dt.Columns[10].ToString().Equals("Invoice no#")
            && dt.Columns[11].ToString().Equals("State") && dt.Columns[12].ToString().Equals("District")
            && dt.Columns[13].ToString().Equals("Pin Code") && dt.Columns[14].ToString().Equals("Address")
            && dt.Columns[15].ToString().Equals("Product Purchase date") && dt.Columns[16].ToString().Equals("HLP Plan Code")
            && dt.Columns[17].ToString().Equals("AMC Start date") && dt.Columns[18].ToString().Equals("AMC End date")
            && dt.Columns[19].ToString().Equals("Payment Method")
            )
        {
          f = true;
        }
        else
        {
          f = false;
        }
      }
      return f;
    }

    public bool isValidEmail(string inputEmail)
    {
      string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
            @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
            @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
      Regex re = new Regex(strRegex);
      if (re.IsMatch(inputEmail))
        return (true);
      else
        return (false);
    }
        #endregion


        #region DealerNet

   // Upload Customer Excel

    [HttpPost]
    public async Task<HttpResponseMessage> UploadCustomerExcel()
    {
      DataTable dt = new DataTable();

      string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
      string result = string.Empty;
      DateTime dts = DateTime.Now;
      StringBuilder fphypth = new StringBuilder();
      StringBuilder fpth = new StringBuilder();

      fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
      fpth.Append("/Uploads/");
      try
      {
        CRFDocMaster o = new CRFDocMaster();
        if (!Request.Content.IsMimeMultipartContent())
        {
          return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
        }

        var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
        NameValueCollection fd = provider.FormData;


        IList<HttpContent> files = provider.Files;
        HttpContent file1 = files.Count > 0 ? files[0] : null;
        DataTable dtResult = new DataTable();
        string fn = string.Empty;
        if (files.Count > 0)
        {
          var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
          var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
          var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
          string[] ext = fileName.Split('.');
          string extType = ext[ext.Length - 1];
          fn = "SSE_" + DateTime.Now.Ticks + "." + extType;
          //string fn = "SSE.xlsx";

          fpth.Append("/" + fn);
          o.FILE_PATH = fpth.ToString();
          fphypth.Append("\\" + fn);
          if (File.Exists(fphypth.ToString()))
            File.Delete(fphypth.ToString());

          byte[] fileBytes = new byte[0];
          if (file1 != null)
          {
            fileBytes = await file1.ReadAsByteArrayAsync();
          }
          File.WriteAllBytes(fphypth.ToString(), fileBytes);
          DateTime od_date;
          var oddate = HttpContext.Current.Request.Form["DATE"];
          IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
          od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
          var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

          dtResult = ImportDealerNetExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
        }

        

        if (dtResult != null && dtResult.Rows.Count > 0)
        {

          int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
          int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
          int TotalRecord = dtResult.Rows.Count;


          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult, successRecord = sUCCESScount, failedRecord = fAILEDrECORD, totalRecord = TotalRecord });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
        }

      }
      catch (Exception ex)
      {
        return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
      }
      finally
      {
        dt.Dispose();
        fphypth.Clear();
        fpth.Clear();
      }
    }
    public DataTable ImportDealerNetExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
    {
      string conection_string = string.Empty;
      if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
      {
        // bool delfile = CommonHelper.IsAppSettingEnable("SaveCodeCombinationFiles");
        string filelocation = string.Empty;
        string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

        long time = DateTime.Now.Ticks;
        String SequenceId = Convert.ToString(GenerateRandomNo());
        string[] newSheet = new string[SheetName.Length];
        int sheetNos = 0;
        int excelRow = 0;
        bool isSavedSuccessfully = false;
        foreach (string sheet in SheetName)
        {
          if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
          {
            newSheet[sheetNos] = sheet;
            sheetNos++;
          }
        }
        //Check Sheet is availabe or not
        if (newSheet.Length > 0)
        {
          string ExcelQuery = "Select * From [Sheet1$]";
          conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
          OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
          DataTable dt = new DataTable();
          adapter.Fill(dt);
          if (ValidateDealerNetColumns(dt))
          {
            if (dt.Rows.Count > 0)
            {
              #region To be UnCommented
              //Sequence from Database                            
              for (int i = 0; i < dt.Rows.Count; i++)
              {

                Guid guid = Guid.NewGuid();

                excelRow = i + 2;
                string CustomerName = Convert.ToString(dt.Rows[i]["Customer_Name"]).Trim();
                string MobileNo = Convert.ToString(dt.Rows[i]["Customer Phone No 1"]).Trim();
                string PhonenO = Convert.ToString(dt.Rows[i]["Customer Phone No 2"]).Trim();                     
                string State = Convert.ToString(dt.Rows[i]["State"]).Trim();
                string City = Convert.ToString(dt.Rows[i]["City"]).Trim();
                string Locality = Convert.ToString(dt.Rows[i]["Locality"]).Trim();

                string Address = Convert.ToString(dt.Rows[i]["Address"]).Trim();
                string Product = Convert.ToString(dt.Rows[i]["Product"]).Trim();                       
                string ModelNo = Convert.ToString(dt.Rows[i]["Model No"]).Trim();
                string SerialNo = Convert.ToString(dt.Rows[i]["Serial No"]).Trim();
                string WarantyStatus = Convert.ToString(dt.Rows[i]["Waranty Status"]).Trim();
                string SVCType = Convert.ToString(dt.Rows[i]["SVC_TYPE"]).Trim();
                string ComplaintIssue = Convert.ToString(dt.Rows[i]["Complaint/Issue"]).Trim();
                string CustomerEmailId = Convert.ToString(dt.Rows[i]["Customer Email Id"]).Trim();
                
                DataTable dtStage = new DataTable();
                string status = string.Empty;
                string status_dtl = string.Empty;

                string ErrorMessage = "NIL";

                Regex regex1 = new Regex("^([0-9]{10})$");

                if (!regex1.IsMatch(MobileNo))
                {
                  ErrorMessage = "Mobile No is not Valid";
                }
                if (!isValidEmail(CustomerEmailId))
                {
                  ErrorMessage = "Email Id is not Valid";
                }

                dtStage = _repo.SaveDealerNet(CustomerName, MobileNo, PhonenO, State, City, Locality, Address, Product, ModelNo, SerialNo, WarantyStatus, SVCType, ComplaintIssue, CustomerEmailId, SequenceId, ErrorMessage, USER, out status, out status_dtl);
                if (!string.IsNullOrEmpty(status) && status == "SUCCESS")
                {
                  isSavedSuccessfully = true;
                }
                else
                {
                  isSavedSuccessfully = false;
                  break;
                }
              }
              if (isSavedSuccessfully == true)
              {
                string status = string.Empty;
                string statusDetails = string.Empty;
                DataTable dtBase = new DataTable();
                dtBase = _repo.ProcessDealerNet(SequenceId, out status, out statusDetails);
                return dtBase;
              }
              #endregion
            }

          }
          else
          {
            return new DataTable();
          }

        }

      }
      else
      {
        return new DataTable();
      }
      return new DataTable();
    }
    private bool ValidateDealerNetColumns(DataTable dt)
    {
      bool f = false;
      if (dt.Rows.Count > 0)
      {          
        if (dt.Columns[0].ToString().Equals("Customer_Name") && dt.Columns[1].ToString().Equals("Customer Phone No 1") && dt.Columns[2].ToString().Equals("Customer Phone No 2")
            && dt.Columns[3].ToString().Equals("State") && dt.Columns[4].ToString().Equals("City")
            && dt.Columns[5].ToString().Equals("Locality") && dt.Columns[6].ToString().Equals("Address")
            && dt.Columns[7].ToString().Equals("Product") && dt.Columns[8].ToString().Equals("Model No")
            && dt.Columns[9].ToString().Equals("Serial No") && dt.Columns[10].ToString().Equals("Waranty Status")
            && dt.Columns[11].ToString().Equals("SVC_TYPE") && dt.Columns[12].ToString().Equals("Complaint/Issue")
            && dt.Columns[13].ToString().Equals("Customer Email Id") 
            )
        {
          f = true;
        }
        else
        {
          f = false;
        }
      }
      return f;
    }

        #endregion



        #region Display_Tracking
        // Upload Planogram Excel
        [HttpPost]
        public async Task<HttpResponseMessage> UploadDisplayTrackingExcel()
        {
            DataTable dt = new DataTable();

            string filePath = HttpContext.Current.Server.MapPath("~/Uploads/");
            string result = string.Empty;
            DateTime dts = DateTime.Now;
            StringBuilder fphypth = new StringBuilder();
            StringBuilder fpth = new StringBuilder();

            fphypth.Append(HttpContext.Current.Server.MapPath("~/Uploads/"));
            fpth.Append("/Uploads/");
            try
            {
                CRFDocMaster o = new CRFDocMaster();
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = "Error - Not Multipart Content." });
                }

                var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());
                NameValueCollection fd = provider.FormData;

                o.USER = fd["USER"];
                o.ROLE = fd["ROLE"];
                o.CFR_RECID = Convert.ToInt64(fd["CFR_RECID"]);
                o.DETAILS_TYPE = fd["DETAILS_TYPE"];

                IList<HttpContent> files = provider.Files;
                HttpContent file1 = files.Count > 0 ? files[0] : null;
                DataTable dtResult = new DataTable();
                if (files.Count > 0)
                {
                    var USER = Convert.ToString(HttpContext.Current.Request.Form["USER"]);
                    var doc_type = file1.Headers.ContentDisposition.Name.Replace("\"", string.Empty);
                    var fileName = file1.Headers.ContentDisposition.FileName.Replace("\"", string.Empty);
                    string[] ext = fileName.Split('.');
                    string extType = ext[ext.Length - 1];
                    string fn = "Display_Tracking.xlsx";

                    fpth.Append("/" + fn);
                    o.FILE_PATH = fpth.ToString();
                    fphypth.Append("\\" + fn);
                    if (File.Exists(fphypth.ToString()))
                        File.Delete(fphypth.ToString());

                    byte[] fileBytes = new byte[0];
                    if (file1 != null)
                    {
                        fileBytes = await file1.ReadAsByteArrayAsync();
                    }
                    File.WriteAllBytes(fphypth.ToString(), fileBytes);
                    DateTime od_date;
                    var oddate = HttpContext.Current.Request.Form["DATE"];
                    IFormatProvider gtu = new System.Globalization.CultureInfo("en-us", true);
                    od_date = DateTime.Now; //DateTime.Parse(oddate, gtu, System.Globalization.DateTimeStyles.AssumeLocal);
                    var ROLE = Convert.ToString(HttpContext.Current.Request.Form["ROLE"]);

                    var BAMId = Convert.ToString(HttpContext.Current.Request.Form["BAMId"]);
                    var BMId = Convert.ToString(HttpContext.Current.Request.Form["BMId"]);
                    var RBHId = Convert.ToString(HttpContext.Current.Request.Form["RBHId"]);

                    dtResult = ImportDisplayTrackingExcel(fphypth.ToString(), fn, od_date, USER, ROLE);
                }
                if (dtResult != null && dtResult.Rows.Count > 0)
                {

                    int sUCCESScount = dtResult.Select().Where(s => s["STATUS"].ToString() == "Success").Count();
                    int fAILEDrECORD = dtResult.Select().Where(s => s["STATUS"].ToString() != "Success").Count();
                    int TotalRecord = dtResult.Rows.Count;


                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Upload Successfully", data = dtResult, successRecord = sUCCESScount, failedRecord = fAILEDrECORD, totalRecord = TotalRecord });
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Invalid File Format." });
                }

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message + "ST -" + ex.StackTrace });
            }
            finally
            {
                dt.Dispose();
                fphypth.Clear();
                fpth.Clear();
            }
        }
        public DataTable ImportDisplayTrackingExcel(string filePath, string filename, DateTime od_date, string USER, string ROLE)
        {
            string conection_string = string.Empty;
            if (Path.GetExtension(filename) == ".xlsx" || Path.GetExtension(filename) == ".xls")
            {
                string filelocation = string.Empty;
                string[] SheetName = CommonHelper.Excel.GetExcelSheetName(filePath);

                long time = DateTime.Now.Ticks;
                String SequenceId = Convert.ToString(GenerateRandomNo());

                string[] newSheet = new string[SheetName.Length];
                int sheetNos = 0;
                int excelRow = 0;
                bool isSavedSuccessfully = false;
                foreach (string sheet in SheetName)
                {
                    if (!sheet.StartsWith("_") && !sheet.EndsWith("_"))
                    {
                        newSheet[sheetNos] = sheet;
                        sheetNos++;
                    }
                }
                //Check Sheet is availabe or not
                if (newSheet.Length > 0)
                {
                    string ExcelQuery = "Select * From [Upload format$]";
                    conection_string = CommonHelper.Excel.GetConnectionStringOledb(filePath);
                    OleDbDataAdapter adapter = new OleDbDataAdapter(ExcelQuery, conection_string);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    if (ValidateDisplayTrackingColumns(dt))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            #region To be UnCommented
                            //Sequence from Database                            
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                excelRow = i + 2;
                                string ENTRYDATE = DateTime.Today.ToString();
                                int Id = Convert.ToInt32(dt.Rows[i]["Id"]);
                                string DebitNoteNo = Convert.ToString(dt.Rows[i]["DEBITNOTENO"]).Trim();
                                string DebitNoteDate = Convert.ToString(dt.Rows[i]["DEBITNOTEDATE"]).Trim();
                                string Qty = Convert.ToString(dt.Rows[i]["QTY"]).Trim();
                                string DebitAmount = Convert.ToString(dt.Rows[i]["DEBITAMOUNT"]).Trim();
                                string ManagementApprovalQty = Convert.ToString(dt.Rows[i]["MANAGEMENTAPPROVALQTY"]).Trim();
                                string ManagementApprovalAprrovedTill = Convert.ToString(dt.Rows[i]["MANAGEMENTAPPROVALAPRROVEDTILL"]).Trim();
                                string ManagementApprovalepDate = Convert.ToString(dt.Rows[i]["MANAGEMENTAPPROVALEPDATE"]).ToString().Trim();


                                string Reversaldetailno = Convert.ToString(dt.Rows[i]["REVERSALDETAILNO"]).ToString().Trim();
                                string reversaldetaildate = Convert.ToString(dt.Rows[i]["REVERSALDETAILDATE"]).ToString().Trim();
                                string ReversalDetailQty = Convert.ToString(dt.Rows[i]["REVERSALDETAILQTY"]).ToString().Trim();
                                string reversalDetailAmount = Convert.ToString(dt.Rows[i]["REVERSALDETAILAMOUNT"]).ToString().Trim();
                                

                                DataTable dtStage = new DataTable();
                                string status = string.Empty;
                                string status_dtl = string.Empty;
                                
                                    dtStage = _repot.UpdateDisplayTracking(Id, DebitNoteNo, DebitNoteDate, Qty, DebitAmount, ManagementApprovalQty, ManagementApprovalAprrovedTill, ManagementApprovalepDate, Reversaldetailno, reversaldetaildate, ReversalDetailQty, reversalDetailAmount);                                
                            }                            
                            #endregion
                        }

                    }
                    else
                    {
                        return new DataTable();
                    }

                }

            }
            else
            {
                return new DataTable();
            }
            return new DataTable();
        }
        private bool ValidateDisplayTrackingColumns(DataTable dt)
        {
            bool f = false;
            if (dt.Rows.Count > 0)
            {
                if (dt.Columns[0].ToString().Equals("Id") && dt.Columns[18].ToString().Equals("DEBITNOTENO") && dt.Columns[19].ToString().Equals("DEBITNOTEDATE")
                    && dt.Columns[20].ToString().Equals("QTY") && dt.Columns[21].ToString().Equals("DEBITAMOUNT")
                    && dt.Columns[22].ToString().Equals("MANAGEMENTAPPROVALQTY")
                    && dt.Columns[23].ToString().Equals("MANAGEMENTAPPROVALEPDATE") 
                    && dt.Columns[24].ToString().Equals("MANAGEMENTAPPROVALAPRROVEDTILL")
                    && dt.Columns[25].ToString().Equals("REVERSALDETAILNO")
                    && dt.Columns[26].ToString().Equals("REVERSALDETAILDATE")
                    && dt.Columns[27].ToString().Equals("REVERSALDETAILQTY")
                    && dt.Columns[28].ToString().Equals("REVERSALDETAILAMOUNT")
                    )
                {
                    f = true;
                }
                else
                {
                    f = false;
                }
            }
            return f;
        }
        #endregion




    }
}
