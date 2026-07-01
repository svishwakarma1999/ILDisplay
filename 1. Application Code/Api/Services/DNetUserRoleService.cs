using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Services
{
    public class DNetUserRoleService : DALBase
    {
        int j = 0;
        int i = 0;
        Connection con = new Connection();
        DataTable dt;


        public DataTable UsersList(string User, string role, out string status, out string status_dtl)
        {
            j = 5;
            i = 0;
            dt = new DataTable();
            try
            {
                OracleParameter[] param = new OracleParameter[j];
                param[i] = new OracleParameter("p_user", User);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_role", role);
                param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_user_role_pkg.user_list_proc", param);
                status = Convert.ToString(param[j - 2].Value);
                status_dtl = Convert.ToString(param[j - 1].Value);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUserInfo(UserRole u, out string status, out string status_dtl)
        {
            j = 9;
            i = 0;
            dt = new DataTable();
            try
            {
                OracleParameter[] param = new OracleParameter[j];
                param[i] = new OracleParameter("p_user", u.USER);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_param1", u.PARAM1);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_param2", u.PARAM2);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_param3", u.PARAM3);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_param4", u.PARAM4);
                param[i++].Direction = ParameterDirection.Input;
                param[i] = new OracleParameter("p_param5", u.PARAM5);
                param[i++].Direction = ParameterDirection.Input;

                param[i] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status", OracleDbType.NVarchar2, 60);
                param[i++].Direction = ParameterDirection.Output;
                param[i] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
                param[i++].Direction = ParameterDirection.Output;
                dt = con.getDataTableStoredProc("lgcf_user_role_pkg.user_info_proc", param);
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