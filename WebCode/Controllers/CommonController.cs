using AppModels;
using AppServices; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
namespace AppWeb.Controllers
{
    [Route("common")]
    public class CommonController : BaseController
    {

        #region Constructors   
        private readonly IGetServices _getSvc;
        public CommonController(IConfiguration config, IAddServices addServices,
            IGetServices getSvc, IMemoryCache cache) : base(config, addServices, getSvc, cache)
        { 
            _getSvc = getSvc;
        }
        #endregion


        #region master-reports  
        [HttpGet("master-reports")]
        public async Task<IActionResult> master_reports(int? id = 0, int? sub_id=0, string? mst_key=null, 
        string? user_id=null, bool? mst_key_detail = false)
        {
            guest_report_request_param obj = new guest_report_request_param();
            obj.mst_key = mst_key;
            obj.mst_key_detail = mst_key_detail;
            obj.id = id;
            obj.sub_id = sub_id;
            obj.user_id = user_id;
            db_common_res result = await _getSvc.master_reports(obj);
            return Ok(new { success = result.error == "", token_valid = true, data = result.json_result, message = ""});
        }
        #endregion


        #region get-master-dropdown
        [HttpGet("get-master-dropdown")]
        public async Task<IActionResult> get_master_dropdown(int? id = 0, string mst_key = "")
        {
            dropdown_request_param obj = new dropdown_request_param();
            obj.mst_key = mst_key;
            obj.id = id;
            var response = await _getSvc.master_dropdown(obj);
            return Ok(new { data = response });
        }

        #endregion


    }
}
