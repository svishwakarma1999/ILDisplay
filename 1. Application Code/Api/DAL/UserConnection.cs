using Oracle.ManagedDataAccess.Client;
using System.Data;
namespace DisplayTrackingSystem.DAL
{
    public class UserConnection
    {
        #region Private Constant(s)
        private OracleConnection objConn;
        private OracleCommand objCmd;
        private OracleDataAdapter objDA;
        #endregion

        private void OpenConnection()
        {
            if (objConn == null)
            {
                objConn = new OracleConnection(System.Configuration.ConfigurationManager.AppSettings["UserRoleConctionString"].ToString());
                if (objConn.State == ConnectionState.Closed)
                {
                    objConn.Open();
                }
                objCmd = new OracleCommand();
                objDA = new OracleDataAdapter();
                objCmd.Connection = objConn;
            }
        }


        private void CloseConnection()
        {
            if (objConn.State == ConnectionState.Open)
                objConn.Close();
        }

        private void DisposeConnection()
        {
            if (objConn != null)
            {
                if (objConn.State == ConnectionState.Closed)
                    objConn.Dispose();
                objConn = null;
            }
        }
        public DataTable getDataTableStoredProc(string sp_name, OracleParameter[] arrParams)
        {
            OpenConnection();
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.CommandText = sp_name;
            objCmd.Parameters.Clear();
            objDA.SelectCommand = objCmd;
            foreach (OracleParameter p in arrParams)
            {
                objCmd.Parameters.Add(p);
            }
            DataTable dt = new DataTable();
            objDA.Fill(dt);

            CloseConnection();
            DisposeConnection();
            return dt;
        }

        public DataSet getDataSetProc(string strSPName, OracleParameter[] arProcParams)
        {
            OpenConnection();
            DataSet ds = new DataSet();
            OracleParameter param = new OracleParameter();
            objCmd.CommandType = CommandType.StoredProcedure;
            objCmd.CommandText = strSPName;
            objCmd.Parameters.Clear();
            objDA.SelectCommand = objCmd;

            foreach (OracleParameter LoopVar_param in arProcParams)
            {
                param = LoopVar_param;
                objCmd.Parameters.Add(param);
            }
            objDA.Fill(ds);

            CloseConnection();
            DisposeConnection();
            return ds;
        }
    }
}