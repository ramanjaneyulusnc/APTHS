using APTHS.AppCode.Security;
using APTHS.DAL;
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace WebApplication27
{
    public partial class SiteMaster : MasterPage
    {
        #region Golabal Variable
        LoginDAL loginDAL = new LoginDAL();
        #endregion
        #region Events


        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    // ***********************************************
        //    // 🚫 Step 0: Disable Browser Cache (Fix CWE-525)
        //    // ***********************************************
        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //    Response.Cache.SetNoStore();
        //    Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        //    Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

        //    Response.Headers.Add("Cache-Control", "no-cache, no-store, must-revalidate, max-age=0, s-maxage=0");
        //    Response.Headers.Add("Pragma", "no-cache");
        //    Response.Headers.Add("Expires", "0");
        //    if (!IsPostBack)
        //    {
        //        try
        //        {
        //            // 🚫 Step 0: Skip validation for Login and public pages
        //            string path = Request.Path.ToLower();
        //            if (path.Contains("login.aspx") || path.Contains("forgotpassword.aspx"))
        //                return;

        //            // ✅ Step 1: Validate JWT Token (session concurrency check)
        //            string token = Request.Cookies["JWTToken"]?.Value;
        //            if (string.IsNullOrEmpty(token))
        //            {
        //                ForceLogout("SessionExpired");
        //                return;
        //            }

        //            bool isActive = loginDAL.IsTokenActive(token);

        //            if (!isActive)
        //            {
        //                // Token no longer active → terminate session
        //                ForceLogout("SessionExpired");
        //                return;
        //            }




        //            // ✅ Step 2: Check user authentication and show menu based on role
        //            if (Context.User != null && Context.User.Identity.IsAuthenticated)
        //            {
        //                string userName = Context.User.Identity.Name;

        //                // 🏠 Homestay / B&B
        //                if (Roles.IsUserInRole(userName, "Homestay") ||Roles.IsUserInRole(userName, "B&B"))


        //                {
        //                    Dashboard.Visible = true;
        //                    Registration.Visible =  MyList.Visible = true;/* RejectDetails.Visible =*/
        //                }

        //                // 🔍 SP Verification
        //                if (Roles.IsUserInRole(userName, "SP"))
        //                {
        //                    SpDashboard.Visible = verification.Visible = SPVerificationPropertyDetails.Visible = true;
        //                    lnkProfile.Visible = true;
        //                }

        //                // 🏢 DTO Verification
        //                if (Roles.IsUserInRole(userName, "DTO"))
        //                {
        //                    DtoDashboard.Visible = verificationDTO.Visible = DTOVerificationPropertyDetails.Visible = true;
        //                    lnkProfile.Visible = true;
        //                }

        //                // 🏛 DLC Verification
        //                if (Roles.IsUserInRole(userName, "DLC"))
        //                {
        //                    DlcDashboard.Visible = verificationDLC.Visible = DLCVerificationPropertyDetails.Visible = true;
        //                    lnkProfile.Visible = true;
        //                }

        //                // 🧑‍💼 CEO
        //                if (Roles.IsUserInRole(userName, "CEO"))
        //                {
        //                    CEODashboard.Visible = CEOView.Visible = true;
        //                    lnkProfile.Visible = true;
        //                }

        //                // 🔧 Admin
        //                if (Roles.IsUserInRole(userName, "Admin"))
        //                {
        //                    lnkAdminDashBoard.Visible = true;
        //                    lnkAdminManageUser.Visible = true;
        //                    lnkadminManagePlans.Visible = true;
        //                    lnkadminManageNotification.Visible = true;
        //                    CEOView.Visible = true;

        //                }

        //                // ✅ Show last login info
        //                ShowLastLogin(userName);
        //            }
        //            else
        //            {
        //                HideAllMenus();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            System.Diagnostics.Debug.WriteLine("MasterPage validation failed: " + ex.Message);
        //            ForceLogout("Error");
        //        }
        //    }
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    // 🚫 Skip public pages
                    string path = Request.Path.ToLower();
                    if (path.Contains("login.aspx") || path.Contains("forgotpassword.aspx"))
                    {
                        HideAllMenus();
                        return;
                    }

                    // 🔐 ONLY check Forms Authentication (NO JWT HERE)
                    if (Context.User == null || !Context.User.Identity.IsAuthenticated)
                    {
                        HideAllMenus();
                        return;
                    }

                    string userName = Context.User.Identity.Name;

                    // =========================
                    // ROLE-BASED MENU VISIBILITY
                    // =========================

                    // 🏠 Homestay / B&B
                    if (Roles.IsUserInRole(userName, "Homestay") ||
                        Roles.IsUserInRole(userName, "B&B"))
                    {
                        Dashboard.Visible = true;
                        Registration.Visible = true;
                        MyList.Visible = true;
                    }

                    // 🔍 SP
                    if (Roles.IsUserInRole(userName, "SP"))
                    {
                        SpDashboard.Visible = true;
                        verification.Visible = true;
                        SPVerificationPropertyDetails.Visible = true;
                        lnkProfile.Visible = true;
                    }

                    // 🏢 DTO
                    if (Roles.IsUserInRole(userName, "DTO"))
                    {
                        DtoDashboard.Visible = true;
                        verificationDTO.Visible = true;
                        DTOVerificationPropertyDetails.Visible = true;
                        lnkProfile.Visible = true;
                    }

                    // 🏛 DLC
                    if (Roles.IsUserInRole(userName, "DLC"))
                    {
                        DlcDashboard.Visible = true;
                        verificationDLC.Visible = true;
                        DLCVerificationPropertyDetails.Visible = true;
                        lnkProfile.Visible = true;
                    }

                    // 🧑‍💼 CEO
                    if (Roles.IsUserInRole(userName, "CEO"))
                    {
                        CEODashboard.Visible = true;
                        CEOView.Visible = true;
                        lnkProfile.Visible = true;
                    }

                    // 🔧 Admin
                    if (Roles.IsUserInRole(userName, "Admin"))
                    {
                        lnkAdminDashBoard.Visible = true;
                        lnkAdminManageUser.Visible = true;
                        lnkadminManagePlans.Visible = true;
                        lnkadminManageNotification.Visible = true;
                        CEOView.Visible = false;
                    }

                    // ℹ️ Last login info
                    ShowLastLogin(userName);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("MasterPage load failed: " + ex.Message);
                    HideAllMenus();
                }
            }
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // 1️⃣ Business logging ONLY (no security here)
            try
            {
                string userName = Context.User?.Identity?.Name ?? "Unknown";
                loginDAL.UpdateLogoutTime(userName, userName);
            }
            catch
            {
                // never block logout
            }

            // 2️⃣ Centralized logout (ONE LINE)
            if (this.Page is SecureBasePage securePage)
            {
                securePage.ForceLogout();   // 🔥 ALL cleanup happens here
                return;
            }

            // 3️⃣ Fallback (very rare – unsecured page)
            FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ChangePassword.aspx", false);
            Context.ApplicationInstance.CompleteRequest();   // <<< Required

        }
        #endregion
        #region Helper Methods
        private void ShowLastLogin(string userName)
        {
            try
            {
                MembershipUser user = Membership.GetUser(userName);
                if (user == null) return;

                Guid membershipUserId = (Guid)user.ProviderUserKey;
                var lastLogin = loginDAL.GetLastLogin(membershipUserId);
                string[] roles = Roles.GetRolesForUser(userName);
                string roleName = roles.Length > 0 ? roles[0] : "User";
                var displayUserName = loginDAL.GetUserDisplayNameByRole(roleName, userName);
                if (lastLogin != null)
                {
                    lblUserName.Text = displayUserName;
                    lblLastLogin.Text = $" {lastLogin.LoginTime.ToLocalTime():dd-MMM-yyyy hh:mm tt}";
                }
                else
                {
                    lblUserName.Text = displayUserName;
                    lblLastLogin.Text = $"First login or no history found.";
                }
            }
            catch (Exception ex)
            {
                lblLastLogin.Text = "Error loading last login." + ex.Message;
            }
        }
        private void HideAllMenus()
        {
            Dashboard.Visible = false;
            Registration.Visible = false;
            RejectDetails.Visible = false;
            MyList.Visible = false;
            verification.Visible = false;
            verificationDTO.Visible = false;
            verificationDLC.Visible = false;
            SpDashboard.Visible = false;
            DtoDashboard.Visible = false;
            DlcDashboard.Visible = false;
            CEODashboard.Visible = false;
            CEOView.Visible = false;
            lnkAdminDashBoard.Visible = false;
            lnkAdminManageUser.Visible = false;
            lnkadminManagePlans.Visible = false;
            lnkadminManageNotification.Visible = false;

        }
        #endregion
    }
}