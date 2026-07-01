using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using DisplayTrackingSystem.Models;
using DisplayTrackingSystem.Services;

namespace DisplayTrackingSystem.Controllers
{
  public class LookupMasterController:ApiController
  {
    private LookupMasterServices _repo = null;
    public LookupMasterController()
    {
      _repo = new LookupMasterServices();
    }
    [HttpGet]
    public HttpResponseMessage LookupHeaderList(string UserId)
    {
      DataTable dt = new DataTable();
      List<DropdownsList> ddl = new List<DropdownsList>();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.lookupheaderList(UserId, out status, out status_dtl);
        if (status == "SUCCESS" && dt.Rows.Count > 0)
        {
          foreach (DataRow dr in dt.Rows)
            ddl.Add(new DropdownsList()
            {
              DDL_KEY = dr["LOOKUP_HEADERS_RECID"].ToString(),
              DDL_VALUE = dr["LOOKUP_NAME"].ToString()
            });
          return Request.CreateResponse(HttpStatusCode.OK, new { success = true, message = status_dtl, data = ddl });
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

    //Bindgridview(string userId, long lookupid, out string status, out string status_dtl, string show_all = "N")

    [HttpGet]
    public HttpResponseMessage LookUpValueList(string UserId, string lookupid, string show_all = "N")
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        long lid = 0;
        long.TryParse(lookupid, out lid);
        dt = _repo.Bindgridview(UserId, lid, out status, out status_dtl, show_all);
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
    public HttpResponseMessage LookUpNameSave(LookUpMaster obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.SaveLookupheader(obj, out status, out status_dtl);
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

    [HttpPost]
    public HttpResponseMessage LookUpValueSave(LookUpMaster obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.SaveLookupDetail(obj, out status, out status_dtl);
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


    [HttpPost]
    public HttpResponseMessage ToggleValueUseFlag(LookUpMaster obj)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.Toggle_Use_Flag(obj, out status, out status_dtl);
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

    //GetlookupByName

    [HttpGet]
    public HttpResponseMessage GetLookupValueByName(string UserId, string lookupName)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetlookupByName(UserId, lookupName, out status, out status_dtl);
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

