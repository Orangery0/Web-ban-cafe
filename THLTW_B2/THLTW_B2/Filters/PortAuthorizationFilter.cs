using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Threading.Tasks;

namespace THLTW_B2.Filters
{
    public class PortAuthorizationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var request = context.HttpContext.Request;
            var port = request.Host.Port ?? 80;
            var user = context.HttpContext.User;

            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // Allow Razor Pages (Identity login, register, logout, etc.) to load on all ports
            if (string.IsNullOrEmpty(controllerName))
            {
                await next();
                return;
            }

            // Exclude the AccessDenied page from authorization checks to prevent redirect loops
            if (controllerName == "Home" && actionName == "AccessDenied")
            {
                await next();
                return;
            }

            // Allow Index action on ports 5155 and 5156 so they can redirect to registration page
            if (controllerName == "Home" && actionName == "Index" && (port == 5155 || port == 5156))
            {
                await next();
                return;
            }

            // Block MVC controllers on Ports 5155 and 5156 (only allow Razor Pages registration flow)
            if (port == 5155 || port == 5156)
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                return;
            }

            // 1. MEMBER WEB PORT (5152)
            if (port == 5152)
            {
                // Member web only allows Home, Product (read-only), Cart, and Profile
                var allowedControllers = new[] { "Home", "Product", "Cart", "Profile" };

                if (controllerName == "Product")
                {
                    if (actionName != "Index" && actionName != "Display" && actionName != "Details")
                    {
                        context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                        return;
                    }
                }
                else if (Array.IndexOf(allowedControllers, controllerName) < 0)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }
            }
            // 2. ADMIN WEB PORT (5153)
            else if (port == 5153)
            {
                // Admin web requires the user to be authenticated and in the Admin role
                if (!user.Identity.IsAuthenticated || !user.IsInRole("Admin"))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }

                // Admins on port 5153 shouldn't have access to customer cart page (separate concerns)
                if (controllerName == "Cart")
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }
            }
            // 3. STAFF / EMPLOYEE WEB PORT (5154)
            else if (port == 5154)
            {
                // Staff web requires the user to be authenticated and in the Staff or Admin role
                if (!user.Identity.IsAuthenticated || (!user.IsInRole("Staff") && !user.IsInRole("Admin")))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }

                // Staff can only access OrderManager, Profile, and Home
                var allowedControllers = new[] { "OrderManager", "Profile", "Home" };
                if (Array.IndexOf(allowedControllers, controllerName) < 0)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }

                // Staff cannot delete orders (only Admin can delete orders)
                if (controllerName == "OrderManager" && actionName == "Delete" && !user.IsInRole("Admin"))
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                    return;
                }
            }

            await next();
        }
    }
}
