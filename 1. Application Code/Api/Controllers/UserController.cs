using DisplayTrackingSystem.Models;
using DisplayTrackingSystem.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PASystem.API.Filter;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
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
{   // Allow CORS for all origins. (Caution!)
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
 // [Authorize]

  public class UserController : ApiController
    {
        private DNetUserRoleService _repo = null;
        UserController()
        {
            _repo = new DNetUserRoleService();
        }


        [HttpGet]
        public HttpResponseMessage UserList(string UserId,string UserRole)
        {
            DataTable dt = new DataTable();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.UsersList(UserId, UserRole, out status, out status_dtl);
               
                if (status == "SUCCESS")
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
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
         [HttpPost]
        public HttpResponseMessage GetUserInfo(UserRole u)
        {
            DataTable dt = new DataTable();
            List<CRFDocMaster> doc = new List<CRFDocMaster>();
            try
            {
                string status = string.Empty;
                string status_dtl = string.Empty;
                dt = _repo.GetUserInfo(u, out status, out status_dtl);
                if (status == "SUCCESS")
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = dt });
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
       

    }
}
