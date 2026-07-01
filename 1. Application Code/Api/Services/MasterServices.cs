using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Http;
using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;
using Oracle.ManagedDataAccess.Client;

namespace DisplayTrackingSystem.Services
{
  public class MasterServices : DALBase
  {
    int j = 0;
    int i = 0;
    Connection con = new Connection();
    public DataTable CreateMasterCategory(Master master, out string status, out string status_dtl)
    {
      i = 0;
      j = 7;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Category_name", master.Category_name);
        param[i++].Direction = ParameterDirection.Input;
        //param[i] = new OracleParameter("p_Cat_Code", master.Cat_Code);
        //param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Description", master.Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", master.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", master.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_DIS_CAT_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetAllCategoryList(Master master, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_ID", master.ID);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", master.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_CAT_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }

    }

    public DataTable GetAllCategoryDrop(Master master, out string status, out string status_dtl)
    {
      i = 0;
      j = 3;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_CAT_DROP_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
                
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable UpdateCategory(Master master, out string status, out string status_dtl)
    {
      i = 0;
      j = 8;

      try
      {

        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_ID", master.ID);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Category_name", master.Category_name);
        param[i++].Direction = ParameterDirection.Input;
        //param[i] = new OracleParameter("p_Cat_Code", master.Cat_Code);
        //param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Description", master.Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", master.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", master.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_DIS_CAT_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable CreateSubCategory(SubCategory subCategory, out string status, out string status_dtl)
    {
      i = 0;
      j = 9;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Category_name", subCategory.Category_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCat_Code", subCategory.SubCat_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCat_Description", subCategory.SubCat_Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", subCategory.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", subCategory.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCategory_name", subCategory.SubCategory_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_DIS_SUBCAT_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllSubCategoryList(SubCategory subCategory, out string status, out string status_dtl)
    {
      i = 0;
      j = 4;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_category_Code", subCategory.category_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_SUBCAT_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }

    }
    public DataTable UpdateSubCategory(SubCategory subCategory, out string status, out string status_dtl)
    {
      i = 0;
      j = 10;

      try
      {

        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Sub_Recid", subCategory.Sub_Recid);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Category_name", subCategory.Category_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCat_Code", subCategory.SubCat_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCat_Description", subCategory.SubCat_Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", subCategory.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", subCategory.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_SubCategory_name", subCategory.SubCategory_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_SUB_CAT_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable CreateModel(Model model, out string status, out string status_dtl)
    {
      i = 0;
      j = 8;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Model_Name", model.Model_Name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Size_Capacity", model.Size_Capacity);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Product_Code", model.Product_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Createdby", model.Createdby);
        param[i++].Direction = ParameterDirection.Input;
        //param[i] = new OracleParameter("p_SubCat_Name", model.SubCat_Name);
        //param[i++].Direction = ParameterDirection.Input;
        //param[i] = new OracleParameter("p_Cat_Name", model.Cat_Name);
        // param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", model.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_DIS_MOD_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllModelList(Model model, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Product_Code", model.Product_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", model.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_MOD_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable UpdateModel(Model model, out string status, out string status_dtl)
    {
      i = 0;
      j = 9;

      try
      {

        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Model_Code", model.Model_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Model_Name", model.Model_Name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Size_Capacity", model.Size_Capacity);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Product_Code", model.Product_Code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", model.Updated_By);
        param[i++].Direction = ParameterDirection.Input;

        param[i] = new OracleParameter("p_Use_Flag", model.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_MOD_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllRegionList(Region region, out string status, out string status_dtl)
    {
      i = 0;
      j = 4;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Zone_id", region.Zone_id);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_REG_DROP_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllZoneList(Zone zone, out string status, out string status_dtl)
    {
      i = 0;
      j = 3;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];

        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_ZONE_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable CreateBranch(Branch branch, out string status, out string status_dtl)
    {
      i = 0;
      j = 9;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Branchcode", branch.Branchcode);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Branch_name", branch.Branch_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_RegionId", branch.RegionId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_ZoneId", branch.ZoneId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", branch.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", branch.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_DIS_BRANCH_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllBreanchList(Branch branch, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_BranchId", branch.BranchId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", branch.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_BRANCH_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable UpdateBranch(Branch branch, out string status, out string status_dtl)
    {
      i = 0;
      j = 10;

      try
      {

        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_BranchId", branch.BranchId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Branchcode", branch.Branchcode);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Branch_name", branch.Branch_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_RegionId", branch.RegionId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_ZoneId", branch.ZoneId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", branch.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", branch.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_BRANCH_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable CreateChannel(Channel channel, out string status, out string status_dtl)
    {
      i = 0;
      j = 7;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Channel_code", channel.Channel_code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Channel_name", channel.Channel_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", channel.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", channel.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_DIS_CHANNEL_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllChannelList(Channel channel, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_ChannelId", channel.ChannelId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", channel.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_CHANNEL_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable Updatechannel(Channel channel, out string status, out string status_dtl)
    {
      i = 0;
      j = 8;

      try
      {

        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_ChannelId", channel.ChannelId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Channel_code", channel.Channel_code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Channel_name", channel.Channel_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", channel.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", channel.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_CHANNEL_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable CreateGrade(Grade grade, out string status, out string status_dtl)
    {
      i = 0;
      j = 7;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Grade_code", grade.Grade_code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Grade_name", grade.Grade_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", grade.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", grade.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_GRADE_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllGradelList(Grade grade, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_GradeId", grade.GradeId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", grade.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_GRADE_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }


    }
    public DataTable UpdateGrade(Grade grade, out string status, out string status_dtl)
    {
      i = 0;
      j = 8;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_GradeId", grade.GradeId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Grade_code", grade.Grade_code);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Grade_name", grade.Grade_name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", grade.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", grade.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UP_GRADE_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllRoleList(LookUpRole lookUpRole, out string status, out string status_dtl)
    {
      i = 0;
      j = 4;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Role", lookUpRole.Role);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_Role_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }

    }
    public DataTable CreateUser(User user, out string status, out string status_dtl)
    {
      i = 0;
      j = 15;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Name", user.Name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_RolelId", user.RolelId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_EmailId", user.EmailId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_FullName", user.FullName);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Password", user.Password);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_BranchName", user.BranchName);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_MobileNo", user.MobileNo);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Description", user.Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Created_By", user.Created_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", user.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_Zone", user.Zone);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_Region", user.Region);
                param[i++].Direction = ParameterDirection.Input;


                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.CRE_USER_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        if (status_dtl.Equals("success", StringComparison.OrdinalIgnoreCase))
        {

        }
        else
        {

        }


        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllUserList(User user, out string status, out string status_dtl)
    {
      i = 0;
      j = 5;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_BranchName", user.BranchName);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", user.Use_Flag);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_USER_LIST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetAllBranchUserList(User user, out string status, out string status_dtl)
    {
      i = 0;
      j = 4;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_UserId", user.UserId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_Branch_DROP_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable UpdateUser(User user, out string status, out string status_dtl)
    {
      i = 0;
      j = 16;

      try
      {
        OracleParameter[] param = new OracleParameter[j];
        param[i] = new OracleParameter("p_Id", user.Id);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Name", user.Name);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_RolelId", user.RolelId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_EmailId", user.EmailId);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_FullName", user.FullName);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Password", user.Password);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_BranchName", user.BranchName);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_MobileNo", user.MobileNo);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Description", user.Description);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Updated_By", user.Updated_By);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_Use_Flag", user.Use_Flag.ToString());
        param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_Zone", user.Zone);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_Region", user.Region);
                param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;
        DataTable dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.UPDATE_USER_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable GetChannelDropdowan(Channel channel, out string status, out string status_dtl)
    {
      i = 0;
      j = 3;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        //param[i] = new OracleParameter("p_Id", channel.ChannelId);
        //param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_CHANNEL_DROP_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }

    }
    public DataTable GetGradeDropdowan(Grade grade, out string status, out string status_dtl)
    {
      i = 0;
      j = 3;

      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[j];
        //param[i] = new OracleParameter("p_Id", channel.ChannelId);
        //param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 600);
        param[i++].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_GRADE_DROP_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);

        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
  }

}
