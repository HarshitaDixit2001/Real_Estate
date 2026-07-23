using AppModels;
using AppServices;
using AppWeb.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
namespace WebCode.Controllers
{
     
    [Route("plot"), Authorize] 
    public class PlotController : BaseController
    {
        #region Constructors  
        private readonly IAddServices _addSvc;
        private readonly IGetServices _getSvc;
        public PlotController(IConfiguration config, IAddServices addServices, IGetServices getSvc, IMemoryCache cache)
         : base(config, addServices, getSvc, cache)
        {
            _addSvc = addServices;
            _getSvc = getSvc;
        }
        #endregion


        #region EMICalculator
        [HttpGet("emi-calculator")]
        public async Task<IActionResult> EMICalculator()
        { 
            return View();
        } 
        #endregion


        #region EMISave
        [HttpGet("emi-save")]
        public async Task<IActionResult> EMISave()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
 
            return View();
        }


        [HttpPost("emi-save")]
        public async Task<IActionResult> EMISave([FromForm] EMIDto req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _addSvc.AddUpdateEMI(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion
         

        #region ProjectSave
        [HttpGet("project-save")]
        public async Task<IActionResult> ProjectSave()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
            return View();
        }
         

        [HttpPost("project-save")]
        public async Task<IActionResult> ProjectSave([FromForm] ProjectDto req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _addSvc.AddUpdateProject(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion


        #region PhaseSave
        [HttpGet("phase-save")]
        public async Task<IActionResult> PhaseSave()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }


        [HttpPost("phase-save")]
        public async Task<IActionResult> PhaseSave([FromForm] PhaseDto req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _addSvc.AddUpdatePhase(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion


        #region AreaSave
        [HttpGet("area-save")]
        public async Task<IActionResult> AreaSave()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }


        [HttpPost("area-save")]
        public async Task<IActionResult> AreaSave([FromForm] AreaDto req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _addSvc.AddUpdateArea(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion


        #region PlotSave
        [HttpGet("plot-save/{plot_id?}")]
        public async Task<IActionResult> PlotSave(int? plot_id)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }

        [HttpPost("plot-save/{plot_id?}")]
        public async Task<IActionResult> PlotSave([FromForm] PlotDto req)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _addSvc.AddUpdatePlot(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }

        
        [HttpGet("plot-list")]
        public async Task<IActionResult> PlotList()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }


        [HttpPost("get-plot-list")]
        public async Task<IActionResult> GetPlot([FromForm] PlotListFilter req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _getSvc.GetPlotList(req);
                return Ok(new { success = true, token_valid = true, data = result, message = "" });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }


        [HttpGet("user-plot-list")]
        public async Task<IActionResult> UserPlotList()
        { 
            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }
        #endregion


        #region PlotBook
        [HttpGet("plot-book/{plot_id?}")]
        public async Task<IActionResult> PlotBook(int? plot_id)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_EMI_PLAN_LIST" };
            var EMIList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.EMIList = new SelectList(EMIList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }

        [HttpPost("plot-book/{plot_id?}")]
        public async Task<IActionResult> PlotBook([FromForm] PlotBookDto req)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck; 
            try
            {
                req.checkdate = ParseDate(req.checkdate);
                var result = await _addSvc.PlotBook(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }

        [HttpGet("plot-booked-list")]
        public async Task<IActionResult> PlotBookedList()
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }


        [HttpGet("user-plot-booked-list")]
        public async Task<IActionResult> UserPlotBookedList()
        {
            if (CheckAndLogout() is IActionResult logout) return logout;

            var uid = User.FindFirst(System.Security.Claims.ClaimTypes.Sid)?.Value;

            var search_obj = new dropdown_request_param { mst_key = "GET_PLOT_USER_WISE_LIST", id= Convert.ToInt32(uid) };
            var PlotList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.PlotList = new SelectList(PlotList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }

        #endregion


        #region Booked Plot EMI-list
        [HttpGet("booked-plot-emi-list/{plot_id?}")]
        public async Task<IActionResult> BookedPlotEMIlist(int? plot_id)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;

            var search_obj = new dropdown_request_param { mst_key = "GET_PROJECT_LIST" };
            var ProjectList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.ProjectList = new SelectList(ProjectList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }


        [HttpPost("booked-plot-emi-list")]
        public async Task<IActionResult> BookedPlotEMIlist([FromForm] BookedPlotFilter req)
        {
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                var result = await _getSvc.BookedPlotEMIList(req);
                return Ok(new { success = true, token_valid = true, data = result, message = "" });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }


        [HttpPost("emi-payment-of-plot-book")]
        public async Task<IActionResult> EMIPaymentOFPlotBook([FromForm] EMIPaymentOFPlotBookDto req)
        {
            if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
            //if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                req.checkdate = ParseDate(req.checkdate);
                var result = await _addSvc.EMIPaymentOFPlotBook(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion
         

        #region User Booked Plot EMI-list
        [HttpGet("user-booked-plot-emi/{plot_id?}")]
        public async Task<IActionResult> UserBookedPlotEMI()
        {
            if (CheckAndLogout() is IActionResult logout) return logout;

            var uid = User.FindFirst(System.Security.Claims.ClaimTypes.Sid)?.Value;

            var search_obj = new dropdown_request_param { mst_key = "GET_PLOT_USER_WISE_LIST", id = Convert.ToInt32(uid) };
            var PlotList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.PlotList = new SelectList(PlotList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }

 

        [HttpPost("user-emi-payment-of-plot-book")]
        public async Task<IActionResult> UserEMIPaymentOFPlotBook([FromForm] EMIPaymentOFPlotBookDto req)
        { 
            if (CheckAndLogout() is IActionResult logout) return logout;
            try
            {
                req.checkdate = ParseDate(req.checkdate);
                var result = await _addSvc.EMIPaymentOFPlotBook(req);
                return Ok(new { success = result.error == "0", message = result.json_result });
            }
            catch { return StatusCode(500, new { success = false, token_valid = true, data = "", message = "Internal server error" }); }
        }
        #endregion


    }

}
