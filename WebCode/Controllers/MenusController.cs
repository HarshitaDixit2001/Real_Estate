using AppModels;
using AppServices;
using AppWeb.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory; 
namespace WebCode.Controllers
{
    [Route("menus"), Authorize]
    public class MenusController : BaseController
    {

        #region Constructors  
        private readonly IAddServices _addSvc;
        private readonly IGetServices _getSvc;
        public MenusController(IConfiguration config, IAddServices addServices, IGetServices getSvc, IMemoryCache cache)
         : base(config, addServices, getSvc, cache)
        {
            _addSvc = addServices;
            _getSvc = getSvc;
        }
        #endregion


        // 🔹 Load user permissions

        [HttpGet("assign-permission")]
        public async Task<IActionResult> AssignPermission(int uid)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_SUB_ADMIN_LIST" };
            var UserList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.UserList = new SelectList(UserList ?? new List<dropdown_response>(), "Value", "Text");
 
            return View();
        }

 

        [HttpPost("assign-permission")]
        public async Task<IActionResult> AssignPermission([FromBody] AssignPermissionVM req)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
            try
            {
                var result = await _addSvc.AddAssignPermission(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        } 
    }
}
