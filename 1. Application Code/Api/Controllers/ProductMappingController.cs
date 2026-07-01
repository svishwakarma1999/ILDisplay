using DisplayTrackingSystem.Common;
using DisplayTrackingSystem.Models;
using DisplayTrackingSystem.Services;
using PASystem.API.Filter;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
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
  public class ProductMappingController : ApiController
    {
        private ProductMappingService _repo = null;
        public ProductMappingController()
        {
            _repo = new ProductMappingService();
        }





        #region ProductMapping

        //this Function Save Product Mapping
        [HttpPost]
        public HttpResponseMessage SaveproductMapping(ProductMappingModel o)
        {
            DataTable dt = new DataTable();
            try
            {
        string status = string.Empty;
        string status_dtl = string.Empty;
        string[] billtocorde = o.BILL_TO_CODE.Split(',');

        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        o.Create_By = Convert.ToString(_userId);
        for (int i = 0; i < billtocorde.Length; i++)
        {
          o.BILL_TO_CODE = billtocorde[i].ToString();
          dt = _repo.ProductMapping_Save(o, out status, out status_dtl);
        }                        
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

        //this Function Return Product Mapping List  by Filter
        [HttpGet]
        public HttpResponseMessage GetProductMappinglist(string Branch, string AM, string Channel)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetProductMappingList(Branch, AM, Channel);                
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

        //this Function Return Product Mapping Excel List by Filter
        [HttpGet]
        public HttpResponseMessage GetProductMappingExcel(string Branch, string AM, string Channel)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetProductMappingExcel(Branch, AM, Channel);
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

        //this Function Return Latest Record By Area Manager
        [HttpGet]
    public HttpResponseMessage GetLatestRecordByAMAndBranch(string Branch, string AM)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetLatestRecordByAMAndBranch(Branch, AM);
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
        //this Function Return Product Mapping Detail by Id
        [HttpGet]
        public HttpResponseMessage GetProductMappingById(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetProductMappingById(Id);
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

        //this Function Return User List by Branch Id
        [HttpGet]
        public HttpResponseMessage GetUserListByBranchId(int BranchId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetUserListByBranchId(BranchId);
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

        //this Function Delete Product mapping
        [HttpGet]
        public HttpResponseMessage DeleteProductMapping(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DeleteProductMapping(Id, out status, out status_dtl);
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


    }
}
