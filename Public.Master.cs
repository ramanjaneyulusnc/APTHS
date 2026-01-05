using System;
using System.Web;

namespace APTHS
{
    public partial class Public : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // ***********************************************
            // 🚫 Step 0: Disable Browser Cache (Fix CWE-525)
            // ***********************************************
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            Response.Headers.Add("Cache-Control", "no-cache, no-store, must-revalidate, max-age=0, s-maxage=0");
            Response.Headers.Add("Pragma", "no-cache");
            Response.Headers.Add("Expires", "0");
        }
    }
}