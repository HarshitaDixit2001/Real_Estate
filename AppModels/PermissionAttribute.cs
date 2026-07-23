using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters; 
namespace AppModels
{

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class PermissionAttribute : ActionFilterAttribute
    {
        public int? MenuKey { get; set; }   // Page/Menu key

        public override void OnActionExecuting(ActionExecutingContext context)
        { 
            // 🔴 Not logged in
            //if (user?.Identity == null || !user.Identity.IsAuthenticated)
            //{
            //    context.Result = new RedirectToActionResult("Login", "Home", null);
            //    return;
            //}
            var user = context.HttpContext.User;
            var role = user.FindFirst("role_name")?.Value;
            var subRole = user.FindFirst("sub_role_name")?.Value;

            // 🔓 ADMIN → Full access
            if (role == "admin_role")
            {
                base.OnActionExecuting(context);
                return;
            }

            // 🔐 ONLY Sub Admin needs authorization
            if (subRole == "admin_sub_role" && MenuKey.HasValue)
            {
                var menuKeysClaim = user.FindFirst("menu_keys")?.Value;

                if (string.IsNullOrEmpty(menuKeysClaim))
                {
                    context.Result = new ForbidResult();
                    return;
                }

                var allowedMenuKeys = menuKeysClaim
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                if (!allowedMenuKeys.Contains(MenuKey.Value))
                {
                    context.Result = new ForbidResult(); // 🚫 Unauthorized
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
     
}
