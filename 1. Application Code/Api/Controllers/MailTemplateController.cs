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
  public class MailTemplateController : ApiController
  {
    private MailTemplateServices _repo = null;

    public MailTemplateController()
    {
      _repo = new MailTemplateServices();
    }

    [HttpGet]
    public HttpResponseMessage MailTemplateEvents(string UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;

        dt = _repo.MailTemplateEvents(UserId, out status, out status_dtl);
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
    public HttpResponseMessage MailTemplateSave(MailTemplate o)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.MailTemplateSave(o, out status, out status_dtl);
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

    [HttpGet]
    public HttpResponseMessage MailTemplateList(string UserId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.BindMailTemplateGrid(UserId, out status, out status_dtl);
        if (status == "SUCCESS" && dt.Rows.Count > 0)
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
    public HttpResponseMessage MailTemplateUpdate(MailTemplate o)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.MailTemplateUpdate(o, out status, out status_dtl);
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


    [HttpGet]
    public HttpResponseMessage MailTemplateEdit(string UserId, string MtRecId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        long id = 0;
        long.TryParse(MtRecId, out id);
        dt = _repo.EditMailTemplate(UserId, id, out status, out status_dtl);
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

    [HttpGet]
    public HttpResponseMessage ToggleUseFlag(string UserId, string MtRecId)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        long id = 0;
        long.TryParse(MtRecId, out id);
        dt = _repo.ToggleUseFlag(UserId, id, out status, out status_dtl);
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
  }
}
