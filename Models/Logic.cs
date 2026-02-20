using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using VSUAPI.Data;
using VSUAPI.Models;
namespace VSUAPI.Models
{
    public class Logic
    {
        private readonly DbHelper _db;
        private readonly string _connectionString;
        public Logic(DbHelper db, IConfiguration configuration)
        {
            _db = db;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }      

  
        public List<RoleDt> GetRoleStatus(string action)
        {
            List<RoleDt> roles = new List<RoleDt>();
            SqlParameter[] prm = new SqlParameter[]
            {
             new SqlParameter("@Action", action)
            };
            DataTable dt = _db.ExecuteData("sp_GetRoles", prm);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    roles.Add(new RoleDt
                    {
                        RoleId = Convert.ToInt32(row["roleId"]),
                        RoleName = row["role_name"].ToString()
                    });
                }
            }

            return roles;
        }

        public object GetRoleList(string mode, string roleId)
        {

            SqlParameter[] prm = new SqlParameter[]
            {
             new SqlParameter("@Mode", mode),
             new SqlParameter("@roleName", roleId)
            };
            DataTable dt = _db.ExecuteData("sp_RoleCUDS", prm);
            List<Dictionary<string, object>> lstRows = new();
            if (dt.Rows.Count > 0)
            {
                lstRows = ConvertDataTableToDictionary(dt);
            }
            return new
            {
                ERROR = "OK",
                MESSAGE = "Success",
                rowcount = dt.Rows.Count,
                Record = lstRows
            };
        }
        public object GetUserRolePermission(string roleId)
        {
            DataSet ds = new DataSet();

            SqlParameter[] prm = new SqlParameter[]
           {
             new SqlParameter("@roleid", roleId)
           };
            ds = _db.ExecuteDataset("sp_GetUserRolePermission", prm);
            DataTable tmpDT = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
            DataTable usrDT = ds.Tables.Count > 1 ? ds.Tables[1] : new DataTable();
            List<Dictionary<string, object>> lstRows = new();
            List<Dictionary<string, object>> userRows = new();
            if (tmpDT.Rows.Count > 0)
                lstRows = ConvertDataTableToDictionary(tmpDT);
            if (usrDT.Rows.Count > 0)
                userRows = ConvertDataTableToDictionary(usrDT);
            return new
            {
                ERROR = "OK",
                MESSAGE = "Success",
                rowcount = tmpDT.Rows.Count,
                Record = lstRows,
                rowcountUsr = usrDT.Rows.Count,
                RecordUsr = userRows
            };
        }

        private List<Dictionary<string, object>> ConvertDataTableToDictionary(DataTable dt)
        {
            List<Dictionary<string, object>> rows = new();
            foreach (DataRow dr in dt.Rows)
            {
                Dictionary<string, object> row = new();
                foreach (DataColumn col in dt.Columns)
                {
                    row[col.ColumnName] = dr[col];
                }
                rows.Add(row);
            }
            return rows;
        }


        public bool SaveRolePermission(RolePermissionDto model)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddUpdateUserRolePermission", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@mode", model.Mode);
            cmd.Parameters.AddWithValue("@menuid", model.MenuId);
            cmd.Parameters.AddWithValue("@submenuid", model.SubMenuId);
            cmd.Parameters.AddWithValue("@roleid", model.RoleId);
            cmd.Parameters.AddWithValue("@permisionid", model.PermissionId);
            cmd.Parameters.AddWithValue("@view", model.CanView);
            cmd.Parameters.AddWithValue("@add", model.CanAdd);
            cmd.Parameters.AddWithValue("@edit", model.CanEdit);
            cmd.Parameters.AddWithValue("@delt", model.CanDelete);
            cmd.Parameters.AddWithValue("@excel", model.CanExcel);
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            con.Close();
            return rows > 0;
        }

        public bool SaveRole(RoleSave model)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_RoleCUDS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Mode", "INSERT");
                cmd.Parameters.AddWithValue("@roleName", model.RoleName);
                cmd.Parameters.AddWithValue("@strRoleDescription", model.RoleDescription);
                cmd.Parameters.AddWithValue("@bitIsActive", model.RoleStatus);
                cmd.Parameters.AddWithValue("@bigintCreatedBy", "1");

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return true;
            }
        }
        public bool UpdateRole(updateRole model)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_RoleCUDS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Mode", "UPDATE");
                cmd.Parameters.AddWithValue("@RoleId", model.roleId);
                cmd.Parameters.AddWithValue("@roleName", model.roleName);
                cmd.Parameters.AddWithValue("@strRoleDescription", model.roleDescription);
                cmd.Parameters.AddWithValue("@bitIsActive", model.roleStatus);
                cmd.Parameters.AddWithValue("@bigintCreatedBy", "1");
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return true;
            }
        }

        public DataTable GetMainMenuList(string mode, string strMenu)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_MenuCRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@MenuName", strMenu ?? "");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetMenuList(string strMenu)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetMenuMasterList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@strMainmenuName", strMenu ?? "");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetSubMenuList(int menuID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetSubmenuResourceList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@intMenuID", menuID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
}
