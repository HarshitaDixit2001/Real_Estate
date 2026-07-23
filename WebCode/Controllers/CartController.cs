using AppModels;
using AppServices; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
namespace AppWeb.Controllers
{
    [Route("cart"), Authorize]
    public class CartController : BaseController
    {

        #region Constructors  
        private readonly IAddServices _addSvc;
        private readonly IGetServices _getSvc;
        public CartController(IConfiguration config, IAddServices addServices,
            IGetServices getSvc, IMemoryCache cache) :  base(config, addServices, getSvc, cache)  
        {
            _addSvc = addServices;
            _getSvc = getSvc;
        }
        #endregion


        #region cart-data
        [HttpGet("add-cart-data")]
        public async Task<IActionResult> AddCartData(int? cart_id=0, int? uid = 0, 
            decimal? rate=0, int? prod_type=0, int? pid = 0, int? cid = 0, int? qty = 0)
        {
            if (prod_type == 3)
                if (RoleWiseLogin("admin_role") is IActionResult rolecheck) return rolecheck;
            try
            {
                var req = new add_cart_data()
                {
                    cart_id= cart_id,
                    seller_uid=0,
                    uid = uid,
                    pid= pid,
                    prod_type= prod_type,
                    qty = qty,
                    rate= rate,
                    cid= cid
                }; 
                db_common_res result = await _addSvc.AddCartData(req);
                return Ok(new { success = result.error == "0", token_valid = true, data = result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, token_valid = true, message = "Internal server error", details = ex.Message }); }
        }


        [HttpGet("get-cart-data")]
        public async Task<IActionResult> GetCartData(int? cart_id = 0, int? uid = 0)
        {
            try
            { 
                var req = new filter_cart_data()
                {
                    cart_id = cart_id,
                    uid = uid
                }; 
                db_common_res result = await _addSvc.GetCartData(req);
                if (result == null)
                    return Ok(new { success = false, token_valid = true, data = "[]", message = "" });
                return Ok(new { success = result.error == "", token_valid = true, data = result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, token_valid = true, message = "Internal server error", details = ex.Message }); }
        }


        [HttpGet("get-cart-scheme-data")]
        public async Task<IActionResult> GetCartSchemeData(int? cart_id = 0, int? uid = 0)
        {
            try
            {
                var req = new filter_cart_data()
                {
                    cart_id = cart_id,
                    uid = uid
                };
                db_common_res result = await _addSvc.GetCartSchemeData(req);
                if(result == null)
                    return Ok(new { success = false, token_valid = true, data ="[]", message = "" });

                return Ok(new { success = result.error == "", token_valid = true, data = result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, token_valid = true, message = "Internal server error", details = ex.Message }); }
        }


        [HttpGet("delete-cart-data")]
        public async Task<IActionResult> DeletCartData(int? id = 0)
        {
            try
            {
                delete_cart_data req = new delete_cart_data();
                req.id = id; 
                db_common_res result = await _addSvc.DeletCartData(req);
                return Ok(new { success = result.error == "0", token_valid = true, data = result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, token_valid = true, message = "Internal server error", details = ex.Message }); }
        }




        [HttpPost("update-invoice-detail-id")]
        public async Task<IActionResult> update_invoice_detail_id([FromBody]  update_invoice_detail_id req)
        {
            try
            { 
                db_common_res result = await _addSvc.UpdateInvoiceDetailId(req);
                return Ok(new { success = result.error == "0", token_valid = true, data = result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, token_valid = true, data = "", message = ex.Message }); }
        }


        [HttpGet("get-count-cart-data")]
        public async Task<IActionResult> GetCountCartData(int? cart_id, int? uid)
        {
            try
            {
                var req = new filter_cart_data { cart_id = cart_id, uid = uid };
                var db_result = await _addSvc.GetCountCartData(req);
                return Ok(new { success = db_result.error == "0" ? true : false, data = db_result.json_result, message = "" });
            }
            catch (Exception ex) { return StatusCode(500, new { success = false, data = 0, message = "Internal server error" }); }
        }


        #endregion


        #region view-cart
        [HttpGet("view-cart")]
        public async Task<IActionResult> ViewCart()
        {
            var check = CheckAndLogout();
            if (check != null) return check;

            var model = new GenerateOrderDto();
            var search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            var StateList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.StateList = new SelectList(StateList ?? new List<dropdown_response>(), "Value", "Text");

            ViewBag.DistrictList = new SelectList(new List<DropdownItem>(), "Value", "Text");

            return View(model);
        }


        [HttpPost("view-cart")]
        public async Task<IActionResult> ViewCart([FromForm] GenerateOrderDto req)
        {
            if (CheckAndLogout() is IActionResult logincheck) return logincheck;

            var uid = User.FindFirst(System.Security.Claims.ClaimTypes.Sid)?.Value;
            var user_id = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            if (!ModelState.IsValid)
            {
                var allErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                // Optional: Join multiple errors into one message, or just take the first
                TempData["Error"] = string.Join("/n", allErrors);

                var StateList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
                ViewBag.StateList = new SelectList(StateList ?? new List<dropdown_response>(), "Value", "Text", req.state_id);

                search_obj = new dropdown_request_param { mst_key = "GET_DISTRICT_LIST", id = Convert.ToInt32(req.state_id) };
                var DistrictList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
                ViewBag.DistrictList = new SelectList(DistrictList ?? new List<dropdown_response>(), "Value", "Text", req.dist_id);

                return View(req);
            }
            req.cart_id = 3;
            req.seller_uid = Convert.ToInt32(SysConstants.DEFAULT_SALLER);
            req.user_id = user_id;
            req.buyer_uid = Convert.ToInt32(uid);

            // 🔹 save data
            db_common_res result = await _addSvc.GenerateUserOrder(req);
            if (result.error == "0")
            { 
                if (result?.error == "0")
                {
                    if (req.pay_id == 9 || req.pay_id == 10)//(9, 10) Wallet Payment Mode 
                        TempData["Success"] = "Your invoice has been generated. Your invoice number is : " + result?.json_result;
                    else if (req.pay_id > 0 || req.pay_id <= 8)// Cash, UPI, and Banking Payment Mode 
                        TempData["Success"] = "Your purchase order has been generated. Your order  number is : " + result?.json_result;
                }
                else
                {
                    TempData["Error"] = result?.json_result ?? SysConstants.ERROR_HEADER;
                } 
                return RedirectToAction("view-cart", "cart");
            }
            TempData["Error"] = result.json_result;

            search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            var StateList_2 = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.StateList = new SelectList(StateList_2 ?? new List<dropdown_response>(), "Value", "Text", req.state_id);

            search_obj = new dropdown_request_param { mst_key = "GET_DISTRICT_LIST", id = Convert.ToInt32(req.state_id) };
            var DistrictList_2 = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.DistrictList = new SelectList(DistrictList_2 ?? new List<dropdown_response>(), "Value", "Text", req.dist_id);

            return View(req); 
        }

        #endregion
    }
}
