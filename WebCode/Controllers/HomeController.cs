using AppModels;
using AppServices; 
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory; 
namespace AppWeb.Controllers
{
    public class HomeController : BaseController
    {
        #region Constructors
        private readonly IAuthServices _authServices;
        private readonly ILogger<HomeController> _logger;
        private readonly IAddServices _addSvc;
        private readonly IGetServices _getSvc;
        public HomeController(
            IConfiguration config,
            ILogger<HomeController> logger,
            IAuthServices authServices,
            IAddServices addServices,
            IGetServices getSvc, IMemoryCache cache
        ) : base(config, addServices, getSvc, cache) // ✅ Correctly pass dependencies to BaseController
        {
            _authServices = authServices;
            _logger = logger;
            _addSvc = addServices;
            _getSvc = getSvc;
        }
        #endregion


        #region Error   
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();

            if (exceptionFeature != null)
            {
                var ex = exceptionFeature.Error;

                _logger.LogError(ex, "Unhandled Exception");

                //if (_env.IsDevelopment())
                //{
                // Show full error in development
                ViewBag.ErrorMessage = ex.Message;
                ViewBag.StackTrace = ex.StackTrace;
                //}
                //else
                //{
                //    // Hide in production
                //    ViewBag.ErrorMessage = "An unexpected error occurred. Please try again later.";
                //}
            }

            return View();
        }
        #endregion


        #region Index  
        public async Task<IActionResult> Index()
        {
            if (User.FindFirst("role_name")?.Value == "admin_role")
            {
                return RedirectToAction("dashboard", "Secure");
            }
            return View();
        }
        #endregion


        #region AddUser 
        [HttpGet]
        public async Task<IActionResult> AddUser()
        {
            var search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            var StateList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.StateList = new SelectList(StateList ?? new List<dropdown_response>(), "Value", "Text");

            search_obj = new dropdown_request_param { mst_key = "GET_DISTRICT_LIST", id = 1 };
            var DistrictList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.DistrictList = new SelectList(DistrictList ?? new List<dropdown_response>(), "Value", "Text");

            search_obj = new dropdown_request_param { mst_key = "GET_BANK_LIST" };
            var BankList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.BankList = new SelectList(BankList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser([FromForm] AddUpdateUserRequest req)
        {
            var search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            req.user_id = req.mobile;
            if (!ModelState.IsValid)
            {
                var StateList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
                ViewBag.StateList = new SelectList(StateList ?? new List<dropdown_response>(), "Value", "Text", req.state_id);

                search_obj = new dropdown_request_param { mst_key = "GET_DISTRICT_LIST", id = req.state_id };
                var DistrictList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
                ViewBag.DistrictList = new SelectList(DistrictList ?? new List<dropdown_response>(), "Value", "Text", req.dist_id);

                search_obj = new dropdown_request_param { mst_key = "GET_BANK_LIST" };
                var BankList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
                ViewBag.BankList = new SelectList(BankList ?? new List<dropdown_response>(), "Value", "Text", req.bank_id);

                return View(req);
            }
            req.dob = ParseDate(req.dob);
            req.sub_role_name = "user_sub_role";
            req.submit_type = "ROOT";

            db_common_res result = await _addSvc.AddUser(req);
            if (result.error == "0")
            {
                //TempData["Success"] = "✅ Your details have been saved successfully.<br> Your user Id is :" + result.json_result + "<br> Password :" + req.password;
                return RedirectToAction("Thanks","Home",new { user_id = result.json_result });
            }
            else
            {
                TempData["Error"] = result.json_result;
            }

            search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            var StateListNew = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.StateListNew = new SelectList(StateListNew ?? new List<dropdown_response>(), "Value", "Text", req.state_id);

            search_obj = new dropdown_request_param { mst_key = "GET_DISTRICT_LIST", id = req.state_id };
            var DistrictListNew = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.DistrictList = new SelectList(DistrictListNew ?? new List<dropdown_response>(), "Value", "Text", req.dist_id);

            search_obj = new dropdown_request_param { mst_key = "GET_BANK_LIST" };
            var BankListNew = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.BankList = new SelectList(BankListNew ?? new List<dropdown_response>(), "Value", "Text", req.bank_id);

            return View(req);
        }
        #endregion


        #region Login 
        public async Task<IActionResult> Login()
        {  
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            try
            {
                GetNum();
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Error from model validation.!!";
                    return View(req);
                }
                

                var result = await _authServices.GetUserLogin(req);
                var successProp = result?.GetType().GetProperty("success")?.GetValue(result, null); 
                if (successProp is bool success && success)
                {
                    var role_name = result?.GetType().GetProperty("role_name")?.GetValue(result)?.ToString(); 
                    if (role_name == "admin_role")
                    {
                        return RedirectToAction("dashboard", "Secure");
                    }
                    if (role_name == "user_role")
                    {
                        return RedirectToAction("user-dashboard", "Secure");
                    } 
                }
                TempData["Error"] = result?.GetType().GetProperty("message")?.GetValue(result, null)?.ToString() ?? "Login failed";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return View(req);
        }

        [HttpPost]
        public async Task<string> MasterLogin([FromBody] LoginRequest req)
        {
            try
            {
                var result = await _authServices.GetUserLogin(req);
                var successProp = result?.GetType().GetProperty("success")?.GetValue(result, null);
                if (successProp is bool success && success)
                {
                    return "1";
                }
                return result?.GetType().GetProperty("message")?.GetValue(result, null)?.ToString() ?? "Login failed";

            }
            catch (Exception ex) { return ex.Message; }
            return null;
        }
        #endregion


        #region Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("login", "home");
        }
        public async Task<IActionResult> AccessDenied()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return View();
        }
        #endregion


