using APTHS.Helpers;
using System;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using System.Web.UI;

namespace APTHS
{
    public class Global : HttpApplication
    {

        // =====================================================
        // 🔹 APPLICATION START
        // =====================================================
        protected void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        // =====================================================
        // 🔐 AUTHENTICATION (FormsIdentity hydration)
        // =====================================================
        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Request == null)
                return;

            // Only proceed if ASP.NET thinks user is authenticated
            if (!ctx.Request.IsAuthenticated)
                return;

            HttpCookie authCookie =
                ctx.Request.Cookies[FormsAuthentication.FormsCookieName];

            if (authCookie == null || string.IsNullOrEmpty(authCookie.Value))
                return;

            try
            {
                FormsAuthenticationTicket ticket =
                    FormsAuthentication.Decrypt(authCookie.Value);

                if (ticket == null || ticket.Expired)
                    return;

                // Expected format: memberId|role|jwt
                string[] data = ticket.UserData?.Split('|');
                if (data == null || data.Length != 3)
                    return;

                string role = data[1];

                FormsIdentity identity = new FormsIdentity(ticket);

                GenericPrincipal principal =
                    new GenericPrincipal(identity, new[] { role });

                // 🔑 THIS IS THE KEY LINE
                ctx.User = principal;
            }
            catch
            {
                // Tampered cookie → force logout
                FormsAuthentication.SignOut();
            }
        }

        // =====================================================
        // 🔒 AUTHORIZATION (JWT + ROLE ENFORCEMENT)
        // =====================================================
        protected void Application_AuthorizeRequest(object sender, EventArgs e)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null) return;

            string path =
                ctx.Request.AppRelativeCurrentExecutionFilePath.ToLower();

            if (path == "~/")
            {
                return;
            }


            // 🚫 Allow public pages
            if (path.Contains("login.aspx") ||
                path.Contains("forgotpassword.aspx") ||
                path.Contains("captcha") ||
                path.Contains("errorpages") ||
                path.Contains("signup.aspx") ||
                path.Contains("landingpage.aspx") ||
                path.Contains("reports.aspx") ||
                path.Contains("districtwisehomestaysandbnbs.aspx") ||
                path.Contains("districtwisestatusreport.aspx") ||
                path.Contains("mandalwisehomestaysandbnbs.aspx") ||
                path.Contains("secwisehomestaysandbnbs.aspx") ||
                path.Contains("mandalwisestatusreport.aspx") ||
                path.Contains("secwisestatusreport.aspx")
                )
            {
                return;
            }


            // 🚫 Allow static resources
            if (path.EndsWith(".css") ||
                path.EndsWith(".js") ||
                path.EndsWith(".png") ||
                path.EndsWith(".jpg") ||
                path.EndsWith(".gif") ||
                path.EndsWith(".woff") ||
                path.EndsWith(".woff2"))
                return;

            // 🔐 Centralized security enforcement
            AccessControlHelper.ValidateJwtOnly();
        }

        // =====================================================
        // 🚨 GLOBAL ERROR HANDLING
        // =====================================================
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            ErrorLogger.Log(ex);

            Response.Clear();

            // Dangerous request (XSS / HTML injection)
            if (ex is HttpRequestValidationException)
            {
                FormsAuthentication.SignOut();
                Session.Clear();
                Session.Abandon();

                Server.ClearError();
                Response.Redirect("~/ErrorPages/GenericError.aspx", false);
                return;
            }

            HttpException httpEx = ex as HttpException;
            if (httpEx != null)
            {
                int code = httpEx.GetHttpCode();
                Server.ClearError();

                if (code == 404)
                {
                    Response.Redirect("~/ErrorPages/NotFound.aspx", false);
                    return;
                }
                if (code == 500)
                {
                    Response.Redirect("~/ErrorPages/ServerError.aspx", false);
                    return;
                }
            }

            Server.ClearError();
            Response.Redirect("~/ErrorPages/GenericError.aspx", false);
        }

       
        protected void Application_EndRequest(object sender, EventArgs e)
        {
            try
            {
                // 🚫 Do NOT touch headers if response already started
                if (Response.HeadersWritten)
                    return;

                // 🚫 Skip for file downloads
                if (Response.ContentType != null &&
                    Response.ContentType.Contains("application/vnd"))
                    return;

                if (Context?.User?.Identity?.IsAuthenticated == true)
                {
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.Cache.SetNoStore();
                    Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));

                    Response.Headers["Pragma"] = "no-cache";
                }
            }
            catch
            {
                // NEVER throw from Global.asax
            }
        }

    }
}
