using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;
using System.Data.Entity.Infrastructure;
using System.Reflection;
using System.EnterpriseServices;
using System.Drawing;

namespace DisplayTrackingSystem.Services
{
    public class DisplayService : DALBase
    {
        int j = 0;
        int i = 0;
        Connection con = new Connection();
        DataTable dt;


        #region Commanmetthod



        #endregion

        #region DisplayRequest

        public DataTable DisplayRequest_Save(DisplayRequestModel o,Int64 _userId, out string status, out string status_dtl)
        {
            j = 22;
            i = 0;
            dt = new DataTable();
            try
            {
                OracleParameter[] param = new OracleParameter[22];
                
                param[0] = new OracleParameter("p_id", o.Id);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_header_code", o.HEADER_CODE);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_bill_to_code", o.BILL_TO_CODE);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("p_gtm_code", o.GTM_CODE);
                param[3].Direction = ParameterDirection.Input;
                param[4] = new OracleParameter("p_product_id", o.Product_Id);
                param[4].Direction = ParameterDirection.Input;
                param[5] = new OracleParameter("p_size_capacity", o.Size_Capacity);
                param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_actual_quantity", o.ActualQuantity);
                param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_issued_quantity", o.IssuedQuantity);
                param[7].Direction = ParameterDirection.Input;
                param[8] = new OracleParameter("p_balance_quantity", o.BalanceQuantity);
                param[8].Direction = ParameterDirection.Input;
                param[9] = new OracleParameter("p_model", o.Model);
                param[9].Direction = ParameterDirection.Input;

                param[10] = new OracleParameter("p_branch_id", o.Branch_Id);
                param[10].Direction = ParameterDirection.Input;
                param[11] = new OracleParameter("P_approved_not_billed", o.APPROVED_NOT_BILLED_QTY);
                param[11].Direction = ParameterDirection.Input;

                param[12] = new OracleParameter("P_create_by", _userId);
                param[12].Direction = ParameterDirection.Input;
                param[13] = new OracleParameter("p_BAM_ID", o.BAM_ID);
                param[13].Direction = ParameterDirection.Input;
                param[14] = new OracleParameter("p_BM_ID", o.BM_ID);
                param[14].Direction = ParameterDirection.Input;
                param[15] = new OracleParameter("p_RBH_ID", o.RBH_ID);
                param[15].Direction = ParameterDirection.Input;

                param[16] = new OracleParameter("p_display_billing_unit", o.DisplayBillingUnit);
                param[16].Direction = ParameterDirection.Input;
                param[17] = new OracleParameter("p_BillingUnit", o.DisplayBill);
                param[17].Direction = ParameterDirection.Input;

                param[18] = new OracleParameter("p_IsDisplayUnit", o.IsDisplayUnit);
                param[18].Direction = ParameterDirection.Input;



                param[19] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[19].Direction = ParameterDirection.Output;
                param[20] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
                param[20].Direction = ParameterDirection.Output;
                param[21] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
                param[21].Direction = ParameterDirection.Output;

                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.SAVE_DISPLAY_REQUEST_PROC", param);
                status = Convert.ToString(param[j - 2].Value);
                status_dtl = Convert.ToString(param[j - 1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDisplayRequest(string BillToCode, long ProductId, out string status, out string status_dtl)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[5];
                param[0] = new OracleParameter("p_user", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("P_FIND_RECID", ProductId);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                param[3] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[3].Direction = ParameterDirection.Output;
                param[4] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[4].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.BUTTON_DISPLAY_ON_WEBPAGE_PROC", param);
                status = Convert.ToString(param[3].Value);
                status_dtl = Convert.ToString(param[4].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDisplayList(string BillToCode,string ProductId,long userid, int BranchId, int Size, int Model,string FromDate,string ToDate,string Status,string EOLSTATUS, int PageSize, int PageNo, out string TotalRecord)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[14];
                param[0] = new OracleParameter("p_billToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_productId", ProductId);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("p_UserId", userid);
                param[2].Direction = ParameterDirection.Input;

                param[3] = new OracleParameter("p_branchId", BranchId);
                param[3].Direction = ParameterDirection.Input;

        param[4] = new OracleParameter("p_Model", Model);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_from_date", FromDate);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_to_date", ToDate);
        param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_Status", Status);
                param[7].Direction = ParameterDirection.Input;

                param[8] = new OracleParameter("p_eol_status", EOLSTATUS);
                param[8].Direction = ParameterDirection.Input;

                param[9] = new OracleParameter("p_Size", Size);
                param[9].Direction = ParameterDirection.Input;

                param[10] = new OracleParameter("P_PageSize", PageSize);
                param[10].Direction = ParameterDirection.Input;

                param[11] = new OracleParameter("P_PageNo", PageNo);
                param[11].Direction = ParameterDirection.Input;

                param[12] = new OracleParameter("P_TotalRecord", OracleDbType.Decimal);
                param[12].Direction = ParameterDirection.Output;

                param[13] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[13].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetDisplayRequestRpt_Proc", param);

                TotalRecord = Convert.ToString(param[12].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetEPApprovalList(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Size, int Model, int Product)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[10];
                param[0] = new OracleParameter("p_User_Id", UserId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_Role", Role);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_status", Status);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("p_from_date", FromDate);
                param[3].Direction = ParameterDirection.Input;
                param[4] = new OracleParameter("p_to_date", ToDate);
                param[4].Direction = ParameterDirection.Input;
                param[5] = new OracleParameter("p_branch", Branch);
                param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_model", Model);
                param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_product", Product);
                param[7].Direction = ParameterDirection.Input;
                param[8] = new OracleParameter("p_size", Size);  // Ab hamesha 0 aayega null ki jagah
                param[8].Direction = ParameterDirection.Input;
                param[9] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[9].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_EP_Approval_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public DataTable GetEPApprovalList(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate,int Size,int Model,int Product)
        //{
        //  try
        //  {
        //    DataTable dt = new DataTable();
        //    OracleParameter[] param = new OracleParameter[10];
        //    param[0] = new OracleParameter("p_User_Id", UserId);
        //    param[0].Direction = ParameterDirection.Input;
        //    param[1] = new OracleParameter("p_Role", Role); 
        //    param[1].Direction = ParameterDirection.Input;
        //    param[2] = new OracleParameter("p_status", Status); 
        //    param[2].Direction = ParameterDirection.Input;
        //    param[3] = new OracleParameter("p_from_date", FromDate);
        //    param[3].Direction = ParameterDirection.Input;
        //    param[4] = new OracleParameter("p_to_date", ToDate);
        //    param[4].Direction = ParameterDirection.Input;
        //    param[5] = new OracleParameter("p_branch", Branch);
        //    param[5].Direction = ParameterDirection.Input;

        //    param[6] = new OracleParameter("p_model", Model);
        //    param[6].Direction = ParameterDirection.Input;

        //    param[7] = new OracleParameter("p_product", Product);
        //    param[7].Direction = ParameterDirection.Input;

        //            param[8] = new OracleParameter("p_size", Size);
        //            param[8].Direction = ParameterDirection.Input;

        //            param[9] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        //    param[9].Direction = ParameterDirection.Output;
        //    dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_EP_Approval_List_Proc", param);
        //    return dt;
        //  }
        //  catch (Exception ex)
        //  {
        //    throw ex;
        //  }
        //}

        public DataTable GetEPApprovalExcelList(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_User_Id", UserId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_from_date", FromDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_to_date", ToDate);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_branch", Branch);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_model", Model);
        param[6].Direction = ParameterDirection.Input;

        param[7] = new OracleParameter("p_product", Product);
        param[7].Direction = ParameterDirection.Input;

        param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.Get_EP_Approval_Excel_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable UpdateApprovalRequest(string Id, string Role, string Status,string REMARKS,Int64 userid)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[6];
        param[0] = new OracleParameter("p_Id", Id);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_remarks", REMARKS);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_userid", userid);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[5].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Update_EP_Approval_Request_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable UpdateApprovalPlanogram(string Id, string Role, string Status,string REMARKS)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_Id", Id);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_remarks", REMARKS);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Update_EP_Approval_Planogram_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable EOLAPPROVAL_Save(EolApprovalModel o, out string status, out string status_dtl)
    {
      j = 8;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[8];

        param[0] = new OracleParameter("p_request_id", o.REQUEST_ID);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_eol_date", o.EOL_DATE);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_eol_trigger_date", o.EOL_TRIGGER_DATE);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_remarks", o.REMARKS);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_create_by", o.Create_By);
        param[4].Direction = ParameterDirection.Input;        

        param[5] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[5].Direction = ParameterDirection.Output;
        param[6] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[6].Direction = ParameterDirection.Output;
        param[7] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[7].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.SAVE_EOL_APPROVAL_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public DataTable GetEolApprovalList(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate,int Model,int Product)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_User_Id", UserId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_from_date", FromDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_to_date", ToDate);
        param[4].Direction = ParameterDirection.Input;

        param[5] = new OracleParameter("p_branch", Branch);
        param[5].Direction = ParameterDirection.Input;

        param[6] = new OracleParameter("p_model", Model);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_product", Product);
        param[7].Direction = ParameterDirection.Input;

        param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_EOL_Approval_List_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetEolApprovalExcel(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_User_Id", UserId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_from_date", FromDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_to_date", ToDate);
        param[4].Direction = ParameterDirection.Input;

        param[5] = new OracleParameter("p_branch", Branch);
        param[5].Direction = ParameterDirection.Input;

        param[6] = new OracleParameter("p_model", Model);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_product", Product);
        param[7].Direction = ParameterDirection.Input;

        param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.Get_EOL_Approval_Excel_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable UpdateEolApproval(string Id, string Role, string Status,string REMARKS)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_Id", Id);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_remarks", REMARKS);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Update_EOL_Approval_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetDisplayExcelList(string BillToCode, string ProductId, long userid, int BranchId, int Model, string FromDate, string ToDate,String Status,string EOLStatus)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[10];
                param[0] = new OracleParameter("p_billToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_productId", ProductId);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_userId", userid);
                param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_branchId", BranchId);
        param[3].Direction = ParameterDirection.Input;

        param[4] = new OracleParameter("p_Model", Model);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_from_date", FromDate);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_to_date", ToDate);
        param[6].Direction = ParameterDirection.Input;

                param[7] = new OracleParameter("p_status", Status);
                param[7].Direction = ParameterDirection.Input;

                param[8] = new OracleParameter("p_eol_status", EOLStatus);
                param[8].Direction = ParameterDirection.Input;
                
                param[9] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[9].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetDisplayRequestRpt_Excel_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetDisplayRequestById(int RequestId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_Id", RequestId);
                param[0].Direction = ParameterDirection.Input;                
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetDisplayRequestRpt_Proc_ById", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable getdisplayrequestDet_proc(int RequestId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_Id", RequestId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.getdisplayrequestDet_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable DeleteDisplayRequest(int Id, out string status, out string status_dtl)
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
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Delete_DispalyRequest_proc", param);
                status = Convert.ToString(param[2].Value);
                status_dtl = Convert.ToString(param[3].Value);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    #endregion


    #region DisplayPolicyModel

    public DataTable Display_Policy_Mst_Save(DisplayPolicyModel o, out string status, out string status_dtl)
    {
      j = 21;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[j];

        param[i] = new OracleParameter("p_policy_id", o.POLICY_ID);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_channel", o.CHANNEL);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_branch", o.BRANCH);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_branch_type", o.BRANCH_TYPE);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_product", o.PRODUCT);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_grade", o.GRADE);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_model", o.MODEL);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_display_discount", o.DISPLAY_DISCOUNT);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_dp_value1", o.DP_VALUE1);
        param[i++].Direction = ParameterDirection.Input;



