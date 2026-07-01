using DisplayTrackingSystem.Models;
using DisplayTrackingSystem.Services;
using Microsoft.SqlServer.Server;
using PASystem.API.Filter;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors; 
using DisplayTrackingSystem.Common;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using System.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Web.Services.Description;
using System.Web.UI.WebControls;

namespace DisplayTrackingSystem.Controllers
{
    // Allow CORS for all origins. (Caution!)
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
 //[Authorize]
  public class DisplayController : ApiController
    {
        private DisplayService _repo = null;
        public DisplayController()
        {
            _repo = new DisplayService();
        }


        #region  Master dropdown

        // This Function Return Branch List.
        [HttpGet]
        public HttpResponseMessage GetBranch()
    {
            
      DataTable dt = new DataTable();
            try
            {
        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        
        string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetBranchList(_userId);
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

        // This Function Return Branch List BY Region Id.
        [HttpGet]
    public HttpResponseMessage GetBranchByRegionId(int RegionId)
    {
      DataTable dt = new DataTable();
      try
      {        
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetBranchByRegionID(RegionId);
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

        // This Function Return Bill TO Code By Branch Id.
        [HttpGet]
        public HttpResponseMessage GetBillToCode(string BranchId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetBillToCodeList(BranchId, _userId);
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
        public HttpResponseMessage GetBillToCodePlanogram(string BranchId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                dt = _repo.BillToCodePlanogramList(BranchId, _userId);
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
        public HttpResponseMessage GetBillToCodeBYAMId(string BranchId,int AMID)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;                
                dt = _repo.GetBillToCodeListbyAMID(BranchId, AMID);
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

        // This Function Return category List
        [HttpGet]
        public HttpResponseMessage GetCategoryList()
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetCategoryList();                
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

        // This Function Return Product List by Category Id.
        [HttpGet]
        public HttpResponseMessage GetProductListByCategoryId(string CatId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetProductListByCategoryId(CatId, _userId);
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
        // This Function Return Product List by Category Id.
        [HttpGet]
        public HttpResponseMessage GetProductListByPlanogram(string CatId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                dt = _repo.ProductListByPlanogram(CatId, _userId);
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
        // This Function Return Model LIst.
        [HttpGet]
        public HttpResponseMessage GetModelList(string ProductId = "0")
        {
            DataTable dt = new DataTable();
            try
            { 
                ProductId = (string.IsNullOrWhiteSpace(ProductId) || ProductId.Trim().ToLower() == "null")
                            ? "0"
                            : ProductId.Trim();

                dt = _repo.GetModalList(ProductId);

                return Request.CreateResponse(HttpStatusCode.OK,
                    new { success = true, message = "", data = dt });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest,
                    new { success = false, message = ex.Message });
            }
            finally
            {
                dt.Dispose();
            }
        }

        // This Function Return Model LIst.
        [HttpGet]
        public HttpResponseMessage GetAllModelList(string ProductId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetAllModalList(ProductId);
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



        // This Function Return Size List by MOdel Id.
        [HttpGet]
        public HttpResponseMessage GetSizeCapacity(int ModelId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetSizeCapacity(ModelId);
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

        // This Function Return Lookup LIst by Id.
        [HttpGet]
        public HttpResponseMessage GetLookUpByTye(string LookupName)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetLookupNameById(LookupName);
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
        #endregion

        #region DisplayRequest

        // This Function Save Display Request When Planogram Request approve.
        [HttpPost]
        public HttpResponseMessage SaveDisplayRequest(DisplayRequestModel o)
        {
            DataTable dt = new DataTable();
            try
            {
                //DataTable dtcheck = _repo.CheckHeaderCodeIsValidOrNot(o.HEADER_CODE);
                //if (dtcheck.Rows.Count == 0)
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = "Header Code is not Valid", CFR_RECID = "-1" });
                //}
                //else
                //{


                    long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                    string status = string.Empty;
                    string status_dtl = string.Empty;
                    dt = _repo.DisplayRequest_Save(o, _userId, out status, out status_dtl);
                    if (status == "SUCCESS")
                    {
                        var id = dt.Rows[0][0].ToString();
                        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, CFR_RECID = id });
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl, CFR_RECID = "-1" });
                    }
               // }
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

        // This Function Return Display Request by Filter
        [HttpGet]
        public HttpResponseMessage GetDisplayRequestByFilter(int BranchId,string BillToCode, string ProdcutId,int Size, int Model,string FromDate,string ToDate,string Status,string EOLStatus, int PageSize, int PageNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                string TotalRecord = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                dt = _repo.GetDisplayList(BillToCode, ProdcutId, _userId,BranchId, Size, Model,FromDate,ToDate, Status, EOLStatus, PageSize, PageNo,out TotalRecord);               
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt, totalrecord = TotalRecord });                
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

        // This Function Return Display Request Excel List By Filter.
        [HttpGet]
        public HttpResponseMessage GetDisplayRequestExcel(int BranchId, string BillToCode, string ProdcutId, int Model, string FromDate, string ToDate,string Status,string EOLStatus)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
              long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetDisplayExcelList(BillToCode, ProdcutId, _userId, BranchId, Model, FromDate, ToDate, Status, EOLStatus);
                //if (status == "SUCCESS")
                //{
                return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
                //}
                //else
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl });
                //}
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

        // This Function Return Display Request Detail by Id
        [HttpGet]
        public HttpResponseMessage GetDisplayRequestById(int RequestId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetDisplayRequestById(RequestId);                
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

        // This Function Delete Display Request.
        [HttpGet]
        public HttpResponseMessage DeleteDisplayRequest(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DeleteDisplayRequest(Id, out status, out status_dtl);
                if (status == "SUCCESS")
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl });
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl });
                }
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


        #region planogram

        // This Function Save Planogram by Area Manager.
        [HttpPost] 
        public HttpResponseMessage SavePlanogram(PLANOGRAMModel o)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;

                //string[] billtocorde = o.ModelId.Split(',');
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        o.Create_By = Convert.ToString(_userId);

                //for (int i = 0; i < billtocorde.Length; i++)
                //{
                o.Model = 0;// Convert.ToInt32(billtocorde[i].ToString());
                    
