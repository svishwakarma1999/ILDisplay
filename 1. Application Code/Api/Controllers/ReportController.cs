using DisplayTrackingSystem.Common;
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

namespace DisplayTrackingSystem.Controllers
{
    // Allow CORS for all origins. (Caution!)
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
  [Authorize]
  public class ReportController : ApiController
    {
        private ReportService _repo = null;
        public ReportController()
        {
            _repo = new ReportService();
        }


        #region  Reports

        [HttpPost]
        public HttpResponseMessage GetDisplayManagementReport(Disp_Management_Model obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                
                dt = _repo.GetDisplayManagementReport(obj.REGION,obj.BRANCH,obj.CHANNEL,obj.VIEWTYPE,obj.EOLTYPE,obj.CUSTOMER,obj.PRODUCT,obj.SUBCATEGORY,obj.MODEL, _userId);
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

        [HttpPost]
        public HttpResponseMessage GetSubDealerDisplayTrackingReport(SubDealerDisplayTrackingReportModel obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
                dt = _repo.GetSubDealerDisplayTrackingReport(obj.BranchId, obj.Channel, obj.Distributor, obj.Product, obj.StartDate, obj.EndDate, _userId);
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


    [HttpPost]
    public HttpResponseMessage GetRetailPolicyMasterReport(RetailPolicyMasterModel obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetRetailPolicyMasterReport(obj.BranchId, obj.Product, obj.Status, obj.StartDate, obj.EndDate);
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

    [HttpPost]
    public HttpResponseMessage GetSellInSellOutReport(RetailPolicyMasterModel obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetSellInSellOutReport(obj.BranchId, obj.Product, obj.StartDate, obj.EndDate);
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

    [HttpPost]
    public HttpResponseMessage GetSellInSellOutInvoiceReport(RetailPolicyMasterModel obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetSellInSellOutInvoiceReport(obj.BranchId, obj.Product, obj.StartDate, obj.EndDate);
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

    [HttpPost]
    public HttpResponseMessage GetDDRReport(RetailPolicyMasterModel obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetDDRReport(obj.BranchId, obj.Product, obj.StartDate, obj.EndDate);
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

        [HttpPost]
        public HttpResponseMessage DisplayTrackingReport(DisplayTrackingModel obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DisplayTrackingReport(obj.FromDate, obj.ToDate);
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

        [HttpPost]
        public HttpResponseMessage LockDisplayTrackingReport(DisplayTrackingModel obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.LockDisplayTrackingReport(obj.Year, obj.Month);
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

        [HttpPost]
        public HttpResponseMessage uploadDisplayTrackingExcelFile(DisplayTrackingModel obj)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DisplayTrackingReporteXCEL(obj.FromDate, obj.ToDate);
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




    }
}
