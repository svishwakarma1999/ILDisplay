using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;
using Oracle.ManagedDataAccess.Client;

namespace DisplayTrackingSystem.Services
{
  public class LookupMasterServices : DALBase
  {
    Connection con = new Connection();

    public DataTable Button_Display(string userId, long recid, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_user", userId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("P_FIND_RECID", recid);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        param[3] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.BUTTON_DISPLAY_ON_WEBPAGE_PROC", param);
        status = Convert.ToString(param[3].Value);
        status_dtl = Convert.ToString(param[4].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }
    public DataTable lookupheaderList(string userId, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();

        OracleParameter[] param = new OracleParameter[4];
        param[0] = new OracleParameter("p_user", userId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;
        param[2] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[2].Direction = ParameterDirection.Output;
        param[3] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[3].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.LOOKUPNAME_DD_PROC", param);
        status = Convert.ToString(param[2].Value);
        status_dtl = Convert.ToString(param[3].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable Bindgridview(string userId, long lookupid, out string status, out string status_dtl, string show_all = "N")
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[6];
        param[0] = new OracleParameter("p_user", userId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_lookup_headers_recid", lookupid);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_show_all", show_all);
        param[2].Direction = ParameterDirection.Input;

        param[3] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status", OracleDbType.Varchar2, 11);
        param[4].Direction = ParameterDirection.Output;
        param[5] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[5].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.lookup_grid_proc", param);
        status = Convert.ToString(param[4].Value);
        status_dtl = Convert.ToString(param[5].Value);
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

    public DataTable lookup_excel(string userId, long lookupid, out string status, out string status_dtl, string show_all = "N")
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[6];
        param[0] = new OracleParameter("p_user", userId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("P_lookup_headers_recid", lookupid);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_show_all", show_all);
        param[2].Direction = ParameterDirection.Input;

        param[3] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status", OracleDbType.Varchar2, 11);
        param[4].Direction = ParameterDirection.Output;
        param[5] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[5].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.lookup_excel_proc", param);
        status = Convert.ToString(param[4].Value);
        status_dtl = Convert.ToString(param[5].Value);
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

    public DataTable SaveLookupheader(LookUpMaster obj, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();

        OracleParameter[] param = new OracleParameter[7];
        param[0] = new OracleParameter("p_user", obj.USER);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_lookup_name", obj.LOOKUP_NAME);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_lookup_descripton", obj.LOOKUP_DESCRIPTION);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_USE_FLAG", obj.USE_FLAG);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        param[5] = new OracleParameter("p_status", OracleDbType.Varchar2, 600);
        param[5].Direction = ParameterDirection.Output;
        param[6] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[6].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.LOOKUPNAME_INSERT_PROC", param);
        status = Convert.ToString(param[5].Value);
        status_dtl = Convert.ToString(param[6].Value);

        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

    public DataTable SaveLookupDetail(LookUpMaster o, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[8];
        param[0] = new OracleParameter("p_USER", o.USER);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_LOOKUP_HEADERS_RECID", o.LOOKUP_HEADERS_RECID);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_LOOKUP_VALUE", o.LOOKUP_VALUE);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_LOOKUP_DESCRIPTION", o.LOOKUP_DESCRIPTION);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_USE_FLAG", o.USE_FLAG);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[5].Direction = ParameterDirection.Output;
        param[6] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[6].Direction = ParameterDirection.Output;
        param[7] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[7].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.LOOKUPVALUE_INSERT_PROC", param);
        status = Convert.ToString(param[6].Value);
        status_dtl = Convert.ToString(param[7].Value);
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }
    public DataTable Toggle_Use_Flag(LookUpMaster o, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_user", o.USER);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_LOOKUP_DETAILS_RECID", o.LOOKUP_DETAILS_RECID);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        param[3] = new OracleParameter("p_status", OracleDbType.Varchar2, 11);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.LOOKUPVALUE_TOGGLE_FLAG_PROC", param);
        status = Convert.ToString(param[3].Value);
        status_dtl = Convert.ToString(param[4].Value);
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

    public DataTable GetlookupByName(string userId, string lookupName, out string status, out string status_dtl)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_user", userId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_lookup_name", lookupName);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        param[3] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_FND_LOOKUP_PKG.LOOKUPVALUE_BYNAME_PROC", param);
        status = Convert.ToString(param[3].Value);
        status_dtl = Convert.ToString(param[4].Value);
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

  }
}

