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
  public class DisplayPolicyController : ApiController
    {
        private DisplayService _repo = null;
        public DisplayPolicyController()
        {
            _repo = new DisplayService();
        }

        #region DisplayPolicy

        //this Function Save Display Policy
        [HttpPost]
        public HttpResponseMessage SaveDisplayPolicyMst(DisplayPolicyModel o)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;

        long _userId = Convert.ToInt64(ClaimsHelper.GetUserId(User));
        o.Create_By = Convert.ToString(_userId);


                if (o.BILL_TO_CODE == null || o.BILL_TO_CODE == "")
                {
                    DataTable dta = _repo.GetBillToCodeList(o.BRANCH, _userId);
                    if (dta.Rows.Count > 0)
                    {
                        for (int i = 0; i < dta.Rows.Count; i++)
                        {
                            o.BILL_TO_CODE = Convert.ToString(dta.Rows[i]["Bill_To_Code"]);
                            dt = _repo.Display_Policy_Mst_Save(o, out status, out status_dtl);
                        }
                    }
                        
                }
                else
                {
                    dt = _repo.Display_Policy_Mst_Save(o, out status, out status_dtl);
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

        //this Function Return Display Policy by Filter
        [HttpGet]
        public HttpResponseMessage GetDisplayPolicyByFilter(string Product, string Branch, string Channel, string BranchType, string Grade, string Model, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                dt = _repo.GetDisplayPolicyRequest(Product, Branch, Channel, BranchType, Grade, Model, FromDate, ToDate);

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
        //this Function Return Display Policy by Excel
        [HttpGet]
        public HttpResponseMessage GetDisplayPolicyExcel(string Product, string Branch, string Channel, string BranchType, string Grade, string Model, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                dt = _repo.GetDisplayPolicyExcelRequest(Product, Branch, Channel, BranchType, Grade, Model, FromDate, ToDate);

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

        //this Function Return Display Policy Detail by id
        [HttpGet]
        public HttpResponseMessage GetDisplayPolicyById(int PolicyId)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                dt = _repo.GetDisplayPolicyById(PolicyId);
                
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

        //this Function Delete Display Policy
        [HttpGet]
        public HttpResponseMessage DeleteDisplayPolicyMst(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.DeleteDisplayPolicyMst(Id, out status, out status_dtl);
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