        #region Contact
        public async Task<IActionResult> Contact()
        {
            return View();
        }
        #endregion


        #region AboutUs
        public async Task<IActionResult> AboutUs()
        {
            return View();
        }
        #endregion


        #region Thanks
        public async Task<IActionResult> Thanks(string? user_id)
        {
             return View();
        }
        #endregion

        #region Sitemap
        public async Task<IActionResult> sitemap()
        {
            return View();
        }
        #endregion


        #region become-partner
        public async Task<IActionResult> becomepartner()
        {
            return View();
        }
        #endregion


        #region certification
        public async Task<IActionResult> certification()
        {
            return View();
        }
        #endregion


        #region appointment
        public async Task<IActionResult> appointment()
        {
            var search_obj = new dropdown_request_param { mst_key = "GET_STATE_LIST" };
            var StateList = await _getSvc.master_dropdown(search_obj) as List<dropdown_response>;
            ViewBag.StateList = new SelectList(StateList ?? new List<dropdown_response>(), "Value", "Text");

            return View();
        } 
        #endregion


        #region gallery
        public async Task<IActionResult> gallery()
        {
            return View();
        }
        #endregion


        #region track-booking
        public async Task<IActionResult> trackbooking()
        {
            return View();
        }
        #endregion


        #region latest-project
        public async Task<IActionResult> latestproject()
        {
            return View();
        }
        #endregion


        #region current-project
        public async Task<IActionResult> currentproject()
        {
            return View();
        }
        #endregion


        #region project-completed
        public async Task<IActionResult> projectcompleted()
        {
            return View();
        }
        #endregion


        #region upcoming-projects
        public async Task<IActionResult> upcomingprojects()
        {
            return View();
        }
        #endregion



        #region the-city-capital-project
        public async Task<IActionResult> citycapitalproject()
        {
            return View();
        }
        #endregion


        #region terms-and-condition
        public async Task<IActionResult> termsandcondition()
        {
            return View();
        }
        #endregion


        #region privacy-policy
        public async Task<IActionResult> privacypolicy()
        {
            return View();
        }
        #endregion


        #region disclaimer
        public async Task<IActionResult> disclaimer()
        {
            return View();
        }
        #endregion


        #region refund-policy
        public async Task<IActionResult> refundpolicy()
        {
            return View();
        }
        #endregion



        #region Products
        public async Task<IActionResult> Products(int? cat_id, int? sub_cat_id, string? cat_name, string? sub_cat_name)
        {
            // Pass category details to View
            ViewBag.cat_id = cat_id;
            ViewBag.sub_cat_id = sub_cat_id;
            ViewBag.cat_name = cat_name;
            ViewBag.sub_cat_name = sub_cat_name;

            // Define request parameters
            var req = new get_root_product
            {
                seller_uid = SysConstants.DEFAULT_SALLER,
                uid = 0,
                cat_id = cat_id,
                sub_cat_id = sub_cat_id,
                fetch_type = "ROOT"  // Can be changed to "BY_CATEGORY" or "BY_SUBCATEGORY" if needed
            };

            try
            {
                // Call service to get products
                var products = await _getSvc.GetRootProductList(req) ?? new List<ProductViewModel>();
                return View(products);
            }
            catch (Exception ex)
            {
                // Optional: log error
                //_logger.LogError(ex, "Error while fetching product list");

                return View(new List<ProductViewModel>()); // Return empty list on error
            }
        }
        #endregion


        #region Product Detail  
        public async Task<IActionResult> ProdDetail(int? pid, int? size_id, int? color_id)
        {

            get_root_product_detail req = new get_root_product_detail();
            req.seller_uid = SysConstants.DEFAULT_SALLER;
            req.pid = pid;
            req.size_id = size_id;
            req.color_id = color_id;

            var model = await _getSvc.ProdDetail(req);
            model.ImageList = new List<string>();
            model.img1 = "https://localhost:7103/webtemplate/images/product/product-1.jpg";
            model.img2 = "https://localhost:7103/webtemplate/images/product/product-2.jpg";
            model.img3 = "https://localhost:7103/webtemplate/images/product/product-3.jpg";
            model.img4 = "https://localhost:7103/webtemplate/images/product/product-4.jpg";

            if (model.img1 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-1.jpg");
            if (model.img2 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-2.jpg");
            if (model.img3 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-3.jpg");
            if (model.img4 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-4.jpg");
            if (model.img5 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-5.jpg");
            if (model.img6 != "")
                model.ImageList.Add("https://localhost:7103/webtemplate/images/product/product-6.jpg");



            model.Features = new List<string>();
            if (model.t1 != "")
            {
                model.Features.Add(model.t1);
                model.Features.Add(model.d1);
            }
            if (model.t2 != "")
            {
                model.Features.Add(model.t2);
                model.Features.Add(model.d2);
            }
            if (model.t3 != "")
            {
                model.Features.Add(model.t3);
                model.Features.Add(model.d3);
            }
            if (model.t4 != "")
            {
                model.Features.Add(model.t4);
                model.Features.Add(model.d4);
            }
            if (model.t5 != "")
            {
                model.Features.Add(model.t5);
                model.Features.Add(model.d5);
            }
            return View(model);
        }

        #endregion
    }
}

