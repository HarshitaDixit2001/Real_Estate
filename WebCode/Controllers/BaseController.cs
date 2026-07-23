using AppModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using AppServices;
using Microsoft.Extensions.Caching.Memory;
namespace AppWeb.Controllers
{
    public class BaseController : Controller
    {

        #region Constructors  
        private readonly IGetServices _getSvc;
        private readonly IAddServices _addSvc;
        protected readonly IConfiguration _config;
        private readonly IMemoryCache _cache;
        public BaseController(IConfiguration config, IAddServices addServices, IGetServices getSvc, IMemoryCache cache)
        {
            _config = config;
            _getSvc = getSvc;
            _addSvc = addServices;
            _cache = cache;
        }
        #endregion


        protected (bool IsValid, IActionResult Ok) TokenValidate()
        {
            if (Request == null || !Request.Headers.ContainsKey("Authorization"))
            {
                return (false, Ok(new { success = false, token_valid = false, message = "Missing HTTP request or Authorization header.", data = "" }));
            }

            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return (false, Ok(new { success = false, token_valid = false, message = "Invalid Authorization header format.", data = "" }));
            }

            var token = authHeader.Replace("Bearer ", "").Trim();
            var validator = new JwtTokenValidator(_config); // You should implement this
            var isValid = validator.Validate(token);

            if (!isValid)
            {
                return (false, Ok(new { success = false, token_valid = false, message = "Invalid or expired token.", data = "" }));
            }
            return (true, null);
        }



        protected IActionResult? CheckAndLogout() =>
        string.IsNullOrEmpty(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
        ? Redirect(SysConstants.LOGOUT) : null;


        protected IActionResult? RoleWiseLogin(string role) =>
        User.FindFirst("role_name")?.Value != role ? Redirect(SysConstants.LOGOUT) : null;



        public int MenuKey { get; set; }
        public string[] Roles { get; set; }   // 👈 Allowed roles

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            // 🔹 Role check
            //var user = context.HttpContext.User;
            //var role = user.FindFirst("role_name")?.Value;
            //var sub_role = user.FindFirst("sub_role_name")?.Value;
            

            //if (sub_role == "admin_sub_role")
            //{
            //    // 🔹 Menu permission (Sub-Admin / Franchise / User)
            //    var menuKeysClaim = user.Claims.FirstOrDefault(c => c.Type == "menu_keys")?.Value;
            //    if (string.IsNullOrEmpty(menuKeysClaim))
            //    {
            //        context.Result = new RedirectToActionResult("Logout", "Home", null); //return;
            //    }

            //    var allowedMenuKeys = menuKeysClaim.Split(',').Select(int.Parse).ToList();
            //    if (!allowedMenuKeys.Contains(MenuKey))
            //    {
            //        context.Result = new RedirectToActionResult("Logout", "Home", null);
            //    }
            //}

            ViewBag.Token = User?.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.SerialNumber)?.Value;

            GetNum();
            await next();
        }



        public static string? ParseDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return null;

            dateStr = dateStr.Split(' ')[0]; // Removes time part if present

            return DateTime.TryParseExact(dateStr, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MM/dd/yyyy") : null;
        }



        protected void GetNum()
        {
            Random rnd = new Random();
            int num1 = rnd.Next(1, 10);
            int num2 = rnd.Next(1, 10);

            ViewBag.Num1 = num1;
            ViewBag.Num2 = num2;
            ViewBag.Sum = num1 + num2;
        }
    }
}
