using APTHS.Helpers;
using System;
using System.Web;

namespace APTHS
{
    public class CaptchaHandler : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            try
            {
                string code = context.Request.QueryString["code"];
                if (string.IsNullOrEmpty(code))
                {
                    context.Response.StatusCode = 400;
                    context.Response.Write("Captcha code missing.");
                    return;
                }

                byte[] imgBytes = CaptchaGenerator.GenerateCaptchaImage(code);
                context.Response.ContentType = "image/png";
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                context.Response.BinaryWrite(imgBytes);
            }
            catch(Exception ex)
            {
                ErrorLogger.Log(ex);
                context.Response.StatusCode = 500;
                context.Response.Write("Error generating captcha.");
            }
        }

        public bool IsReusable => false;
    }
}