                    dt = _repo.Planogram_Save(o, out status, out status_dtl);
                //}

        
                if (status == "SUCCESS")
                {
                    var id = dt.Rows[0][0].ToString();
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, CFR_RECID = id });
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl, CFR_RECID = "-1" });
                }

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

        // This Function Return Planogram List by Filter.
        [HttpGet]
        public HttpResponseMessage GetPlanogramListByFilter(string BillToCode,string Branch,String Status,int PageSize,int PageNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;

                string TotalRecord = string.Empty;

                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetPlanogramList(BillToCode,Branch, _userId, Status, PageSize,PageNo,out TotalRecord);
                
                //if (status == "SUCCESS")
                //{
                return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt,totalrecord= TotalRecord });
                //}
                //else
                //{
                //    return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl });
                //}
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

        // This Function Return Planogram List Excel by BillTocode,branch and Status.
        [HttpGet]
        public HttpResponseMessage GetPlanogramListExcel(string BillToCode,string Branch, string Status)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetPlanogramExcelList(BillToCode, Branch, _userId, Status);                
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

        // This Function Return Planogram Detail by Id
        [HttpGet]
        public HttpResponseMessage GetPlanogramListByIdr(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetPlanogramById(Id);
                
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

        // This Function Return Branch GMT Code by Bill TO Code.
        [HttpGet]
        public HttpResponseMessage GetGMTCodeByBillToCode(string BillToCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetGMTCodeByBillToCode(BillToCode);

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
        public HttpResponseMessage GetGTMforplanogram(string BillToCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GTMforplanogram(BillToCode);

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

        // This Function Delete Planogram
        [HttpGet]
        public HttpResponseMessage DeletePlanogram(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DeletePlanogram(Id,out status,out status_dtl);
                if (status == "SUCCESS")
                {
                return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl });
            }
                else
            {
                return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl });
            }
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

        // This Function Return Actual Quantity From Planogram
        [HttpGet]
    public HttpResponseMessage GetActualQuantityFromPlanogram(string BillToCode, int ProductId,string Model, string GMTCode)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        dt = _repo.GetActualQuantityFromPlanogram(BillToCode, ProductId,Model, 1, GMTCode);
        if (dt != null && dt.Rows.Count > 0)
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = Convert.ToString(dt.Rows[0]["Quantity"]),nottobilled= Convert.ToString(dt.Rows[0]["NotToBilled"]), issuedquantity = Convert.ToString(dt.Rows[0]["IssuedQuantity"]), pendingquantity = Convert.ToString(dt.Rows[0]["PendingbutNotApproved"]) });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = "0" });
        }
        
        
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

        // This Function Remove Planogram by Id.
        [HttpGet]
    public HttpResponseMessage RemovePlanogramById(int Id)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.RemovePlanogramByID(Id);
        
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = Convert.ToString(dt.Rows[0]["col1"]) });
        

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


        #region EPApprovalRequest
        // This Function Return EP Approval Request List.
        [HttpGet]
        public HttpResponseMessage GetEpApprovalRequest(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int? Size, int Model, int Product)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetEPApprovalList(UserId, Role, Status, Branch, FromDate, ToDate, Size ?? 0, Model, Product);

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

      
        //    [HttpGet]
        //public HttpResponseMessage GetEpApprovalRequest(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Size, int Model, int Product)
        //{
        //  DataTable dt = new DataTable();
        //  try
        //  {        
        //    string status = string.Empty;
        //    string status_dtl = string.Empty;
        //    dt = _repo.GetEPApprovalList(UserId, Role, Status, Branch, FromDate,ToDate, Size, Model,Product);

        //    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });        
        //  }
        //  catch (Exception ex)
        //  {
        //    return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
        //  }
        //  finally
        //  {
        //    dt.Dispose();
        //  }
        //}

        // This Function Update EP Approval Request
        //    [HttpPost]
        //public HttpResponseMessage UpdateEpApprovalRequest(List<UpdateDisplayApprovalModel> obj)
        //{
        //  DataTable dt = new DataTable();
        //  try
        //  {
        //    string status = string.Empty;
        //    string status_dtl = string.Empty;
        //            long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        //            //dt = _repo.ProductListByPlanogram(CatId, _userId);
        //            foreach (UpdateDisplayApprovalModel model in obj)
        //    {
        //      dt = _repo.UpdateApprovalRequest(Convert.ToString(model.RequestId), model.Role, model.Status,model.REMARKS, _userId);
        //                status_dtl = "Record Updated Successfully";
        //                SendMail sm = new SendMail();
        //                string bmEmailId = string.Empty;
        //               // string bamEmailId = string.Empty;
        //                string RBHEmailId = string.Empty;
        //                string BranchCode = string.Empty;
        //                string AmMailId = string.Empty;
        //                if (model.Role == "RBH" && model.Status == "Approved")
        //                {
        //                    try
        //                    {
        //                        bmEmailId = Convert.ToString(dt.Rows[0]["bmusermail"]);
        //                       // bamEmailId = Convert.ToString(dt.Rows[0]["bamusermail"]);
        //                        RBHEmailId = Convert.ToString(dt.Rows[0]["RBHuserMail"]);
        //                        BranchCode = Convert.ToString(dt.Rows[0]["BranchCode"]);
        //                        AmMailId = Convert.ToString(dt.Rows[0]["AMUserMail"]);

        //                        BranchCode = BranchCode + "-" + Convert.ToString(model.RequestId);
        //                        string AMSubject = "Display request Approval  (AM and " + BranchCode + ")";
        //                        string BAMSubject = "Display request Approval  (BAM and " + BranchCode + ")";
        //                        string BMSubject = "Display request Approval  (BM and " + BranchCode + ")";
        //                        string Subject = "Display request Approval  (RBH and " + BranchCode + ")";

        //                        DataTable dtrequest = _repo.getdisplayrequestDet_proc(model.RequestId);



        //                        string AMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["AMName"]), dtrequest, BranchCode); //"Dear AM, We would like to inform you that the display request has been successfully approved for " + BranchCode;
        //                        sm.SendMailTouser(AMSubject, AMBody, AmMailId);

        //                        //string BAMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["BAMName"]), dtrequest, BranchCode);// "Dear BAM, We would like to inform you that the display request has been successfully approved for " + BranchCode;
        //                        //sm.SendMailTouser(BAMSubject, BAMBody, bamEmailId);
        //                        string BMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["BMName"]), dtrequest, BranchCode); // "Dear BM, We would like to inform you that the display request has been successfully approved for " + BranchCode;
        //                        sm.SendMailTouser(BMSubject, BMBody, bmEmailId);
        //                        string RBHBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["RBHName"]), dtrequest, BranchCode); //"Dear RBH,We would like to inform you that the display request has been successfully approved for " + BranchCode;                                                        
        //                        sm.SendMailTouser(Subject, RBHBody, RBHEmailId);

        //                        status_dtl = Convert.ToString(dt.Rows[0]["MSG"]);
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = ex.Message.ToString()});
        //                    }
        //                }

        //    }        
        //    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
        //  }
        //  catch (Exception ex)
        //  {
        //    return Request.CreateResponse(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
        //  }
        //  finally
        //  {
        //    dt.Dispose();
        //  }
        //}

        public HttpResponseMessage UpdateEpApprovalRequest(List<UpdateDisplayApprovalModel> obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                //dt = _repo.ProductListByPlanogram(CatId, _userId);
                foreach (UpdateDisplayApprovalModel model in obj)
                {
                    dt = _repo.UpdateApprovalRequest(Convert.ToString(model.RequestId), model.Role, model.Status, model.REMARKS, _userId);

                    
                    status_dtl = (dt.Rows.Count > 0 && dt.Columns.Contains("msg"))
                          ? Convert.ToString(dt.Rows[0]["msg"])
                          : "Record Updated Successfully";

                    if (model.Role == "RBH" && model.Status == "Approved")
                    {
                        try
                        {
                            SendMail sm = new SendMail();
                            string bmEmailId = string.Empty;
                            string bamEmailId = string.Empty;
                            string RBHEmailId = string.Empty;
                            string BranchCode = string.Empty;
                            string AmMailId = string.Empty;

                            bmEmailId = Convert.ToString(dt.Rows[0]["bmusermail"]);
                            bamEmailId = Convert.ToString(dt.Rows[0]["bamusermail"]);
                            RBHEmailId = Convert.ToString(dt.Rows[0]["RBHuserMail"]);
                            BranchCode = Convert.ToString(dt.Rows[0]["BranchCode"]);
                            AmMailId = Convert.ToString(dt.Rows[0]["AMUserMail"]);

                            BranchCode = BranchCode + "-" + Convert.ToString(model.RequestId);
                            string AMSubject = "Display request Approval  (AM and " + BranchCode + ")";
                            string BAMSubject = "Display request Approval  (BAM and " + BranchCode + ")";
                            string BMSubject = "Display request Approval  (BM and " + BranchCode + ")";
                            string Subject = "Display request Approval  (RBH and " + BranchCode + ")";

                            DataTable dtrequest = _repo.getdisplayrequestDet_proc(model.RequestId);

                            if (!string.IsNullOrWhiteSpace(AmMailId))
                            {
                                string AMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["AMName"]), dtrequest, BranchCode);
                                sm.SendMailTouser(AMSubject, AMBody, AmMailId);
                            }

                            if (!string.IsNullOrWhiteSpace(bamEmailId))
                            {
                                string BAMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["BAMName"]), dtrequest, BranchCode);
                                sm.SendMailTouser(BAMSubject, BAMBody, bamEmailId);
                            }

                            if (!string.IsNullOrWhiteSpace(bmEmailId))
                            {
                                string BMBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["BMName"]), dtrequest, BranchCode);
                                sm.SendMailTouser(BMSubject, BMBody, bmEmailId);
                            }

                            if (!string.IsNullOrWhiteSpace(RBHEmailId))
                            {
                                string RBHBody = getEmailContent(Convert.ToString(dtrequest.Rows[0]["RBHName"]), dtrequest, BranchCode);
                                sm.SendMailTouser(Subject, RBHBody, RBHEmailId);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Mail fail hone par bhi DB ka status_dtl already set hai upar,
                            // isliye yahan sirf log karo, response ko mat todo
                            status_dtl = status_dtl + " (Mail Error: " + ex.Message + ")";
                        }
                    }
                }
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
        protected string getEmailContent(string RoleName,DataTable dt,string BrachCode)
        {
            StringBuilder str = new StringBuilder();

            str.Append("<!DOCTYPE html>");
            str.Append("<html lang='en'>");
            str.Append("<head>");
            str.Append("<meta charset='UTF-8'>");
            str.Append("<meta name='viewport' content='width=device-width,initial-scale = 1.0'>");
            str.Append("<link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>");
            
            str.Append("</head>");
            str.Append("<body style='font-family:Arial,sans-serif;font - size: 14px; margin: 20px;'>");
            str.Append("<div class='container'>");            
            str.Append("<p>Dear <strong>"+ RoleName + "</strong>,</p>");
            str.Append("<p>Your Display request has been approved as per below details.</p>");
            str.Append("<p>");
            str.Append("<strong>Ref.No.</strong> "+ BrachCode + "");
            str.Append("<span style='font-style:italic;'></span>");
            str.Append("</p>");
            str.Append("<table class='table table-bordered' style='margin-top:20px;' border='1' cellspacing='0' >");
            str.Append("<thead class='table-light'>");
            str.Append("<tr>");
            str.Append("<th>BILL_TO_CODE</th>");
            str.Append("<th>GTM_CODE</th>");
            str.Append("<th>GTM_NAME</th>");
            str.Append("<th>PRODUCT</th>");
            str.Append("<th>MODEL</th>");
            str.Append("<th>SIZE_NAME</th>");
            str.Append("<th>Display Req.Qty.</th>");
            str.Append("<th>Normal Billing Req.Qty.</th>");
            str.Append("</tr>");
            str.Append("</thead>");
            str.Append("<tbody>");
            str.Append("<tr>");
            str.Append("<td>"+ dt.Rows[0]["bill_to_code"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["gmt_code"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["GTM_NAME"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["product"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["model"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["size_name"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["request_quantity"].ToString() + "</td>");
            str.Append("<td>"+ dt.Rows[0]["BillingUnit"].ToString() + "</td>");
            str.Append("</tr>");
            str.Append("</tbody>");
            str.Append("</table>");
            str.Append("<p>Regards,</p>");
            str.Append("</div>");
            str.Append("</body>");
            str.Append("</html>");

            return str.ToString();

        }


        // This Function Return EP Approval Planogram
        [HttpGet]
    public HttpResponseMessage GetEpApprovalPlanogran(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEPApprovalPlanogramList(UserId, Role, Status, Branch, FromDate, ToDate, Model, Product);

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

    // This Function Update Planogram
    [HttpPost]
    public HttpResponseMessage UpdateEpApprovalPlanogram(List<UpdateDisplayApprovalModel> obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        foreach (UpdateDisplayApprovalModel model in obj)
        {
          dt = _repo.UpdateApprovalPlanogram(Convert.ToString(model.RequestId), model.Role, model.Status,model.REMARKS);
        }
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

        #endregion

        #region eOL
    // This Function Save EOL Approval.
    [HttpPost]
    public HttpResponseMessage SaveEOLAPPROVAL(EolApprovalModel o)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.EOLAPPROVAL_Save(o, out status, out status_dtl);
        if (status == "SUCCESS")
        {
          var id = dt.Rows[0][0].ToString();
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, CFR_RECID = id });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl, CFR_RECID = "-1" });
        }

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

    // This Function Return EOL Approval.
    [HttpGet]
    public HttpResponseMessage GetEOLApproval(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEolApprovalList(UserId, Role, Status, Branch, FromDate, ToDate,Model,Product);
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

        // This Function UPdate EOL Approval.
        [HttpPost]
    public HttpResponseMessage UpdateEOLApproval(List<UpdateDisplayApprovalModel> obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        foreach (UpdateDisplayApprovalModel model in obj)
        {
          dt = _repo.UpdateEolApproval(Convert.ToString(model.RequestId), model.Role, model.Status, model.REMARKS);
        }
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
        // This Function Return Dashboard List by Branch and User Id.
        [HttpGet]
    public HttpResponseMessage GetDashboard(int Branch,int UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetDashboardData(Branch,UserId);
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
        // This Function Return Area Manager Wise Request.
        [HttpGet]
    public HttpResponseMessage GetAreaManagerWiseRequest(int Branch, int UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAreaManagerWiseRequest(Branch, UserId);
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
        // This Function Return Exceeding Planogram List by Bramnch and UserId
        [HttpGet]
    public HttpResponseMessage GetExceedingPlanogramList(int Branch, int UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetExceedingPlanogramList(Branch, UserId);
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
        #endregion
        // This Function Save Display Manage Debit Note
        [HttpPost]
    public HttpResponseMessage SaveDisplayManageDebitNote(DisplayManageDebitNoteModel o)
    {
      DataTable dt = new DataTable();
      try
      {

        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        o.Create_By = Convert.ToString(_userId);
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.DisplayManagement_Debit_Note(o, _userId, out status, out status_dtl);
        if (status == "SUCCESS")
        {
          var id = dt.Rows[0][0].ToString();
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, CFR_RECID = id });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl, CFR_RECID = "-1" });
        }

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

    [HttpPost]
    public HttpResponseMessage SaveSellInDataStatus(SellInDataModel o)
    {
      DataTable dt = new DataTable();
      try
      {

        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.SaveSaleInStatus(o, _userId, out status, out status_dtl);
        if (status == "SUCCESS")
        {
          var id = dt.Rows[0][0].ToString();
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, CFR_RECID = id });
        }
        else
        {
          return Request.CreateResponse(HttpStatusCode.OK, new { success = false, message = status_dtl, CFR_RECID = "-1" });
        }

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
    public HttpResponseMessage GenratePdfFile(string GroupId)
    {
      DataTable dt = new DataTable();
      try
      {
        //string GroupId = "175b1cee-739d-449e-be7c-0f5497b0de6f";
       dt = _repo.GetConsumerDetailByGroupId(GroupId);
        decimal TOTALaMOUNT = 0;
        DataTable dtdetail = new DataTable();
        dtdetail = _repo.GetDealerAMCDetailByGroupId(GroupId);

        string Filename = GroupId+".pdf";
      var _pdf = HttpContext.Current.Server.MapPath("~/WebDoc/") + Filename;

      StringBuilder str = new StringBuilder();      

      str.Append("<div class='print-amc'>");
      str.Append("<div class='first-page'>");
      str.Append("<div class='d-flex align-items-center justify-content-between'>");
      str.Append("<span><img src='https://debugbook.com/happy-logo.jpg' class='print-img'></span>");
      str.Append("<h3 class='main-heading-amc'>HAPPY LIVING PLAN</h3>");
      str.Append("  <span><img src='https://debugbook.com/lg-logo.png' class='print-img'></span>");
      str.Append("</div>");
      str.Append("<div class='middle-content'>");
      str.Append("  <div>");
      str.Append("    <span><b>Dear Customer,</b></span><br>");
      str.Append("<p>Received with thanks from "+ dt.Rows[0]["CUSTOMERNAME"].ToString() + ", Resident of "+ dt.Rows[0]["ADDRESS"].ToString() + ", an amount of Rs "+ dt.Rows[0]["AMOUNT"].ToString() + " (${totalInWords}  ${decimal == 'Only'?'':'and '+decimal+' paise Only'} ) by "+ dt.Rows[0]["PAYMENTMODE"].ToString() + " Drawn on "+ dt.Rows[0]["CHEQUENO"].ToString() + " "+ dt.Rows[0]["CARDNO"].ToString() + " "+ dt.Rows[0]["TRANSACTIONNO"].ToString() + ", against the AMC of the product mentioned below, which has been purchased vide Invoice No. ${'_________________'} date "+ dt.Rows[0]["CREATION_DATE"].ToString() + "</p>");
      str.Append("</div>");
      str.Append("<div class='table-data'>");
      str.Append("<table class='table table-responsive' [cellPadding]='0' [cellSpacing]='0'>");
      str.Append("<tr>");
      str.Append("<td colspan='5'><b>Product Details</b></td>");
      str.Append("<td colspan='5'><b>AMC Details</b></td>");
      str.Append("</tr>");
      str.Append("<tr>");
      str.Append("<th>Seq.No</th>");
      str.Append("<th>Product</th>");
      str.Append("<th>Model</th>");
      str.Append("<th>Serial No.</th>");
      str.Append("<th>Purchase Date</th>");
      str.Append("<th>HLP No</th>");
      str.Append("<th>Type</th>");
      str.Append("<th>Start Date</th>");
      str.Append("<th>End Date</th>");
      str.Append("<th>Amount</th>");
      str.Append("</tr>");
      str.Append("<tr>");
        for (int i = 0; i < dtdetail.Rows.Count; i++)
        {        
        str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i][""]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["Product"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["MODEL"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["SERIALNUMBER"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["DATEOFPURCHASE"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["HLPNO"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["HLPPLANCODE"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["AMCSTARTDATE"]) + "</td>");
      str.Append("<td>"+ Convert.ToString(dtdetail.Rows[i]["AMCENDDATE"]) + "</td>");
      str.Append("<td class='text-right'>"+ Convert.ToString(dtdetail.Rows[i]["AMOUNT"]) + "</td>");
      str.Append("</tr>");
          TOTALaMOUNT = TOTALaMOUNT + Convert.ToDecimal(dtdetail.Rows[i]["AMOUNT"]);
          }
          str.Append("<tr>");
      str.Append("<td colspan='9' class='text-right'>Total Amount</td>");
      str.Append("<td class='text-right'>"+ TOTALaMOUNT + "</td>");
      str.Append("</tr>");
      str.Append("</table>");
      str.Append("</div>");
      str.Append("<div class='d-flex'>");
      str.Append("<div class='dealer-details'>");
        
      str.Append("<p style='margin-bottom:5px;'><span>Dealer Name</span>: "+ Convert.ToString(dt.Rows[0]["SSE_NAME"]) + "</p>");
      str.Append("<p style='margin-bottom:5px;'><span>Address</span>: "+ Convert.ToString(dt.Rows[0]["ADDRESS"]) + "</p>");
      str.Append("<p style='margin-bottom:5px;'><span>Pin Code</span>: "+ Convert.ToString(dt.Rows[0]["PINCODE"]) + "</p>");
      str.Append("<p style='margin-bottom:5px;'><span>Phone No</span>: "+ Convert.ToString(dt.Rows[0]["PHONERESI"]) + "</p>");
      str.Append("<p style='margin-bottom:5px;'><span>E-Mail</span>: "+ Convert.ToString(dt.Rows[0]["EMAILID"]) + "</p>");
      str.Append("</div>");
      str.Append("<div class='dealer-details2'>");
      str.Append("<p><b>Payment Received by:</b></p>");
      str.Append("<p class='dealer-sign'><b>Dealer Signature & Stamp:</b></p>");
      str.Append("</div>");
      str.Append("</div>");
      str.Append("<div class='declare'>");
      str.Append("<b>Declaration by the Customer :-</b>");
      str.Append("<p>I would like to maintain my above mentioned products through LG Happy Living Plan, I have read and understood the terms & conditions of the contract as detailed Attached/overleaf.</p>");
      str.Append("</div>");
      str.Append("<div class='d-flex mt - 20px'>");
      str.Append("<div class='dealer-details'>");
      str.Append("<p><span>Date:</span> "+ Convert.ToString(dt.Rows[0]["CREATION_DATE"]) + "</p>");
      str.Append("</div>");
      str.Append("<div class='dealer-details2 dealer-details3'>");
      str.Append("<p style='margin-bottom: 5px'><b>Signature of the Customer: "+ Convert.ToString(dt.Rows[0]["SSE_NAME"]) + "</b></p>");
      str.Append("<p style='margin-bottom: 5px'><b>Mobile No : </b>"+ Convert.ToString(dt.Rows[0]["MOBILENUMBER"]) + "</p>");
      str.Append("<p style='margin-bottom: 5px'><b>E-Mail id: </b>"+ Convert.ToString(dt.Rows[0]["EMAILID"]) + "</p>");
      str.Append("</div>");
      str.Append("</div>");
      str.Append("<div class='declare'>");
      str.Append("<b>Note:</b>");
      str.Append("<p>LG AMC Invoice will be E-mailed/ couriered to the customer within 30 days<br>");
      str.Append("  -Use HLP No as reference, for any future correspondence.</p>");
      str.Append("</div>");
      str.Append("</div>");
      str.Append("<div class='second-page print-hidden'>");
      str.Append("</div>");
      str.Append("<div class='d-flex align-items-center justify-content-center'>");
      str.Append("  <h3 class='main-heading-amc main - heading - amc2'>Terms & Conditions</h3>");
      str.Append("</div>");
      str.Append("<div class='term-list'>");
      str.Append("  <ol>");
      str.Append("<li>This contract is offered to the customers who are residing within the municipal limits of the city/town of company's authorized service centres. However customers residing outside the municipal limits of the city/town of our service centre can also opt for this contract, but in this case this service will be undertaken only at the service centre and the customer will have to bring the set at his own expense to the service centre.</li>");
      str.Append("<li>In case the service contract is to be entered into after the expiry of warranty period or of previous contract, the contract will be accepted subject to checking of the equipment by the company's representative and verifying that it is in working condition. In case set is found defective and any repair needs to be done, then it will be repaired first and taken into contract and the cost (labour and parts) shall be borne by the customer.</li>");
      str.Append("<li>All payments are to be made in advance along with the contract.</li>");
      str.Append("<li>The contract shall be valid for a period as mentioned in the contract form, or the LGEIL invoice, duly signed by LGEIL representative. 5. Acceptance/Renewal of contract after expiry of the contract shall be at the discretion of the company.</li>");
      str.Append("<li>The customer shall register the complaint LG call centres only. Any change of address must be notified by the customer in advance.</li>");
      str.Append("<li>The company shall be under no obligation to provide repair/service because of improper use, unauthorized alteration, modification or or substitution of any part or Sr. No. of the machine is altered, defaced or removed, abnormal voltage fluctuation, rat bite, neglect, act of god like floods, lightening, earthquakes etc.. or causes other than ordinary use. If our service is required as result of the causes stated above, such services shall be extra charge.</li>");
      str.Append("<li>All defective components shall be replaced with compatible working parts and defective parts shall be company's property.</li>");
      str.Append("<li>While every effort shall be made to give preferential attention to emergency breakdown of the equipment, the company shall not be held responsible for any loss arising.</li>");
      str.Append("<li>In case the customer wants to cancel the contract before the completion of the contract period, there shall be refund of the charges for unexpired period.</li>");
      str.Append("<li>The contract is not transferable in event of resale/gift to any person and no refund shall be given.</li>");
      str.Append("<li>The equipment brought to the service centre will remain there at customer risk and the company will not be responsible for any damages caused due to the factors beyond its control.</li>");
      str.Append("<li>Transportation for taking appliance to the authorized service centre for repairs shall be borne by the customer as per the applicable rates, for split AC gas charging transportation will be charged for bringing equipment to customer site.</li>");
      str.Append("<li>Damage to the product or any parts due to Transportation/Shifting is not covered under this contract.</li>");
      str.Append("<li>The AMC shall cover the following parts under the AMC contract.</li>");
      str.Append("<li>HA/AC Products: Compressor, Thermostat, Relay, OLP, Fan Motors, Timers, PCB, Heaters, Air dampers. Ice maker, temperature sensors, Evaporators, Condensers, Refrigerant charging. Driers, Capillary, Blowers, Fan Blade, Control box. Magnetron, Electrical switches, transformers (internal), Diodes, Capacitor, Wire harness, Wash and Spin motors, Gear box, Clutch Assy., Drum, Inner tub. Bellows, bearing & lip seal. Drain motor, Pump, Electrical valves. Buzzer, Suspension, Key Membrane, Remote PCB.</li>");
      str.Append("<li>HE Products: Chassis, PCB, Tuner, Picture tube, LCD module, Electrical switches, PDP module, SMPS, FBT, Guns, Speakers, Capacitors, Diodes, Transformer, Transistors, IC, Remote PCB.</li>");
      str.Append("<li>Main liner crack, Doors, Bulbs, rubber pads, remote, stabilizers, consumables, and any damage to the aesthetical components shall not be covered under this contract.</li>");
      str.Append("<li>Water Purifier (Comprehensive): Only 1 time free replacement of all inside filters, i.e. Sediment, Pre Carbon, RO Membrane and Post Carbon filter at the time of entering in AMC and 3 time free replacement of Pre Filter Candle (after every 4 month) in 1 year. Any filter replacement apart from mentioned condition will be on chargeable basis only. This AMC shall the following parts under the AMC contract like Compressor (only for hot & cold model), Booster Pump, PCB, Sensors, Solenoid Valve, Low pressure switch, UV lamp.</li>");
      str.Append("<li>Water purifier Labor AMC: Cover 3 preventive maintenance visits (for Electrolysis Sterilization) including replacement of Pre filter candle after every 4 months in 1 year, and attending to breakdown calls during the tenure of the contract. However, repair/replacement of spares/parts (if found defective) shall be on chargeable basis including consumables like all inside filters, gas (if applicable).</li>");
      str.Append("<li>This contract does not include any kind of software support or installations. LGEIL shall not be responsible for the damage to, or loss of any programs, data or removable storage media including any consequential loss or damage.</li>");
      str.Append("<li>All third party peripherals, whether purchased as a part of the system, or bundled with it, come with the prevailing agent's Warranty, and LGEIL makes no warranty whatsoever on their behalf. Example includes: Tata Indicom Phone, Printers or UPS</li>");
      str.Append("<li>This contract will not be valid for any time not supplied or certified from LGEIL and covers the basic configuration only shipped from LGEIL factory. Any additions/Alterations to hardware will not form part of contract and will be changeable to customer.</li>");
      str.Append("<li>LGEIL will repair/replace any defective parts and correct any problems resulting from workmanship free of charge. LGEIL reserves the right to use reconditioned parts with performance parameters equal to those of new parts in connection with any services performed under LGEIL limited warranty. Defective parts need to be submitted to LGEIL or Authorized Service Centre and becomes property of Customer Care (Toll free): 1800-315-99999, 1800-180-9999 or Visit us: www.lg.com/in/support LGEIL.</li>");
      str.Append("<li>All disputes are subject to New Delhi Juridistiction.</li>");
      str.Append("<li>Pricing, Terms and conditions are subject to change without any notice.</li>");
      str.Append("</ol>");
      str.Append("</div>");
      str.Append("<div class='office'>");
      str.Append("<h4>Regd.Office : A Wing(3rd Floor) D-3, Distinct Center Saket, New Delhi-110017<br>");
      str.Append("(Corporate Identity Number : U3210DL1997PTC220109)</h4>");
      str.Append("</div>");
      str.Append("</div>");
      str.Append("<div class='print-footer text-right'>");
      str.Append("<b>Customer Care (Toll free): 1800-315-99999, 1800-180-9999 or Visit us: www.lg.com/in/support</b>");
      str.Append("</div>");
      str.Append("</div>");
      str.Append("<style>");

      str.Append(".print-amc { width: 100%; background-color: #fff; padding: 0px; }");
      str.Append(".print-img { width: 120px; }");
      str.Append(".main-heading-amc { font-size: 22px; text-decoration: underline; margin: 0; margin-top: 20px; }");
      str.Append(".d-flex { display: flex; }");
      str.Append(".align-items-center { align-items: center; }");
      str.Append(".justify-content-between { justify-content: space-between; }");
      str.Append(".middle-content { margin-top: 30px; line-height: 24px; font-size: 14px; }");
      str.Append(".table-data table td, .table-data table th { border: 0.5px solid #555; text-align: center; padding: 4px; font-size: 12px; }");
      str.Append(".table-data { margin: 30px 0; width: 100%; }");
      str.Append(".table-data table { width: 100%;border-spacing: 0;    border-collapse: collapse; }");
      str.Append(".table-data table th { background-color: #c0c0c0; color: #222; }");
      str.Append(".text-right { text-align: right !important; }");
      str.Append(".dealer-details p { margin-bottom: 5px; }");
      str.Append(".dealer-details { width: 50%; }");
      str.Append(".dealer-sign { margin-top: 90px; }");
      str.Append(".declare { margin-top: 30px; }");
      str.Append(".declare b { font-size: 16px; }");
      str.Append(".mt-20px { margin-top: 20px; }");
      str.Append(".dealer-details3 p { margin-bottom: 5px !important; }");
      str.Append(".justify-content-center { justify-content: center; }");
      str.Append("ol li { line-height: 24px; font-size: 12px; }");
      str.Append("ol { margin-top: 30px; padding-left: 20px; }");
      str.Append(".office h4 { font-weight: 600; text-align: center; line-height: 30px; margin-top: 40px; font-size: 15px; }");
      str.Append(".second-page { page-break-before: always; page-break-after: always; }");
      str.Append(".main-heading-amc2 { margin-top: 20px; }");
      str.Append("@page { size: letter; margin: 5mm 5mm 5mm 5mm; }");
      str.Append("@media print { html, body { height: max-content; margin: 0 !important; padding: 0 !important; overflow: hidden; } }");
      str.Append(".print-footer { position: fixed; bottom: 0px; left: 0; right: 0; border-top: 1px solid #000; font-size: 12px; padding-top: 5px; }");
      str.Append("body { font-family: Arial, sans-serif; }");
      str.Append("</style>");

      //var pdf = Pdf.From(str.ToString()).OfSize(PaperSize.A4);
      //byte[] content = pdf.Content();
      //File.WriteAllBytes(_pdf, content);

      
        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Genrate Successfully" });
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

        // This Function Return Planogram Request by Branch and user Id.
        [HttpGet]
    public HttpResponseMessage GetPlanogramRequest(int Branch, int UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetPlanogramRequest(Branch, UserId);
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
        // This Function Return EOL Request by Branch Id and UserId.
        [HttpGet]
    public HttpResponseMessage GetEOLRequest(int Branch, int UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetEOLRequest(Branch, UserId);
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
    public HttpResponseMessage GetMerchandiserList(string Branch, string BillingCode,string GTMCode, string ProductId, string model, string FromDate,string ToDate,string Size)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetMerchandiserList(Branch, BillingCode,GTMCode,ProductId,model, FromDate,ToDate, Size);
        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "Merchandiser List", data = dt });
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
    public HttpResponseMessage GetSSEList(string Branch, string BillingCode, string GTMCode, string ProductId, string model, string FromDate, string ToDate, string Size)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetSSEList(Branch,BillingCode, GTMCode,ProductId,model, FromDate, ToDate, Size);        
        return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "SSE List", data = dt });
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

        // This Function Process Final Calculation
        [HttpGet]
        public HttpResponseMessage ProcessFinalCalculation(string TodayDate)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.FinalProcessDDR(TodayDate);
                return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Processed Successfully" });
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

        // This Function Process Merchandiser Calculation
        [HttpGet]
        public HttpResponseMessage ProcessMerchandiserCalculation(string TodayDate)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.FinalMerchandiserCalculation(TodayDate);
                return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = "File Processed Successfully" });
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

        // This Function Return Size List by Product Id
        [HttpGet]
        public HttpResponseMessage GetSizeListbyProductId(int ProductId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetSizeListByProductId(ProductId);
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

        // This Function Return Model List by Size Id and Product Id.
        [HttpGet]
        public HttpResponseMessage GetModelListbySize(int ProductId,string Size)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetModelListBySize(ProductId,Size);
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



        async public void getNewDisplayUsers()
        {
            StringBuilder sb = new StringBuilder();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl = ConfigurationManager.AppSettings["UMSApiUrl"];
                    string AURL = ConfigurationManager.AppSettings["UMSKey"];
                    apiUrl = apiUrl + AURL;
                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode();
                    string responseData = await response.Content.ReadAsStringAsync();
                    //string responseData = "{\"data\":[{\"userId\":\"adcc06db-31b1-4235-bf4d-b8069d0643ef\",\"employeeCode\":\"IL199675\",\"name\":\"NAVNEET KARKARA\",\"emailId\":\"navneet.karkara@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHA\",\"branch\":\"CHANDIGARH SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chandigarh Regional Office\",\"divCode\":null,\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:56:39.439069\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T21:56:35.508522\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:56:39.439286\"},{\"userId\":\"cce02fde-854c-42d8-9866-c3825e5c0792\",\"employeeCode\":\"IL199337\",\"name\":\"VISHAL JAGOTA\",\"emailId\":\"vishal.jagota@lge.com\",\"contactNumber\":\"98733 0015\",\"auCode\":\"DEL\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"D.G.M.\",\"department\":\"Delhi Retail Operation\",\"divCode\":\"DEL\",\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:02:16.437385\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:44:18.602055\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:02:16.437584\"},{\"userId\":\"94e2746b-5c50-4b3b-a79f-93b826f15533\",\"employeeCode\":\"IL200049\",\"name\":\"NEERAJ SAXENA\",\"emailId\":\"neeraj.saxena@lge.com\",\"contactNumber\":\"9721777744\",\"auCode\":\"VAR\",\"branch\":\"VARANSAI\",\"siteCode\":\"Corporate\",\"designation\":\"A.G.M.\",\"department\":\"Varanasi Sales - HS/MS\",\"divCode\":\"VAR\",\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:05:04.77407\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:36:56.829653\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:05:04.774199\"},{\"userId\":\"b308fe3e-ae63-4a43-8964-6d8d2d5dac61\",\"employeeCode\":\"IL200090\",\"name\":\"ABHIJEET SHARMA\",\"emailId\":\"abhijeet1.sharma@lge.com\",\"contactNumber\":\"90507 7365\",\"auCode\":\"DEN\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Delhi North Sales - HS/MS\",\"divCode\":\"DEN\",\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T15:49:40.593097\",\"createdBy\":\"91e2a1b6-0d4f-4eb4-a439-fba2886e6851\",\"creationDate\":\"2026-06-01T12:36:29.387514\",\"lastUpdatedBy\":\"91e2a1b6-0d4f-4eb4-a439-fba2886e6851\",\"lastUpdateDate\":\"2026-06-11T15:49:40.593255\"},{\"userId\":\"1621b09d-1661-42b3-b927-1b45934f2b8a\",\"employeeCode\":\"IL190489\",\"name\":\"SANDEEP KUMAR PATRO\",\"emailId\":\"sandeep.patro@lge.com\",\"contactNumber\":\"9876543210\",\"auCode\":\"BHU\",\"branch\":\"BHUBNESHWAR\",\"siteCode\":\"Corporate\",\"designation\":\"D.G.M.\",\"department\":\"Bhubneshwar Sales - HE/HA\",\"divCode\":null,\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:59:02.539305\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-12-04T10:28:49.626014\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:59:02.539513\"},{\"userId\":\"1c8cc7cc-fb6a-4594-9de3-f3bf43d0c019\",\"employeeCode\":\"IL190143\",\"name\":\"SHEEBU DAVID\",\"emailId\":\"sheebu.david@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHE\",\"branch\":\"CHENNAI SALES DISTRIBUTION\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"HE Sellout India 4\",\"divCode\":null,\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:55:02.595834\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T21:58:07.176149\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:55:02.596038\"},{\"userId\":\"68c038d2-c378-4b41-806d-8f6673a2c208\",\"employeeCode\":\"IL198327\",\"name\":\"ABHINAVA SRIVASTAVA\",\"emailId\":\"abhinava.srivastava@lge.com\",\"contactNumber\":\"9828011065\",\"auCode\":\"VAR\",\"branch\":\"VARANSAI\",\"siteCode\":\"Corporate\",\"designation\":\"A.G.M.\",\"department\":\"Varanasi Sales\",\"divCode\":\"VAR\",\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:02:44.791556\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:47:00.139264\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:02:44.791775\"},{\"userId\":\"fb2f9cc9-2e3b-48f1-91b6-466fb28f1347\",\"employeeCode\":\"IL202358\",\"name\":\"BABLU NATH SINGH THAKUR\",\"emailId\":\"bablu.thakur@lge.com\",\"contactNumber\":\"9151034480\",\"auCode\":\"VAR\",\"branch\":\"VARANSAI\",\"siteCode\":\"Corporate\",\"designation\":\"A.G.M.\",\"department\":\"Varanasi Accounts\",\"divCode\":\"VAR\",\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T14:19:43.906591\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:42:25.343077\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T14:19:43.906786\"},{\"userId\":\"8215f667-b211-4b2c-ba3e-d56f6f7d5e87\",\"employeeCode\":\"IL199220\",\"name\":\"NIKHIL KAPOOR\",\"emailId\":\"nikhil.kapoor@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHA\",\"branch\":\"CHANDIGARH SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chandigarh UP Country Sales\",\"divCode\":null,\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:58:11.075013\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:08:33.115235\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:58:11.075285\"},{\"userId\":\"44b18be0-40d9-487e-a740-4b3bef8c6253\",\"employeeCode\":\"ILEMP0004\",\"name\":\"Amit Rajput\",\"emailId\":\"amit.rajput@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CWZ\",\"branch\":\"GHAZIABAD SALES\",\"siteCode\":\"Noida Factory\",\"designation\":\"Manager\",\"department\":\"Manufacturing Unit\",\"divCode\":null,\"role\":\"Super Admin\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T17:55:51.538812\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-14T02:21:13.5573\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T17:55:51.538951\"},{\"userId\":\"5eec5ee2-16fb-41e1-b7f1-22f9ef028d47\",\"employeeCode\":\"IL190279\",\"name\":\"ASHER IQBAL\",\"emailId\":\"asher.iqbal@lge.com\",\"contactNumber\":\"8393881006\",\"auCode\":\"LUC\",\"branch\":\"VARANSAI\",\"siteCode\":\"Corporate\",\"designation\":\"G.M.\",\"department\":\"Lucknow Regional Office\",\"divCode\":\"LUC\",\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:04:49.684524\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:49:17.112667\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:04:49.68467\"},{\"userId\":\"a1b369ec-4544-43b9-ac6f-0de29efc941b\",\"employeeCode\":\"IL278954\",\"name\":\"KOLLANGUDA VENKATA GOKUL\",\"emailId\":\"venkata.gokul@lge.com\",\"contactNumber\":\"9866011102\",\"auCode\":\"CHE\",\"branch\":\"CHENNAI\",\"siteCode\":\"Corporate\",\"designation\":\"D.G.M.\",\"department\":\"Chennai Regional Office\",\"divCode\":\"CHE\",\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:03:10.282359\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:49:59.700075\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:03:10.282516\"},{\"userId\":\"dc01b60e-8373-4173-86ee-004856afacd1\",\"employeeCode\":\"IL198145\",\"name\":\"K H MOHAMED ASHIQ\",\"emailId\":\"kh.mohamedashiq@lge.com\",\"contactNumber\":\"8939768440\",\"auCode\":\"CHE\",\"branch\":\"CHENNAI\",\"siteCode\":\"Corporate\",\"designation\":\"D.G.M.\",\"department\":\"Chennai Retail Operation\",\"divCode\":\"CHE\",\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:04:08.43929\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:47:33.150177\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:04:08.439434\"},{\"userId\":\"063c7f0f-bc55-40de-afbb-8e10bcc83ffd\",\"employeeCode\":\"IL202087\",\"name\":\"SUNNY JAGDISH JAGAD\",\"emailId\":\"sunny.jagad@lge.com\",\"contactNumber\":\"8657879848\",\"auCode\":\"MUM\",\"branch\":\"MUMBAI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Dy.Manager\",\"department\":\"Mumbai Sales - HS/MS\",\"divCode\":\"MUM\",\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:03:53.205401\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:36:25.609355\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:03:53.205549\"},{\"userId\":\"3116bf51-0319-41bf-b23b-14f1dec25a3b\",\"employeeCode\":\"IL202003\",\"name\":\"SANJAY PRASAD PAINULY\",\"emailId\":\"sanjay.painuly@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"MUM\",\"branch\":\"PUNE FACTORY\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Mumbai Sales - HE/HA\",\"divCode\":null,\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:53:34.308363\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:46:51.447376\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:53:34.308606\"},{\"userId\":\"5e31660a-5f84-4c2f-8990-0e74879ea200\",\"employeeCode\":\"IL194983\",\"name\":\"MOHAMED YOOSUF SAIT\",\"emailId\":\"yoosuf.sait@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHE\",\"branch\":\"CHENNAI SALES DISTRIBUTION\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chennai Retail Operation\",\"divCode\":null,\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:54:28.058229\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:03:35.467271\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:54:28.058426\"},{\"userId\":\"24e8103b-ad1e-4da7-a462-a13a87014580\",\"employeeCode\":\"IL201888\",\"name\":\"PALLAV MAHAJAN\",\"emailId\":\"pallav.mahajan@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"AAZ\",\"branch\":\"Corporate Office\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Sales Program\",\"divCode\":null,\"role\":\"Corp-Admin\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T18:17:30.206923\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T21:59:06.557119\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T18:17:30.207064\"},{\"userId\":\"c05697e0-58ba-4093-8b31-0bad518692a8\",\"employeeCode\":\"IL199443\",\"name\":\"VARUN KUMAR\",\"emailId\":\"varun.kumar@lge.com\",\"contactNumber\":\"7838127987\",\"auCode\":\"DEL\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"A.G.M.\",\"department\":\"Delhi Sales - HS/MS\",\"divCode\":\"DEL\",\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:03:38.375053\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:30:33.52656\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:03:38.37522\"},{\"userId\":\"55006b84-5adc-41aa-a2f5-167ec3eb426a\",\"employeeCode\":\"IL200054\",\"name\":\"SANJEEV ROHILLA\",\"emailId\":\"sanjeev.rohilla@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHA\",\"branch\":\"CHANDIGARH SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chandigarh Sales - HE/HA\",\"divCode\":null,\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T16:25:10.36102\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:48:59.163047\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T16:25:10.361166\"},{\"userId\":\"cac67533-69ce-4475-8551-2827d5a0fadc\",\"employeeCode\":\"IL202198\",\"name\":\"PRASENJIT CHAKRABORTY\",\"emailId\":\"prasen.chakraborty@lge.com\",\"contactNumber\":\"9876543210\",\"auCode\":\"BHU\",\"branch\":\"BHUBNESHWAR\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Bhubneshwar Accounts\",\"divCode\":null,\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:59:23.645278\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-12-04T10:30:05.133571\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:59:23.645477\"},{\"userId\":\"47fab1e8-0883-4cd7-9fe7-eacade7e9473\",\"employeeCode\":\"IL195273\",\"name\":\"ABHINAV PALIWAL\",\"emailId\":\"abhinav.paliwal@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"MUM\",\"branch\":\"PUNE FACTORY\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Mumbai - Sales Modern Trade 2\",\"divCode\":null,\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:01:17.656098\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:02:15.364957\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T10:01:17.656311\"},{\"userId\":\"ef7bc270-625c-4736-955c-3d7827c83bcd\",\"employeeCode\":\"IL199996\",\"name\":\"MANISH GARG\",\"emailId\":\"manish.garg@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHA\",\"branch\":\"CHANDIGARH SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chandigarh Accounts\",\"divCode\":null,\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:57:17.005999\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:12:59.559199\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:57:17.006217\"},{\"userId\":\"85430c8e-986e-4c97-8f12-909d301a72f7\",\"employeeCode\":\"IL199570\",\"name\":\"SOUBHAGYA RANJAN BARICK\",\"emailId\":\"soubhagya.barick@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"MUM\",\"branch\":\"PUNE FACTORY\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Mumbai Accounts\",\"divCode\":null,\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T17:57:19.491005\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:10:02.713887\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T17:57:19.49115\"},{\"userId\":\"8efe2dc6-7451-42b1-877d-2a656b127603\",\"employeeCode\":\"IL199876\",\"name\":\"KARTHIK RAMANKUTTY\",\"emailId\":\"karthik.ramankutty@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHE\",\"branch\":\"CHENNAI SALES DISTRIBUTION\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chennai Retail Operation - KAM\",\"divCode\":null,\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T18:05:05.103262\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:47:43.869117\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T18:05:05.103398\"},{\"userId\":\"347c0c55-40cd-4434-88e3-082ae469f4b2\",\"employeeCode\":\"IL199402\",\"name\":\"SUMEET DHAWAN\",\"emailId\":\"sumeet.dhawan@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHA\",\"branch\":\"CHANDIGARH SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chandigarh Sales\",\"divCode\":null,\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:57:03.196016\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:07:06.706308\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:57:03.19623\"},{\"userId\":\"c2c3e1d4-6f15-47a7-bdae-45c116d5e5af\",\"employeeCode\":\"IL200572\",\"name\":\"LIBIN MATHEW\",\"emailId\":\"libin.mathew@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"CHD\",\"branch\":\"CHENNAI SALES DISTRIBUTION\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Chennai Accounts - Distribution Operation\",\"divCode\":null,\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:01:29.481594\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:11:49.473289\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T10:01:29.481789\"},{\"userId\":\"4ed234bf-3eb4-4dab-9559-e9d292ad9fcd\",\"employeeCode\":\"IL271007\",\"name\":\"VIKRAM KUMAR SHARMA\",\"emailId\":\"vikram.sharma@lge.com\",\"contactNumber\":\"9819711518\",\"auCode\":\"MUM\",\"branch\":\"MUMBAI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Mumbai Accounts\",\"divCode\":\"MUM\",\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:04:21.927105\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:42:00.277961\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:04:21.927251\"},{\"userId\":\"334b4638-629a-4017-b418-475ed528c57f\",\"employeeCode\":\"IL201988\",\"name\":\"MANOJ KUMAR\",\"emailId\":\"manoj9.kumar@lge.com\",\"contactNumber\":\"9585259633\",\"auCode\":\"DEN\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Delhi North Accounts\",\"divCode\":\"DEN\",\"role\":\"BAM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:04:35.402212\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:41:32.382638\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:04:35.402347\"},{\"userId\":\"4abd29fe-acab-4c21-bf15-b1f9cddeb698\",\"employeeCode\":\"IL200964\",\"name\":\"JAYAPRAKASH CHOUDHURY\",\"emailId\":\"j.choudhury@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"BHU\",\"branch\":\"HUBLI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Bhubneshwar Sales - HE/HA\",\"divCode\":null,\"role\":\"AM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:57:41.750988\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T22:51:11.038497\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:57:41.751189\"},{\"userId\":\"c9f0e968-745b-441e-88f9-c40d613155c6\",\"employeeCode\":\"IL197416\",\"name\":\"PRITAM MUKESH\",\"emailId\":\"pritam.mukesh@lge.com\",\"contactNumber\":\"9876543210\",\"auCode\":\"CAL\",\"branch\":\"CALCUTTA\",\"siteCode\":\"Corporate\",\"designation\":\"A.G.M.\",\"department\":\"Calcutta Sales\",\"divCode\":null,\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T09:59:41.299817\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-12-04T10:21:52.535859\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T09:59:41.300105\"},{\"userId\":\"55f67c85-985c-461d-89cf-79a2372766d1\",\"employeeCode\":\"IL193974\",\"name\":\"AMIT YADAV\",\"emailId\":\"amit.yadav@lge.com\",\"contactNumber\":\"9899604702\",\"auCode\":\"MUM\",\"branch\":\"PUNE FACTORY\",\"siteCode\":\"Corporate\",\"designation\":\"Manager\",\"department\":\"Mumbai Regional Office\",\"divCode\":null,\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T16:16:31.079686\",\"createdBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"creationDate\":\"2024-10-02T21:55:05.952883\",\"lastUpdatedBy\":\"7ba2e179-5a2d-48cd-9948-4e750d0aa807\",\"lastUpdateDate\":\"2026-06-11T16:16:31.079832\"},{\"userId\":\"e41b6864-ebda-473a-a109-f568c3ff3077\",\"employeeCode\":\"IL160252\",\"name\":\"ASHOK DHAR\",\"emailId\":\"ashok.dhar@lge.com\",\"contactNumber\":\"9953555305\",\"auCode\":\"DEL\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"Senior G.M.\",\"department\":\"Delhi Regional Office\",\"divCode\":\"DEL\",\"role\":\"RBH\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:03:26.236122\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:48:17.725617\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:03:26.236282\"},{\"userId\":\"1d1d1daf-1460-4980-b5b2-1a2f6793b6a6\",\"employeeCode\":\"IL198703\",\"name\":\"DEVESH SHARMA\",\"emailId\":\"devesh.sharma@lge.com\",\"contactNumber\":\"9873330264\",\"auCode\":\"DEN\",\"branch\":\"DELHI SALES\",\"siteCode\":\"Corporate\",\"designation\":\"D.G.M.\",\"department\":\"Delhi North Sales Distribution\",\"divCode\":\"DEN\",\"role\":\"BM\",\"status\":\"Active\",\"isLocked\":\"N\",\"lockedDate\":null,\"lastLogin\":\"2026-06-11T10:02:30.347798\",\"createdBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"creationDate\":\"2026-05-27T15:45:01.333155\",\"lastUpdatedBy\":\"1bd7f2fb-6353-4df9-b980-c29b7f35fed6\",\"lastUpdateDate\":\"2026-06-11T10:02:30.348006\"}],\"messageStatus\":null}";
                    sb.Append("Data - " + responseData);
                    Helpers.LogEvent("getNewDisplayUsers", "DisplayController.cs", sb.ToString(), System.Diagnostics.EventLogEntryType.Information);
                    //Console.WriteLine("Response from API: " + responseData); 
                    var jsonRes = JsonConvert.DeserializeObject<JObject>(responseData);
                    var table = jsonRes["data"];
                    int length = jsonRes["data"].Count();
                    for (int i = 0; i < length; i++)
                    {
                        getUsersDetails userDetails = table[i].ToObject<getUsersDetails>();
                        _repo.saveUserListFromUMS(userDetails, out string status, out string status_dtl);
                    }
                   
                }
                catch (HttpRequestException e)
                {
                    sb.Append(e.Message + "Stack - " + e.StackTrace);
                    Helpers.LogEvent("getNewDisplayUsers", "DisplayController.cs", sb.ToString(), System.Diagnostics.EventLogEntryType.Information);

                    Console.WriteLine("Error while syncing users: " + e.Message);
                }
            }
        }  
        // This Function Return NON EOL Model based on Product Id and Size.
        [HttpGet]
        public HttpResponseMessage GetNonEOLModelListBySize(int GTMCode,int ProductId, string Size)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetNonEOLModelListBySize(GTMCode,ProductId, Size);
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

        // This Function Return Branch GMT Code by Bill TO Code.
        [HttpGet]
        public HttpResponseMessage GetApprovedGMTCodeByBillToCode(string BillToCode)
        {
            DataTable dt = new DataTable();
            try
            {
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetApprovedGMTCodeByBillToCode(BillToCode, _userId);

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

        // This Function Return Model LIst.
        [HttpGet]
        public HttpResponseMessage GetApprovedSizeList(string ProductId)
        {
            DataTable dt = new DataTable();
            try
            {
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetApprovedSizeList(ProductId, _userId);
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

        // This Function Return Model LIst.
        [HttpGet]
        public HttpResponseMessage getDisplayBillingUnit()
        {
            DataTable dt = new DataTable();
            try
            {                
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.getDisplayBillingUnit();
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

       

    }
}
