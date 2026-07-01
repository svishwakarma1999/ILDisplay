using DisplayTrackingSystem.DAL;
using DisplayTrackingSystem.Models;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace DisplayTrackingSystem.Services
{
    public class UserService
    {
        Connection con = new Connection();
        public EmployeeModel ValidateUser(string loginid, string password)
        {           
            var userList = GetUserList(loginid, password);
            if(userList == null)
            {
                return null;
            }
            var user = userList.FirstOrDefault();
            if (user == null)
            {
                return user;
            }            
            else
            {
                return user;
            }
        }     
        public List<EmployeeModel> GetUserList(string loginid,string Password)
        {
            // Create the list of user and return   
            try
            {             
                DataSet ds = new DataSet();
                string status; string status_dtl;
                DataTable dt = new DataTable();
                Int32 cr = 0;
                OracleParameter[] param = new OracleParameter[5];
                param[0] = new OracleParameter("p_loginid", loginid);
                param[0].Direction = ParameterDirection.Input;

        param[1] = new OracleParameter("p_Password", Password);
        param[1].Direction = ParameterDirection.Input;

        param[2] = new OracleParameter("p_output", OracleDbType.RefCursor, 5000);
                param[2].Direction = ParameterDirection.Output;
                param[3] = new OracleParameter("p_status", OracleDbType.NVarchar2, 600);
                param[3].Direction = ParameterDirection.Output;
                param[4] = new OracleParameter("p_status_dtl", OracleDbType.NVarchar2, 4000);
                param[4].Direction = ParameterDirection.Output;
                ds = con.getDataSetProc("GetEmployeeDetail", param);
                status = Convert.ToString(param[3].Value);
                status_dtl = Convert.ToString(param[4].Value);
                if(status == "SUCCESS")
                {
                    var myData = ds.Tables[0].AsEnumerable().Select(r => new EmployeeModel
                    {
                        Loginid = r.Field<string>("user_id"),
                        UserFullName = r.Field<string>("NAME"),
                        PasswordHash = r.Field<string>("PASSWORD"),
                        Email = r.Field<string>("EmailId"),
                        EmpType = r.Field<string>("Type"),
                        BRANCH = r.Field<string>("branch"),

                    });
                    var list = myData.ToList();
                    return list;
                }
                else
                {
                    return null;
                }                
            }
            catch (Exception ex)
            {
                return null;
            }
            return null;
        }

       
    }
}
