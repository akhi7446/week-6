using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net.Http.Headers;
using System.Text;

namespace DeptApi.Security
{
    /// <summary>
    /// BasicAuth for simple demo purposes only.
    /// GET is open; POST/PUT/DELETE require admin/Admin@1234 on decorated actions.
    /// </summary>
    public class BasicAuthAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            try
            {
                var header = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
                if (string.IsNullOrWhiteSpace(header))
                {
                    Challenge(context);
                    return;
                }

                var parsed = AuthenticationHeaderValue.Parse(header);
                if (!"Basic".Equals(parsed.Scheme, StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(parsed.Parameter))
                {
                    Challenge(context);
                    return;
                }

                var raw = Encoding.UTF8.GetString(Convert.FromBase64String(parsed.Parameter));
                var parts = raw.Split(':', 2);
                if (parts.Length != 2)
                {
                    Challenge(context);
                    return;
                }

                var username = parts[0];
                var password = parts[1];

                if (username == "admin" && password == "Admin@1234")
                {
                    // Authorized
                    return;
                }

                Challenge(context);
            }
            catch
            {
                Challenge(context);
            }
        }

        private static void Challenge(AuthorizationFilterContext context)
        {
            context.HttpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"DeptApi\"";
            context.Result = new UnauthorizedResult();
        }
    }
}