        param[i] = new OracleParameter("p_display_discount1", o.DISPLAY_DISCOUNT1);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_dp_value2", o.DP_VALUE2);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_display_discount2", o.DISPLAY_DISCOUNT2);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_dp_value3", o.DP_VALUE3);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_display_discount3", o.DISPLAY_DISCOUNT3);
        param[i++].Direction = ParameterDirection.Input;



        param[i] = new OracleParameter("p_bill_to_code", o.BILL_TO_CODE);
        param[i++].Direction = ParameterDirection.Input;

        param[i] = new OracleParameter("p_effective_from_date", o.Effective_From_Date);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_effective_to_date", o.Effective_To_Date);
        param[i++].Direction = ParameterDirection.Input;

        param[i] = new OracleParameter("p_create_BY", o.Create_By);
        param[i++].Direction = ParameterDirection.Input;

        param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.SAVE_DISPLAY_POLICY_MST_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetDisplayPolicyRequest(string Product, string Branch, string Channel, string BranchType,string Grade,string Model,string FromDate,string ToDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[9];
                param[0] = new OracleParameter("p_product", Product);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_branch", Branch);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("p_channel", Channel);
                param[2].Direction = ParameterDirection.Input;

                param[3] = new OracleParameter("p_branch_type", BranchType);
                param[3].Direction = ParameterDirection.Input;

                param[4] = new OracleParameter("p_grade", Grade);
                param[4].Direction = ParameterDirection.Input;

                param[5] = new OracleParameter("p_from_date", FromDate);
                param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_to_date", ToDate);
                param[6].Direction = ParameterDirection.Input;

                param[7] = new OracleParameter("p_Model", Model);
                param[7].Direction = ParameterDirection.Input;
                
                param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[8].Direction = ParameterDirection.Output;                
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.Get_Display_Policy_Mst_Proc", param);               
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetDisplayPolicyExcelRequest(string Product, string Branch, string Channel, string BranchType, string Grade, string Model, string FromDate, string ToDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[9];
                param[0] = new OracleParameter("p_product", Product);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_branch", Branch);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("p_channel", Channel);
                param[2].Direction = ParameterDirection.Input;

                param[3] = new OracleParameter("p_branch_type", BranchType);
                param[3].Direction = ParameterDirection.Input;

                param[4] = new OracleParameter("p_grade", Grade);
                param[4].Direction = ParameterDirection.Input;

                param[5] = new OracleParameter("p_from_date", FromDate);
                param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_to_date", ToDate);
                param[6].Direction = ParameterDirection.Input;

                param[7] = new OracleParameter("p_Model", Model);
                param[7].Direction = ParameterDirection.Input;

                param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[8].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.Get_Display_Policy_Mst_Excel_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDisplayPolicyById(int Policy_Id)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_product", Policy_Id);
                param[0].Direction = ParameterDirection.Input;                
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.Display_Policy_Mst_Proc_byId", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable DeleteDisplayPolicyMst(int PolicyId, out string status, out string status_dtl)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("p_policy_id", PolicyId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                param[2] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[2].Direction = ParameterDirection.Output;
                param[3] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[3].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.Delete_Dispaly_Policy_Mst_proc", param);
                status = Convert.ToString(param[2].Value);
                status_dtl = Convert.ToString(param[3].Value);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    #endregion




    #region Planogram

    public DataTable Planogram_Save(PLANOGRAMModel o, out string status, out string status_dtl)
    {
      j = 17;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[j];

        param[i] = new OracleParameter("p_id", o.Id);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_entry_date", o.Entry_Date);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_bill_to_code", o.BILL_TO_CODE);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_gtm_code", o.GTM_CODE);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_product_id", o.Product_Id);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_size_capacity", o.Size_Capacity);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_quantity", o.Quantity);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_validity_date", o.Validity_Date);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_model", o.Model);
        param[i++].Direction = ParameterDirection.Input;
        param[i] = new OracleParameter("p_branch_id", o.Branch_Id);
        param[i++].Direction = ParameterDirection.Input;


        param[i] = new OracleParameter("p_create_by", o.Create_By);
        param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_BAM_ID", o.BAM_ID);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_BM_ID", o.BM_ID);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_RBH_ID", o.RBH_ID);
                param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[i++].Direction = ParameterDirection.Output;
        param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[i++].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.SAVE_PLANOGRAM_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetPlanogramList(string BillToCode,string Branch,long UserId,string Status, int PageSize, int PageNo, out string TotalRecord)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[8];
                param[0] = new OracleParameter("p_billToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("P_branch", Branch);
                param[1].Direction = ParameterDirection.Input;
               
                param[2] = new OracleParameter("P_userid", UserId);
                param[2].Direction = ParameterDirection.Input;

                param[3] = new OracleParameter("P_status", Status);
                param[3].Direction = ParameterDirection.Input;


                param[4] = new OracleParameter("P_PageSize", PageSize);
                param[4].Direction = ParameterDirection.Input;

                param[5] = new OracleParameter("P_PageNo", PageNo);
                param[5].Direction = ParameterDirection.Input;


                param[6] = new OracleParameter("P_TotalRecord", OracleDbType.Decimal);
                param[6].Direction = ParameterDirection.Output;

                param[7] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[7].Direction = ParameterDirection.Output;
                


                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetPlanogramRpt_proc", param);                
                TotalRecord = Convert.ToString(param[6].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    public DataTable GetActualQuantityFromPlanogram(string BillToCode, int ProductId,string Model,long userId, string GmtCode)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[6];
        param[0] = new OracleParameter("p_billToCode", BillToCode);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("P_Product_Id", ProductId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_model", Model);
        param[2].Direction = ParameterDirection.Input;

        param[3] = new OracleParameter("p_GTMCode", GmtCode);
        param[3].Direction = ParameterDirection.Input;

        param[4] = new OracleParameter("p_userId", userId);
        param[4].Direction = ParameterDirection.Input;

        param[5] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[5].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetPlanogram_Detail_By_Filter_proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public DataTable GetPlanogramExcelList(string BillToCode,string Branch,long UserId,string Status)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[5];
                param[0] = new OracleParameter("p_billToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("P_branch", Branch);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("P_userid", UserId);
        param[2].Direction = ParameterDirection.Input;


                param[3] = new OracleParameter("p_status", Status);
                param[3].Direction = ParameterDirection.Input;

                param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[4].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetPlanogramRpt_Excel_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetPlanogramById(int Id)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_Id", Id);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetPlanogram_proc_ById", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGMTCodeByBillToCode(string BillToCode)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_BillToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetGMT_ByBillToCode", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GTMforplanogram(string BillToCode)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_BillToCode", BillToCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.GetGTM_FOR_Planogram_PROC", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable DeletePlanogram(int Id, out string status, out string status_dtl)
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
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.Delete_Planogram_proc", param);
                status = Convert.ToString(param[2].Value);
                status_dtl = Convert.ToString(param[3].Value);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    public DataTable RemovePlanogramByID(int Id)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[2];
        param[0] = new OracleParameter("p_Id", Id);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;
        
        dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.Remove_Planogram_By_Id_proc", param);
        
        return dt;
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }
    

    #endregion


        public DataTable SaveDISPLAYPOLICYREMINDERStage(string BILLTOCODE, string BILLTONAME, string BRANCH, string BRANCHTYPE, string CHANNEL, string PRODUCT, string GRADE, string MODEL, string EFFECTIVE_FROM, string EFFECTIVE_TO, string DISPLAY_DISCOUNT1, string DPVALUE1, string DISPLAY_DISCOUNT2, string DPVALUE2, string DISPLAY_DISCOUNT3, string DPVALUE3, DateTime od_date, string USER, string ROLE,string SequenceId, out string status, out string status_dtl)
        {
            j = 23;
            i = 0;
            dt = new DataTable();
            OracleParameter[] param = new OracleParameter[j];

            param[i] = new OracleParameter("p_BILL_TO_CODE", BILLTOCODE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BILL_TO_NAME", BILLTONAME);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BRANCH", BRANCH);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_BRANCH_TYPE", BRANCHTYPE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_CHANNEL", CHANNEL);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_PRODUCT", PRODUCT);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_GRADE", GRADE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_MODEL", MODEL);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_EFFECTIVE_DATE_FROM", EFFECTIVE_FROM);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_EFFECTIVE_DATE_TO", EFFECTIVE_TO);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DISPLAY_DISCOUNT1", DISPLAY_DISCOUNT1);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DPVALUE1", DPVALUE1);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DISPLAY_DISCOUNT2", DISPLAY_DISCOUNT2);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DPVALUE2", DPVALUE2);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DISPLAY_DISCOUNT3", DISPLAY_DISCOUNT3);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("P_DPVALUE3", DPVALUE3);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_CREATED_BY", USER);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_od_date", od_date);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_ROLE", ROLE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_SequenceId", SequenceId);
            param[i++].Direction = ParameterDirection.Input;

            

            param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
            param[i++].Direction = ParameterDirection.Output;
            dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_DISPLAY_Policy_STAGE_PROC", param);
            status = Convert.ToString(param[j - 2].Value);
            status_dtl = Convert.ToString(param[j - 1].Value);
            return dt;
        }


        public DataTable SaveDISPLAYREQUESTREMINDERStage(string BRANCH, string HEADERCODE, string BILLTOCODE, string GTMCODE, string PRODUCT, string MODEL, string SIZECAPACITY, DateTime od_date, string USER, string ROLE,string SequenceId,string ErrorMessage,string BillingUnit,string BillingUnits, out string status, out string status_dtl)
        {
            j = 20;
            i = 0;
            dt = new DataTable();
            OracleParameter[] param = new OracleParameter[j];

            param[i] = new OracleParameter("p_BRANCH", BRANCH);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_HEADERCODE", HEADERCODE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BILL_TO_CODE", BILLTOCODE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_GTM_CODE", GTMCODE);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_PRODUCT_ID", PRODUCT);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_MODEL", MODEL);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_SIZE_CAPACITY", SIZECAPACITY);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_ACTUAL_QUANTITY", 1);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_ISSUED_QUANTITY", 1);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BALANCE_QUANTITY", 1);
            param[i++].Direction = ParameterDirection.Input;            
            param[i] = new OracleParameter("p_CREATED_BY", USER);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_od_date", od_date);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_ROLE", ROLE);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_SequenceId", SequenceId);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_ErrorMessage", ErrorMessage);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_BillingUnit", BillingUnit);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_BillingUnits", BillingUnits);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
            param[i++].Direction = ParameterDirection.Output;
            dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_DISPLAY_REQUEST_STAGE_PROC", param);
            status = Convert.ToString(param[j - 2].Value);
            status_dtl = Convert.ToString(param[j - 1].Value);
            return dt;
        }


    public DataTable SavePLANOGRAMStage(string ENTRY_DATE, string BILLTOCODE, string GTMCODE, string PRODUCT, string SIZECAPACITY, string QUANTITY, string ValidityDate, string MODEL,string Branch, DateTime od_date, string USER, string ROLE, string SequenceId, out string status, out string status_dtl)
    {
      j = 16;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];

      param[i] = new OracleParameter("p_ENTRY_CODE", ENTRY_DATE);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_BILL_TO_CODE", BILLTOCODE);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_GTM_CODE", GTMCODE);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_PRODUCT_ID", PRODUCT);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_SIZE_CAPACITY", SIZECAPACITY);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_QUANTITY", QUANTITY);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_VALIDITY_DAET", ValidityDate);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_MODEL", MODEL);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Branch", Branch);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_CREATED_BY", USER);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_od_date", od_date);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_ROLE", ROLE);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SequenceId", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_Planogram_STAGE_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }

    public DataTable ProcessDisplayPolicy(string SequenceId,out string status, out string status_dtl)
        {
            j = 4;
            i = 0;
            dt = new DataTable();
            OracleParameter[] param = new OracleParameter[j];

            param[i] = new OracleParameter("p_SequenceId", SequenceId);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
            param[i++].Direction = ParameterDirection.Output;
            dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_Disp_Pol_PRO_PROC", param);
            status = Convert.ToString(param[j - 2].Value);
            status_dtl = Convert.ToString(param[j - 1].Value);
            return dt;

        }

        public DataTable ProcessDisplayRequest(string SequenceId, long _userId, string BAMId, string BMId, string RBHId, out string status, out string status_dtl)
        {
            j = 8;
            i = 0;
            dt = new DataTable();
            OracleParameter[] param = new OracleParameter[j];

            param[i] = new OracleParameter("p_SequenceId", SequenceId);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_UserId", _userId);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_BAMId", BAMId);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BMId", BMId);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_RBHId", RBHId);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
            param[i++].Direction = ParameterDirection.Output;
            param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
            param[i++].Direction = ParameterDirection.Output;
            dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_Display_REQUEST_PROCESS_PROC", param);
            status = Convert.ToString(param[j - 2].Value);
            status_dtl = Convert.ToString(param[j - 1].Value);
            return dt;

        }

    public DataTable ProcessPlanogram(string SequenceId,long _userId,string BAMId,string BMId,string RBHId, out string status, out string status_dtl)
    {
      j = 8;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];

      param[i] = new OracleParameter("p_SequenceId", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_createBy", _userId);
      param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_BAMId", BAMId);
            param[i++].Direction = ParameterDirection.Input;
            param[i] = new OracleParameter("p_BMId", BMId);
            param[i++].Direction = ParameterDirection.Input;

            param[i] = new OracleParameter("p_RBHId", RBHId);
            param[i++].Direction = ParameterDirection.Input;      
            
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_Planogram_PROCESS_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;

    }


        public DataTable GetCategoryList()
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[1];                
                param[0] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[0].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetCategoryList_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetProductListByCategoryId(string CategoryId,long userId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_category_code", CategoryId);
                param[0].Direction = ParameterDirection.Input;

        param[1] = new OracleParameter("p_userId", userId);
        param[1].Direction = ParameterDirection.Input;


        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetProduct_Master_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable ProductListByPlanogram(string CategoryId, long userId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_category_code", CategoryId);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_userId", userId);
                param[1].Direction = ParameterDirection.Input;


                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetProduct_Planogram_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetSizeCapacity(int ModelId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
        param[0] = new OracleParameter("p_Model", ModelId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetSizeCapacity_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetModalList(string ProductId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_productId", ProductId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetModel_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetAllModalList(string ProductId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_productId", ProductId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetAllModel_List_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    public DataTable GetBranchList(long UserId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];

        
                param[0] = new OracleParameter("p_UserId", UserId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;


                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetBranch_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    public DataTable GetBranchByRegionID(int RegionId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[2];


        param[0] = new OracleParameter("p_RegionId", RegionId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_BranchBy_RegionID_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetDashboardData(int Branch,int UserId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];        
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_userId", UserId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Dashboard_Data_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetPlanogramRequest(int Branch, int UserId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_userId", UserId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Planogram_Request_Data_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetEOLRequest(int Branch, int UserId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_userId", UserId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_EOL_Request_Data_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetAreaManagerWiseRequest(int Branch, int UserId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_userId", UserId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_AreaManager_Wise_Request_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetExceedingPlanogramList(int Branch, int UserId)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[3];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_userId", UserId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[2].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Exceeding_Planogram_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetBillToCodeList(string BranchId,long userId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_branch_Id", BranchId);
                param[0].Direction = ParameterDirection.Input;

        param[1] = new OracleParameter("p_userId", userId);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_Bill_To_Code_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable BillToCodePlanogramList(string BranchId, long userId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_branch_Id", BranchId);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_userId", userId);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_BillTo_Plano_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetBillToCodeListbyAMID(string BranchId, long AmId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_branch_Id", BranchId);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_userId", AmId);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.get_bill_to_codeByAM_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetLookupNameById(string LookUpName)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_lookup_type", LookUpName);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetLookup_ListByType_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    public DataTable GetEPApprovalPlanogramList(string UserId, string Role, string Status,string Branch, string FromDate, string ToDate,int Model,int Product)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_User_Id", UserId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_from_date", FromDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_to_date", ToDate);
        param[4].Direction = ParameterDirection.Input;

        param[5] = new OracleParameter("p_branch", Branch);
        param[5].Direction = ParameterDirection.Input;

        param[6] = new OracleParameter("p_model", Model);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_product", Product);
        param[7].Direction = ParameterDirection.Input;

        param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.Get_EP_Approval_Planogram_List_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetEPApprovalPlanogramExcel(string UserId, string Role, string Status, string Branch, string FromDate, string ToDate, int Model, int Product)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_User_Id", UserId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_Role", Role);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_from_date", FromDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_to_date", ToDate);
        param[4].Direction = ParameterDirection.Input;

        param[5] = new OracleParameter("p_branch", Branch);
        param[5].Direction = ParameterDirection.Input;


        param[6] = new OracleParameter("p_model", Model);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_product", Product);
        param[7].Direction = ParameterDirection.Input;

        param[8] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.Get_EP_Approval_Planogram_Excel_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public DataTable SaveSSE(string Zone, string RO, string BO, string empId, string empName, string Mobileo, string profile, string outletParentCode, string OutletName,string OutletCategory, string gtmCode, string sseDate, string ProductName, string SubProductName, string Model, string ModelSerial, string type, string Displayquantity, string CompetitorName, string TargetgradeName, string SEStatus,string USER, out string status, out string status_dtl)
    {
      j = 25;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_zone", Zone);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_ro", RO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_bo", BO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_emp_id", empId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_emp_name", empName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_mobile_no", Mobileo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_profile", profile);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_outlet_parent_code", outletParentCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_outlet_name", OutletName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_outlet_category", OutletCategory);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_gtm_code", gtmCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_sse_date", sseDate);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product_name", ProductName);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_sub_product", SubProductName);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_model", Model);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_model_serial", ModelSerial);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_type", type);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_display_quantity", Displayquantity);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_competitor_name", CompetitorName);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_targetgrade_name", TargetgradeName);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_se_status", SEStatus);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_user_id", USER);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_SSE_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }

    public DataTable SaveMerchandiser(string RO, string BO, string amName, string OutletName, string OutLetCode, string BillingCode, string Channel, string Location, string Barcode, string Model, string Product,      string Category, string displayCount, string recordCreationTime,string USER, out string status, out string status_dtl)
    {
      j = 18;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];      
      param[i] = new OracleParameter("p_ro", RO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_bo", BO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_am_name", amName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_outlet_name", OutletName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_outlet_code", OutLetCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_billing_code", BillingCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_channel", Channel);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_location", Location);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_barcode", Barcode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_model", Model);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product", Product);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_category", Category);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_display_count", displayCount);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_record_creation_time", recordCreationTime);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_user_id", USER);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_MERCHANDISER_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }

    public DataTable SaveFileDetail(string FileName, string FileType, out string status, out string status_dtl)
    {
      j = 5;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_File_Name", FileName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_FileType", FileType);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_Uploaded_FileDetail_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }

    public DataTable GetLastUPloadedFile(string FileTYPE)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[2];
        param[0] = new OracleParameter("p_Type", FileTYPE);
        param[0].Direction = ParameterDirection.Input;        
        param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.GetUploadedFileDetail_proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable SaveDDR(string BillToCustomerCode, string PricingGroupName, string SoTypeName, string SONO, string SoLineNo, string InvoiceNo, string SoLineClose, string ProdL3Code,      string ModelCategoryCode, string ItemFullName, string SalesQty, string GrossSalesAmount, string ListPriceSalesAmount,      string AdditionalDealerDiscount, string AdditionalDiscountSGA, string ChannelDiscount, string CommercialBusinessDiscount, string ConsumerSupportBM,      string ConsumerSupportPM, string ConsumerSupportRBH, string ConsumerSupportSD, string ConsumerPickupDiscount, string DealerDiscount,      string OldStockDiscount, string DisplayDiscount, string DistributorDiscount, string EmployeeDiscount,      string FullContainerLoad, string FullTruckLoad, string GTMSPLIncentive, string GTMStrategicSupport,      string IrregularEverntDiscount,string NormalDiscount,string PrePaymentDiscount, string PricingAndLiquidationBM,      string PricingLiquidationRBH, string PromotionalDiscount, string RefurbishDiscount, string RegularEventDiscount, string RetailPriceGap, string SellOutSupportBM,      string SellOuntSupportPM, string SellOuntSupportSD, string ShopSupportDiscount, string SpecialDiscountPrice, string StoreInstallationDiscount,      string VIPSalesDiscount,string VolumeDiscount, string SalesDeductionDiscount,string SUm, out string status, out string status_dtl)
    {
      j = 54;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_BILL_TO_CUSTOMER_CODE", BillToCustomerCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_PRICING_GROUP_NAME", PricingGroupName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SO_TYPE_NAME", SoTypeName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SO_NO", SONO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SO_LINE_NO", SoLineNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_INVOICE_NO", InvoiceNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SO_LINE_CLOSE_YYYYMMDD", SoLineClose);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_PROD_L3_CODE", ProdL3Code);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_MODEL_CATEGORY_CODE", ModelCategoryCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_ITEM_FULL_NAME", ItemFullName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SALES_QTY", SalesQty);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_GROSS_SALES_AMOUNT", GrossSalesAmount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_LIST_PRICE_SALES_AMOUNT", ListPriceSalesAmount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_ADDITIONAL_DEALER_DISCOUNT", AdditionalDealerDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_ADDITIONAL_DISCOUNT_SGA", AdditionalDiscountSGA);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CHANNEL_DISCOUNT", ChannelDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_COMMERCIAL_BUSINESS_DISCOUNT", CommercialBusinessDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CONSUMER_SUPPORT_BM", ConsumerSupportBM);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CONSUMER_SUPPORT_PM", ConsumerSupportPM);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CONSUMER_SUPPORT_RBH", ConsumerSupportRBH);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CONSUMER_SUPPORT_SD", ConsumerSupportSD);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_CUSTOMER_PICKUP_DISCOUNT", ConsumerPickupDiscount);
      param[i++].Direction = ParameterDirection.Input;


      param[i] = new OracleParameter("p_DEALER_DISCOUNT", DealerDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_OLD_STOCK_DISCOUNT", OldStockDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_DISPLAY_DISCOUNT", DisplayDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_DISTRIBUTOR_DISCOUNT", DistributorDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_EMPLOYEE_DISCOUNT", EmployeeDiscount);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_FULL_CONTAINER_LOAD_FCL_DISCOUNT", FullContainerLoad);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_FULL_TRUCK_LOAD_FTL_DISCOUNT", FullTruckLoad);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_GTM_SPL_INCENTIVE", GTMSPLIncentive);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Distributor_Discount", DistributorDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_GTM_Strategic_Support", GTMStrategicSupport);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_Irregular_Evernt_Discount", IrregularEverntDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Normal_Discount", NormalDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_PrePayment_Discount", PrePaymentDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Pricing_And_Liquidation_BM", PricingAndLiquidationBM);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Pricing_Liquidation_RBH", PricingLiquidationRBH);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_Promotional_Discount", PromotionalDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Refurbish_Discount", RefurbishDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Regular_Event_Discount", RegularEventDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Retail_Price_Gap", RetailPriceGap);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Sell_Out_Support_BM", SellOutSupportBM);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_Sell_Ount_Support_PM", SellOuntSupportPM);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Sell_Ount_Support_SD", SellOuntSupportSD);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Shop_Support_Discount", ShopSupportDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Special_Discount_Price", SpecialDiscountPrice);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Store_Installation_Discount", StoreInstallationDiscount);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_VIP_Sales_Discount", VIPSalesDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Volume_Discount", VolumeDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_Sales_Deduction_Discount", SalesDeductionDiscount);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_SUm", SUm);
      param[i++].Direction = ParameterDirection.Input;      
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProc("XXWOMS_EXCEL_UPLOAD_PKG.SAVE_DDR_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }


    public DataTable SaveACE(string MobileNO, string PhoneNo, string CustomerName, string EmailId, string GstNo, string SSECode, string ProductCategory, string modelCode, string TechGrade, string SerialNo, string InvoiceNo, string State, string District, string PinCode, string Address, string productpurchaseDate, string HLPPlanCode, string AMCStartDate, string AMCEndDate, string PaymentMethod, string UniqueId, string SequenceId, string ErrorMessage, string USER, out string status, out string status_dtl)
    {
      j = 27;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_mobile_no", MobileNO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_phone_no", PhoneNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_customer_name", CustomerName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_email_id", EmailId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_gst_no", GstNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_sse_code", SSECode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product_category", ProductCategory);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_model_code", modelCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_tech_grade", TechGrade);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_serial_no", SerialNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_invoice_no", InvoiceNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_state", State);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_district", District);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_pincode", PinCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_address", Address);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product_purchase_date", productpurchaseDate);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_hlpPlancode", HLPPlanCode);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_amc_start_date", AMCStartDate);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_amc_end_date", AMCEndDate);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_payment_method", PaymentMethod);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_unique_id", UniqueId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_sequence_Id", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_errorMessage", ErrorMessage);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_user_id", USER);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProcLgInd("LG_TRAINING_PKG.SAVE_AMC_STAGE_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }

    public DataTable ProcessAMC(string SequenceId, out string status, out string status_dtl)
    {
      j = 4;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];

      param[i] = new OracleParameter("p_UniqueId", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProcLgInd("LG_TRAINING_PKG.SAVE_AMC_PROCESS_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;

    }

    public DataTable DisplayManagement_Debit_Note(DisplayManageDebitNoteModel o, Int64 _userId, out string status, out string status_dtl)
    {
      j = 9;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[9];

        param[0] = new OracleParameter("p_branch", o.Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_billToCode", o.Bill_TO_Code);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_product", o.Product);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_Model", o.Model);
        param[3].Direction = ParameterDirection.Input;        
        param[4] = new OracleParameter("p_create_by", o.Create_By);
        param[4].Direction = ParameterDirection.Input;

                param[5] = new OracleParameter("p_GTMCODE", o.GTMCode);
                param[5].Direction = ParameterDirection.Input;

                param[6] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[6].Direction = ParameterDirection.Output;
        param[7] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[7].Direction = ParameterDirection.Output;
        param[8] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[8].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_POLICY_MST_PKG.SAVE_DISPLAY_Manage_Debit_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable SaveCustomer(string CustomerName, string PhoneNo1, string PhoneNo2,  string State, string City, string Locality, string Address, string Product, string MOdelNO, string SerialNo, string WarantyStatus, string SVCType, string ComplaintIssue, string CustomerEmailId, string SequenceId, string ErrorMessage, string USER, out string status, out string status_dtl)
    {
      j = 20;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_customer_name", CustomerName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_phone_no1", PhoneNo1);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_phone_no2", PhoneNo2);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_state", State);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_city", City);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_locality", Locality);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_address", Address);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product", Product);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_model_no", MOdelNO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_serial_no", SerialNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_waranty_status", WarantyStatus);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_svcType", SVCType);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_complaint_issue", ComplaintIssue);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_customer_Email_Id", CustomerEmailId);
      param[i++].Direction = ParameterDirection.Input;      
      param[i] = new OracleParameter("p_sequence_Id", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_errorMessage", ErrorMessage);
      param[i++].Direction = ParameterDirection.Input;

      param[i] = new OracleParameter("p_user_id", USER);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProcLgInd("LG_TRAINING_PKG.SAVE_Customer_STAGE_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }


    public DataTable SaveSaleInStatus(SellInDataModel o, Int64 _userId, out string status, out string status_dtl)
    {
      j = 6;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[6];

        param[0] = new OracleParameter("p_SELL_IN_DATE", o.SellInDate);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_SELL_IN_STATUS", o.SellInStatus);
        param[1].Direction = ParameterDirection.Input;        
        param[2] = new OracleParameter("P_create_by", _userId);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[3].Direction = ParameterDirection.Output;
        param[4] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
        param[4].Direction = ParameterDirection.Output;
        param[5] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
        param[5].Direction = ParameterDirection.Output;

        dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.SAVE_SELL_IN_DATA_PROC", param);
        status = Convert.ToString(param[j - 2].Value);
        status_dtl = Convert.ToString(param[j - 1].Value);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetConsumerDetailByGroupId(string GroupId)
    {
      j = 2;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[2];

        param[0] = new OracleParameter("P_Group_Id", GroupId);
        param[0].Direction = ParameterDirection.Input;        
        param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;        

        dt = con.getDataTableStoredProclgdenet("DNET_AMC_PKG.get_AMC_Detail_By_Id_Proc", param);        
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetDealerAMCDetailByGroupId(string GroupId)
    {
      j = 2;
      i = 0;
      dt = new DataTable();
      try
      {
        OracleParameter[] param = new OracleParameter[2];
        param[0] = new OracleParameter("P_Group_Id", GroupId);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[1].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProclgdenet("DNET_AMC_PKG.get_dealer_amc_detail_Id_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    #region DealerNet
    public DataTable SaveDealerNet(string CustomerName, string PhoneNo1, string PhoneNo2, string State, string City, string Locality, string Address, string Product, string MOdelNO, string SerialNo, string WarantyStatus, string SVCType, string ComplaintIssue, string CustomerEmailId, string SequenceId, string ErrorMessage, string USER, out string status, out string status_dtl)
    {
      j = 19;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];
      param[i] = new OracleParameter("p_customer_name", CustomerName);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_customer_phone_no1", PhoneNo1);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_customer_phone_no2", PhoneNo2);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_state", State);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_city", City);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_locality", Locality);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_address", Address);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_product", Product);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_model", MOdelNO);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_serial_no", SerialNo);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_warranty_status", WarantyStatus);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_svctype", SVCType);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_complaintIssue", ComplaintIssue);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_customer_email_id", CustomerEmailId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_sequence_Id", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_errorMessage", ErrorMessage);
      param[i++].Direction = ParameterDirection.Input;
      
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProclgdenet("DNET_EXCEL_UPLOAD_PKG.SAVE_DNET_PRE_CONS_STAGE_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;
    }


    public DataTable ProcessDealerNet(string SequenceId, out string status, out string status_dtl)
    {
      j = 4;
      i = 0;
      dt = new DataTable();
      OracleParameter[] param = new OracleParameter[j];

      param[i] = new OracleParameter("p_UniqueId", SequenceId);
      param[i++].Direction = ParameterDirection.Input;
      param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
      param[i++].Direction = ParameterDirection.Output;
      param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
      param[i++].Direction = ParameterDirection.Output;
      dt = con.getDataTableStoredProclgdenet("DNET_EXCEL_UPLOAD_PKG.SAVE_DNET_PRE_CL_Cons_PROCESS_PROC", param);
      status = Convert.ToString(param[j - 2].Value);
      status_dtl = Convert.ToString(param[j - 1].Value);
      return dt;

    }

    #endregion


    public DataTable GetMerchandiserList(string BranchCode, string BillingCode, string GTMCode, string ProductId, string Model, string FromDate, string ToDate,string Size)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_branchcode", BranchCode);
        param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_billtocode", BillingCode);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_gtmcode", GTMCode);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("p_productid", ProductId);
                param[3].Direction = ParameterDirection.Input;
                param[4] = new OracleParameter("p_model", Model);
                param[4].Direction = ParameterDirection.Input;

                param[5] = new OracleParameter("p_from_date", FromDate);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_to_date", ToDate);
        param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_Size", Size);
                param[7].Direction = ParameterDirection.Input;

                param[8] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[8].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_MERCHANDISER_LIST_PROC", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetSSEList(string BranchCode,string BillingCode, string GTMCode, string ProductId, string Model, string FromDate, string ToDate,string Size)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[9];
        param[0] = new OracleParameter("p_branchcode", BranchCode);
        param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_billtocode", BillingCode);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_gtmcode", GTMCode);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("p_productid", ProductId);
                param[3].Direction = ParameterDirection.Input;
                param[4] = new OracleParameter("p_model", Model);
                param[4].Direction = ParameterDirection.Input;


                param[5] = new OracleParameter("p_from_date", FromDate);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_to_date", ToDate);
        param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_Size", Size);
                param[7].Direction = ParameterDirection.Input;
                
        param[8] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
        param[8].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.GET_SSE_LIST_PROC", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

        public DataTable FinalProcessDDR(string TodayDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_processDate", TodayDate);
                param[0].Direction = ParameterDirection.Input;                
                param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("ProcessFinalCalculation", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable FinalMerchandiserCalculation(string TodayDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_processDate", TodayDate);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("ProcessMerchandiserCalculation", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetSizeListByProductId(int ProductId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_ProducrId", ProductId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetSize_List_By_ProductId", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetModelListBySize(int ProductId,string Size)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_ProducrId", ProductId);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_Size", Size);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetModel_List_By_Size", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string saveUserListFromUMS(getUsersDetails u, out string status, out string status_dtl)
        {
            int j = 22;
            int i = 0;
            DataTable dt = new DataTable();
            try
            {
                OracleParameter[] param = new OracleParameter[j];
                param[i] = new OracleParameter("P_userId", u.userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_employeeCode", u.employeeCode);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_name", u.name);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_emailId", u.emailId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_contactNumber", u.contactNumber);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_auCode", u.auCode);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_branch", u.branch);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_siteCode", u.siteCode);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_designation", u.designation);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_department", u.department);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_role", u.role);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_status", u.status);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_isLocked", u.isLocked);// u.isLocked);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_lockedDate", u.lockedDate.HasValue ? u.lockedDate.Value.ToString("dd/MMM/yyyy hh:mm:ss tt").Trim() : (object)DBNull.Value);
                //param[i] = new OracleParameter("P_lockedDate", u.lockedDate.ToString("dd/MMM/yyyy hh:mm:ss tt").Trim());
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_lastLogin", u.lastLogin);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_createdBy", u.createdBy);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_creationDate", u.creationDate.HasValue ? u.creationDate.Value.ToString("dd/MMM/yyyy hh:mm:ss tt").Trim() : (object)DBNull.Value); //"MM/dd/yyyy HH:mm:ss"
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_lastUpdatedBy", u.lastUpdatedBy);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_lastUpdateDate", u.lastUpdateDate.HasValue ? Convert.ToDateTime(u.lastUpdateDate).ToString("dd/MMM/yyyy hh:mm:ss").Trim() : null); //"MM/dd/yyyy HH:mm:ss"
                param[i++].Direction = ParameterDirection.Input;


                param[i] = new OracleParameter("P_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("P_Outstatus", OracleDbType.NVarchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("P_status_dtl", OracleDbType.NVarchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_MASTER_PK.Add_UMS_users_proc", param);
                status = Convert.ToString(param[j - 2].Value);
                status_dtl = Convert.ToString(param[j - 1].Value); 

                return status;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetNonEOLModelListBySize(int gtmcode, int ProductId, string Size)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("p_GtmCode", gtmcode);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_ProducrId", ProductId);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("p_Size", Size);
                param[2].Direction = ParameterDirection.Input;

                param[3] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[3].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.GetNonEOL_Model_By_ProductId", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable CheckHeaderCodeIsValidOrNot(string headerCode)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[2];
                param[0] = new OracleParameter("p_headercode", headerCode);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[1].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProcHeader("chkheadercode_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetApprovedGMTCodeByBillToCode(string BillToCode,Int64 UserId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                
                param[0] = new OracleParameter("p_amid", UserId);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_BillToCode", BillToCode);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_PLANOGRAM_PKG.getApprovedgmt_bybilltocode", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetApprovedSizeList(string ProductId,Int64 UserId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_productId", ProductId);
                param[0].Direction = ParameterDirection.Input;

                param[1] = new OracleParameter("p_UserId", UserId);
                param[1].Direction = ParameterDirection.Input;

                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.getApprovedSize_list_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable getDisplayBillingUnit()
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[1];                
                param[0] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[0].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_DISPLAY_REQUEST_PKG.get_DisplayBillingUnit", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
