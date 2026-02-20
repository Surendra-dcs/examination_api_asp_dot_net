using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using VSUAPI.Models;

namespace VSUAPI.Controllers
{

    [EnableCors("AllowFrontend")]
    [ApiController]
    [Route("api/setting")]
    public class SettingController : Controller
    {
        private readonly Logic _Logic;
        private readonly IConfiguration _config;
        public SettingController(Logic log)
        {
            _Logic = log;
        }
        [HttpPost("rolePerm")]
        public IActionResult SaveRolePermission([FromBody] RolePermissionDto model)
        {
            if (model == null)
                return BadRequest("Invalid data");

            bool result = _Logic.SaveRolePermission(model);

            if (!result)
                return Ok(new { status = "ERROR", message = "Failed to save permission" });

            return Ok(new { status = "OK", message = "Permission saved successfully" });
        }


        [HttpPost("roleList")]
        public IActionResult GetRoleList([FromBody] RoleFilter model)
        {
            try
            {
                var result = _Logic.GetRoleList("SELECT", model.RoleName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }


        [HttpPost("saveRole")]
        //[Authorize]   // JWT
        public IActionResult SaveRole([FromBody] RoleSave model)
        {
            try
            {
                var result = _Logic.SaveRole(model);
                return Ok(new
                {
                    ERROR = "OK",
                    MESSAGE = "Role saved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }

        [HttpPut("updateRole")]
        public IActionResult UpdateRole([FromBody] updateRole model)
        {
            var result = _Logic.UpdateRole(model);

            return Ok(new
            {
                ERROR = "OK",
                MESSAGE = "Role updated successfully"
            });
        }

        [HttpGet("getmodelList")]
        public IActionResult GetMainMenuList(string? strMenu = "")
        {
            try
            {
                var dt = _Logic.GetMainMenuList("SELECT", strMenu);
                if (dt.Rows.Count == 0)
                {
                    return Ok(new
                    {
                        ERROR = "OK",
                        MESSAGE = "No Record",
                        RowCNT = 0,
                        dtRecent = new List<object>()
                    });
                }

                var list = new List<object>();
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new
                    {
                        MenuID = dr["MenuID"],
                        MenuName = dr["MenuName"],
                        STATUS = dr["STATUS"]
                    });
                }

                return Ok(new
                {
                    ERROR = "OK",
                    MESSAGE = "Success",
                    RowCNT = list.Count,
                    dtRecent = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }


        [HttpGet("subMenuList")]
        public IActionResult GetMenuList([FromQuery] string? strMenuName = "")
        {
            try
            {
                var dt = _Logic.GetMenuList(strMenuName ?? "");
                var list = new List<object>();
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new
                    {
                        intMenuID = dr["MenuID"],
                        strMenuName = dr["MenuName"]
                    });
                }

                return Ok(new
                {
                    ERROR = "OK",
                    MESSAGE = "Success",
                    RowCNT = list.Count,
                    dtRecent = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }


        [HttpGet("subMenuDetailsList")]
        public IActionResult GetSubMenuList([FromQuery] int menuID)
        {
            try
            {
                var dt = _Logic.GetSubMenuList(menuID);

                var list = new List<object>();

                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new
                    {
                        intMenuID = dr["MenuID"],
                        intSubMenuID = dr["SubMenuID"],
                        strSubMenuName = dr["SubMenuName"],
                        ynMenuItem = dr["IsMenuItem"],
                        strControllerName = dr["ControllerName"],
                        strActionName = dr["ActionName"]
                    });
                }

                return Ok(new
                {
                    ERROR = "OK",
                    MESSAGE = "Success",
                    RowCNT = list.Count,
                    dtRecent = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }

        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            string action = "getRole";
            List<RoleDt> roles = _Logic.GetRoleStatus(action);
            if (roles == null || roles.Count == 0)
                return NotFound("No roles found");
            return Ok(roles);
        }

        [HttpGet("GetPermission")]
        public IActionResult GetUserRolePermission(string roleId)
        {
            try
            {
                var result = _Logic.GetUserRolePermission(roleId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    ERROR = "ERROR",
                    MESSAGE = ex.Message
                });
            }
        }
    }
}
