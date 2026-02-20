using Microsoft.Data.SqlClient;
using System.Data;

namespace VSUAPI.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
        }

        // ==================== DataTable ====================
        public DataTable ExecuteData(string procName, SqlParameter[] parameters)
        {
            DataTable dt = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new(procName, con);

            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using SqlDataAdapter da = new(cmd);
            da.Fill(dt);

            return dt;
        }

        // ==================== DataSet ====================
        public DataSet ExecuteDataset(string procName, SqlParameter[] parameters)
        {
            DataSet ds = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new(procName, con);

            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using SqlDataAdapter da = new(cmd);
            da.Fill(ds);

            return ds;
        }

        // ==================== Async Wrapper ====================
        public async Task<DataTable> ExecuteDataAsync(string procName, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(procName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    await con.OpenAsync();
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public async Task<int> ExecuteNonQueryAsync(string spName, SqlParameter[] parameters)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(spName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }  
            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
