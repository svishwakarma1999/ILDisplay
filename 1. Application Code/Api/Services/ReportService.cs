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

namespace DisplayTrackingSystem.Services
{
    public class ReportService : DALBase
    {
        int j = 0;
        int i = 0;
        Connection con = new Connection();
        DataTable dt;


     
        #region Report
        public DataTable GetDisplayManagementReport(string Region, string Branch, string Channel, string ViewType, string EOLTYPE, string Customer, string Product, string Subcategory, string Model,long UserId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[11];
                param[0] = new OracleParameter("p_region", Region);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_branch", Branch);
                param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_channel", Channel);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_view_type", ViewType);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_eol_type", EOLTYPE);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_customer", Customer);
        param[5].Direction = ParameterDirection.Input;
        param[6] = new OracleParameter("p_product", Product);
        param[6].Direction = ParameterDirection.Input;
        param[7] = new OracleParameter("p_subcategory", Subcategory);
        param[7].Direction = ParameterDirection.Input;
        param[8] = new OracleParameter("p_Model", Model);
        param[8].Direction = ParameterDirection.Input;

                param[9] = new OracleParameter("p_UserId", UserId);
                param[9].Direction = ParameterDirection.Input;

                

        param[10] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[10].Direction = ParameterDirection.Output;
                
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Display_Mgt_Proc", param);                
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetSubDealerDisplayTrackingReport(string Branch,string Channel, string Distributor, string Product, string StartDate,string EndDate,long UserId)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[8];
                param[0] = new OracleParameter("p_branch", Branch);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_channel", Channel);
                param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_distributor", Distributor);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_product", Product);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_start_date", StartDate);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("p_end_date", EndDate);
        param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_UserId", UserId);
                param[6].Direction = ParameterDirection.Input;


                param[7] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[7].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Sub_DEALER_DISPLAY_TRACKING_REPORT_Proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    public DataTable GetRetailPolicyMasterReport(string Branch, string Product, string Status, string StartDate, string EndDate)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[6];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_product", Product);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_status", Status);
        param[2].Direction = ParameterDirection.Input;        
        param[3] = new OracleParameter("p_start_date", StartDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("p_end_date", EndDate);
        param[4].Direction = ParameterDirection.Input;
        param[5] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[5].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Retail_Policy_Master_REPORT_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetSellInSellOutReport(string Branch, string Product, string StartDate, string EndDate)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_product", Product);
        param[1].Direction = ParameterDirection.Input;        
        param[2] = new OracleParameter("p_start_date", StartDate);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_end_date", EndDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Sell_IN_SellOut_REPORT_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public DataTable GetSellInSellOutInvoiceReport(string Branch, string Product, string StartDate, string EndDate)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_product", Product);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_start_date", StartDate);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_end_date", EndDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_Sell_IN_SellOut_Invoice_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public DataTable GetDDRReport(string Branch, string Product, string StartDate, string EndDate)
    {
      try
      {
        DataTable dt = new DataTable();
        OracleParameter[] param = new OracleParameter[5];
        param[0] = new OracleParameter("p_branch", Branch);
        param[0].Direction = ParameterDirection.Input;
        param[1] = new OracleParameter("p_product", Product);
        param[1].Direction = ParameterDirection.Input;
        param[2] = new OracleParameter("p_start_date", StartDate);
        param[2].Direction = ParameterDirection.Input;
        param[3] = new OracleParameter("p_end_date", EndDate);
        param[3].Direction = ParameterDirection.Input;
        param[4] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
        param[4].Direction = ParameterDirection.Output;
        dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Get_DDR_REPORT_Proc", param);
        return dt;
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

        public DataTable DisplayTrackingReport(string FromDate, string ToDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_StartDate", FromDate);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_EndDate", ToDate);
                param[1].Direction = ParameterDirection.Input;                
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.get_Display_Tracking_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable LockDisplayTrackingReport(string Year, string Month)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_Year", Year);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_Month", Month);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Lock_Display_Tracking_proc", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable DisplayTrackingReporteXCEL(string StartDate, string EndDate)
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("p_StartDate", StartDate);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_EndDate", EndDate);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.get_Display_Tracking_Excel", param);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable UpdateDisplayTracking(int Id,string DebitNoteNo,string DebitNoteDate,string Qty,string DebitAmount,string ManagementApprovalQty,string ManagementApprovalAprrovedTill,string ManagementApprovalepDate,string Reversaldetailno,string reversaldetaildate,string ReversalDetailQty,string ReversalDetailAmount) 
        {
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[13];
                param[0] = new OracleParameter("p_Id", Id);
                param[0].Direction = ParameterDirection.Input;
                param[1] = new OracleParameter("p_DebitNoteNo", DebitNoteNo);
                param[1].Direction = ParameterDirection.Input;
                param[2] = new OracleParameter("p_DebitNoteDate", DebitNoteDate);
                param[2].Direction = ParameterDirection.Input;
                param[3] = new OracleParameter("p_Qty", Qty);
                param[3].Direction = ParameterDirection.Input;
                param[4] = new OracleParameter("p_DebitAmount", DebitAmount);
                param[4].Direction = ParameterDirection.Input;
                param[5] = new OracleParameter("p_ManagementApprovalQty", ManagementApprovalQty);
                param[5].Direction = ParameterDirection.Input;
                param[6] = new OracleParameter("p_ManagementApprovalAprrovedTill", ManagementApprovalAprrovedTill);
                param[6].Direction = ParameterDirection.Input;
                param[7] = new OracleParameter("p_ManagementApprovalepDate", ManagementApprovalepDate);
                param[7].Direction = ParameterDirection.Input;
                param[8] = new OracleParameter("p_Reversaldetailno", Reversaldetailno);
                param[8].Direction = ParameterDirection.Input;
                param[9] = new OracleParameter("p_reversaldetaildate", reversaldetaildate);
                param[9].Direction = ParameterDirection.Input;
                param[10] = new OracleParameter("p_ReversalDetailQty", ReversalDetailQty);
                param[10].Direction = ParameterDirection.Input;
                param[11] = new OracleParameter("p_ReversalDetailAmount", ReversalDetailAmount);
                param[11].Direction = ParameterDirection.Input;
                param[12] = new OracleParameter("cur", OracleDbType.RefCursor, 5000);
                param[12].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("XXWOMS_REPORTS_PKG.Update_Display_Tracking", param);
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
