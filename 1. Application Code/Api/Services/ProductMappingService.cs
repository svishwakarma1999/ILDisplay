using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;

namespace DisplayTrackingSystem.Services
{
    public class ProductMappingService : DALBase
    {
        int j = 0;
        int i = 0;
        Connection con = new Connection();
        DataTable dt;




    #region ProductMapping

    public DataTable ProductMapping_Save(ProductMappingModel o, out string status, out string status_dtl)
    {
      j = 13;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[13];

        param[0] = new OracleParameter("p_id", o.Id);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_bill_to_code", o.BILL_TO_CODE);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_bill_to_name", o.BILL_TO_Name);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_channel_name", o.Channel_Name);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_branch", o.Branch);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_am_name", o.AMName);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_product", o.Product);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_apply_date", o.Apply_Date);
        param[7].Direction = ParameterDirection.Input;
        param[8] = new OracleParameter("p_end_date", o.EndDate);
        param[8].Direction = ParameterDirection.Input;
        param[9] = new OracleParameter("p_create_by", o.Create_By);
        param[9].Direction = ParameterDirection.Input;

        param[10] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[10].Direction = ParameterDirection.Output;
        param[11] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[11].Direction = ParameterDirection.Output;
        param[12] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[12].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.SAVE_PRODUCT_MAPPING_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public DataTable GetProductMappingList(string Branch, string AM, string Channel)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("p_branch", Branch);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_am", AM);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_channel", Channel);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[3].Direction = ParameterDirection.Output;                
                dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.Get_PRODUCT_MAPPING_Proc", param);                
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetProductMappingExcel(string Branch, string AM, string Channel)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("p_branch", Branch);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_am", AM);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_channel", Channel);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[3].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.Get_PRODUCT_MAPPING_Excel_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetProductMappingById(int Id)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_Id", Id);
                param[0].Direction = ParameterDirection.Input;                
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.PRODUCT_MAPPING_ById_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUserListByBranchId(int BranchId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_BranchId", BranchId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.AMUsers_By_Branch_Id_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable DeleteProductMapping(int Id, out string status, out string status_dtl)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("p_Id", Id);
                param[0].Direction = ParameterDirection.Input;                
                param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                param[2] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[2].Direction = ParameterDirection.Output;
                param[3] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[3].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.Delete_Product_Mapping_proc", param);
                status = Convert.ToString(param[2].Value);
                status_dtl = Convert.ToString(param[3].Value);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    public DataTable GetLatestRecordByAMAndBranch(string Branch, string AM)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_am", AM);
        param[1].Direction = ParameterDirection.Input;        
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_PRODUCT_MAPPING_PKG.Get_LatestRecord_BY_Filter_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    #endregion


  }
}
