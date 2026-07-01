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
  public class MailTemplateServices : DALBase
  {
    Connection con = new Connection();
    int i, j;

     public DataTable MailTemplateEvents(string userId, out string status, out string status_dtl)
        {
            i = 0;
            j = 4;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.notification_event_ddl", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ButtonDisplay(string userId, long recid, out string status, out string status_dtl)
        {
            i = 0;
            j = 5;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("P_FIND_RECID", recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.button_display_on_webpage_proc", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable BindMailTemplateGrid(string userId, out string status, out string status_dtl)
        {
            i = 0;
            j = 4;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_template_list", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable MailTemplateSave(MailTemplate o, out string status, out string status_dtl)
        {
            i = 0;
            j = 16;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", o.USER);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_notification_event", o.NOTIFICATION_EVENT);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DAYS_FROM", o.DAYS_FROM);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DAYS_TO", o.DAYS_TO);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("P_MAIL_FROM", o.DAYS_FROM);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_TO", o.MAIL_TO);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_CC", o.MAIL_CC);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_TIME", o.MAIL_TIME);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_SUBJECT", o.SUBJECT);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MESSAGE", o.MESSAGE);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DOMAIN", o.DOMAIN);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_Email", o.Email);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_use_flag", o.USE_FLAG);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_template_save", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetMailTemplate(string userId, long eps_header_recid, long mt_recid, string type, out string status, out string status_dtl)
        {
            i = 0;
            j = 7;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_recid", eps_header_recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_mt_recid", mt_recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("P_type", type);
                param[i++].Direction = ParameterDirection.Input;

                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_template_proc", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetBranchMailTemplate(string userId, long mt_recid, string branch, out string status, out string status_dtl)
        {
            i = 0;
            j = 6;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_mt_recid", mt_recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_branch", branch);
                param[i++].Direction = ParameterDirection.Input;

                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.branch_template_proc", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable EditMailTemplate(string userId, long recid, out string status, out string status_dtl)
        {
            i = 0;
            j = 5;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_mt_recid", recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_template_edit", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable MailTemplateUpdate(MailTemplate o,out string status, out string status_dtl)
        {
            i = 0;
            j = 17;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", o.USER);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_mt_recid", o.MT_RECID);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_notification_event", o.NOTIFICATION_EVENT);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DAYS_FROM", o.DAYS_FROM);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DAYS_TO", o.DAYS_TO);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("P_MAIL_FROM", o.MAIL_FROM);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_TO", o.MAIL_TO);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_CC", o.MAIL_CC);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MAIL_TIME", o.MAIL_TIME);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_SUBJECT", o.SUBJECT);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_MESSAGE", o.MESSAGE);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_DOMAIN", o.DOMAIN);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_Email", o.Email);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_use_flag", o.USE_FLAG);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_template_update", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ToggleUseFlag(string userId, long recid, out string status, out string status_dtl)
        {
            i = 0;
            j = 5;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] =  new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_mt_recid", recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] =  new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status", OracleDbType.NVarchar2, 11);
                param[i++].Direction = ParameterDirection.Output;
                param[i] =  new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.mail_t_toggle_flag_proc", param);
                status = Convert.ToString(param[j-2].Value);
                status_dtl = Convert.ToString(param[j-1].Value);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        

        public DataSet StaticMailMeta(string userId, long cfr_recid, string type, out string status, out string status_dtl)
        {
            i = 0;
            j = 7;
            try
            {
                DataSet ds = new DataSet();
                OracleParameter[] param = new OracleParameter[j];
                param[i] = new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_cfr_recid", cfr_recid);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_type", type);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_output_docs", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                ds = con.getDataSetProc("lgcf_mail_template_pkg.static_mail_meta_proc", param);
                status = Convert.ToString(param[j - 2].Value);
                status_dtl = Convert.ToString(param[j - 1].Value);
                return ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOdReminderExcelData(string userId, string ctrl_au, out string status, out string status_dtl)
        {
            i = 0;
            j = 5;
            try
            {
                DataTable dt = new DataTable();
                OracleParameter[] param = new OracleParameter[j];
                param[i] = new OracleParameter("p_user", userId);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_branch", ctrl_au);
                param[i++].Direction = ParameterDirection.Input;              

                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status", OracleDbType.Varchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status_dtl", OracleDbType.Varchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_mail_template_pkg.od_reminder_proc", param);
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
