using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace THLTW_B2.Filters
{
    public class PortBasedCookieManager : ICookieManager
    {
        private readonly ICookieManager _cookieManager = new ChunkingCookieManager();

        public string GetRequestCookie(HttpContext context, string key)
        {
            key = AddPortToKey(context, key);
            return _cookieManager.GetRequestCookie(context, key);
        }

        public void AppendResponseCookie(HttpContext context, string key, string value, CookieOptions options)
        {
            key = AddPortToKey(context, key);
            _cookieManager.AppendResponseCookie(context, key, value, options);
        }

        public void DeleteCookie(HttpContext context, string key, CookieOptions options)
        {
            key = AddPortToKey(context, key);
            _cookieManager.DeleteCookie(context, key, options);
        }

        private static string AddPortToKey(HttpContext context, string key)
        {
            if (key.StartsWith(".AspNetCore.Identity"))
            {
                var port = context.Request.Host.Port ?? 80;
                return $"{key}_{port}";
            }
            return key;
        }
    }
}
