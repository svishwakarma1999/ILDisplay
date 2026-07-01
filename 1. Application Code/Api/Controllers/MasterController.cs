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
  public class MasterController : ApiController
  {
    private MasterServices _repo = null;
    public MasterController()
    {
      // MasterServices = _repo;
      _repo = new MasterServices();
    }
    [HttpPost]
    public IHttpActionResult CreateMasterCategory(Master master)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateMasterCategory(master, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = status_dtl, data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  Category." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllCategoryList(Master master)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllCategoryList(master, out status, out status_dtl);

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
    public HttpResponseMessage GetCategoryDropList(Master master)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllCategoryDrop(master, out status, out status_dtl);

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
    public HttpResponseMessage UpdateCategory(Master master)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateCategory(master, out status, out status_dtl);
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
    public IHttpActionResult CreateSubCategory(SubCategory subCategory)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateSubCategory(subCategory, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = " Created SubCategory successfully.", data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  SubCategory." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllSubCategoryList(SubCategory subCategory)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllSubCategoryList(subCategory, out status, out status_dtl);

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
    public HttpResponseMessage UpdateSubCategory(SubCategory subCategory)
    {
      DataTable dt = new DataTable();
      try
      {
        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateSubCategory(subCategory, out status, out status_dtl);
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
    public IHttpActionResult CreateModel(Model model)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateModel(model, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = status_dtl, data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  Model." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllModelList(Model model)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllModelList(model, out status, out status_dtl);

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
    public HttpResponseMessage UpdateModelList(Model model)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateModel(model, out status, out status_dtl);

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
    public HttpResponseMessage GetAllRegionList(Region region)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllRegionList(region, out status, out status_dtl);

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
    public HttpResponseMessage GetAllZoneList(Zone zone)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllZoneList(zone, out status, out status_dtl);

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
    public IHttpActionResult CreateBranch(Branch branch)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateBranch(branch, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = " Branch Created successfully.", data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  Branch." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllBranchList(Branch branch)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllBreanchList(branch, out status, out status_dtl);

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
    public HttpResponseMessage UpdateBranchList(Branch branch)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateBranch(branch, out status, out status_dtl);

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
    public IHttpActionResult CreateChanel(Channel channel)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateChannel(channel, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = " Channel Created successfully.", data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  Channel." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllChannel(Channel channel)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllChannelList(channel, out status, out status_dtl);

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
    public HttpResponseMessage UpdateChannel(Channel channel)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.Updatechannel(channel, out status, out status_dtl);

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
    public IHttpActionResult CreateGrade(Grade grade)
    {
      try
      {

        string status;
        string status_dtl;
        DataTable dt = _repo.CreateGrade(grade, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = " Channel Created successfully.", data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Failed to  Channel." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }
    [HttpPost]
    public HttpResponseMessage GetAllGrade(Grade grade)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllGradelList(grade, out status, out status_dtl);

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
    public HttpResponseMessage UpdateGrade(Grade grade)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateGrade(grade, out status, out status_dtl);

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
    public HttpResponseMessage GetAllRole(LookUpRole lookUpRole)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllRoleList(lookUpRole, out status, out status_dtl);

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
    public IHttpActionResult CreateUser(User user)
    {
      try
      {

        string status;
        string status_dtl;

        DataTable dt = _repo.CreateUser(user, out status, out status_dtl);

        if (dt != null && dt.Rows.Count > 0)
        {
          return Ok(new { success = true, message = " User Created successfully.", data = dt });
        }
        else
        {
          return Ok(new { success = false, message = "Pleae Check Email or Branch already exists." });
        }
      }
      catch (Exception ex)
      {
        return BadRequest("An error occurred: " + ex.Message);
      }
    }

    [HttpPost]
    public HttpResponseMessage GetAllUser(User user)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllUserList(user, out status, out status_dtl);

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
    public HttpResponseMessage GetUserBranch(User user)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetAllBranchUserList(user, out status, out status_dtl);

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
    public HttpResponseMessage UpdateUser(User user)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.UpdateUser(user, out status, out status_dtl);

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
    public HttpResponseMessage GetChannelDropdowan(Channel channel)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetChannelDropdowan(channel, out status, out status_dtl);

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
    public HttpResponseMessage GetGradeDropdowan(Grade grade)
    {
      DataTable dt = new DataTable();
      try
      {

        string status = string.Empty;
        string status_dtl = string.Empty;
        dt = _repo.GetGradeDropdowan(grade, out status, out status_dtl);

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





