using APTHS.DAL;
using APTHS.Helpers;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace APTHS
{
    public partial class Login : System.Web.UI.Page
    {
        #region Golbal Variable
        LoginDAL loginDAL = new LoginDAL();
        #endregion
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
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
                if (!IsPostBack)
                {
                    // DON'T clear session here — we store encryption keys in session for client-side encryption
                    // Sign out existing auth user (safe)
                    FormsAuthentication.SignOut();

                    // Clear auth cookie only (not entire session)
                    if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
                    {
                        HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
                        cookie.Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies.Add(cookie);
                    }

                    // Generate initial captcha (session-less)
                    string captcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = captcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={captcha}&rnd={Guid.NewGuid()}";

                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                AlertHelper.ShowError(this, "Error", "An unexpected error occurred. Please try again later.");
            }
        }
        //protected void btnLogin1_Click(object sender, EventArgs e)
        //{
        //    lblMessage.Text = "";
        //    try
        //    {
        //        string userName = txtUserIdentifier.Text.Trim();
        //        string passwordPayload = txtPassword.Text.Trim();
        //        string captcha = txtCaptcha.Text.Trim();

        //        // Step 0: Injection Check
        //        if (HasFormulaInjection(userName, passwordPayload, captcha))
        //        {
        //            lblMessage.Text = "Invalid characters detected in input.";
        //            return;
        //        }

        //        // Step 1: Required Fields
        //        if (!ValidationHelper.IsRequired(userName))
        //        {
        //            lblMessage.Text = "User Name is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(passwordPayload))
        //        {
        //            lblMessage.Text = "Password is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(captcha))
        //        {
        //            lblMessage.Text = "CAPTCHA is required.";
        //            return;
        //        }

        //        // Step 2: Password Decrypt
        //        string plainPassword = DecryptPasswordPayload(passwordPayload);
        //        if (string.IsNullOrEmpty(plainPassword))
        //        {
        //            lblMessage.Text = "Security error. Please refresh and try again.";
        //            return;
        //        }

        //        // Step 3: Password Length
        //        if (plainPassword.Length < 6)
        //        {
        //            lblMessage.Text = "Password must be 6+ characters.";
        //            return;
        //        }

        //        // Step 4: CAPTCHA Validation
        //        if (!string.Equals(txtCaptcha.Text.Trim(),
        //                           hfCaptcha.Value.Trim(),
        //                           StringComparison.OrdinalIgnoreCase))
        //        {
        //            lblMessage.Text = "Invalid CAPTCHA.";
        //            txtCaptcha.Text = "";

        //            string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
        //            hfCaptcha.Value = newCaptcha;
        //            imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
        //            return;
        //        }

        //        // Step 5: Membership Validation
        //        MembershipUser user = Membership.GetUser(userName);
        //        if (user != null && Membership.ValidateUser(userName, plainPassword))
        //        {
        //            Guid memberId = (Guid)user.ProviderUserKey;

        //            // ------------------ IMPORTANT ORDER ------------------
        //            // 1. Terminate old active DB sessions
        //            loginDAL.TerminateActiveSessions(memberId);

        //            // 2. Regenerate ASP.NET Session ID (Fixation Protection)
        //            string newSessionId = Session.SessionID;
        //            try
        //            {
        //                var manager = new SessionIDManager();
        //                string newId = manager.CreateSessionID(Context);
        //                bool redirected = false;
        //                bool isAdded = false;
        //                manager.SaveSessionID(Context, newId, out redirected, out isAdded);

        //                newSessionId = newId;
        //            }
        //            catch (Exception exRegen)
        //            {
        //                ErrorLogger.Log(exRegen);
        //                newSessionId = Session.SessionID;
        //            }
        //            // ------------------------------------------------------

        //            // 3. Set Auth Cookie
        //            FormsAuthentication.SetAuthCookie(userName, false);

        //            // 4. Get Role
        //            string[] roles = Roles.GetRolesForUser(userName);
        //            string roleName = roles.Length > 0 ? roles[0] : "User";

        //            // 5. Generate JWT Token
        //            string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);

        //            HttpCookie jwtCookie = new HttpCookie("JWTToken", jwtToken)
        //            {
        //                HttpOnly = true,
        //                Secure = Request.IsSecureConnection,
        //                Expires = DateTime.Now.AddMinutes(60)
        //            };
        //            Response.Cookies.Add(jwtCookie);

        //            // 6. Capture Device Info
        //            string ip = Request.UserHostAddress;
        //            string browser = $"{Request.Browser.Browser} {Request.Browser.Version}";
        //            string os = Request.UserAgent;
        //            string deviceInfo = Request.UserAgent;

        //            // 7. Insert Login Record WITH NEW SESSION ID
        //            int loginId = loginDAL.InsertLogin(
        //                membershipUserId: memberId,
        //                ipAddress: ip,
        //                deviceInfo: deviceInfo,
        //                browserName: browser,
        //                operatingSystem: os,
        //                geoLocation: null,
        //                loginStatus: "Active",
        //                loginType: "Manual",
        //                sessionId: newSessionId,     // <<< VERY IMPORTANT
        //                tokenId: jwtToken,
        //                remarks: "User logged in successfully",
        //                createdBy: userName
        //            );

        //            Session["LoginHistoryId"] = loginId;
        //            Session["SessionID"] = newSessionId;
        //            Session["MemberId"] = memberId;

        //            // 8. Redirect User
        //            RedirectUserBasedOnRole(userName);
        //        }
        //        else
        //        {
        //            lblMessage.Text = "Invalid username or password.";
        //            txtCaptcha.Text = "";

        //            string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
        //            hfCaptcha.Value = newCaptcha;
        //            imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogger.Log(ex);
        //        lblMessage.Text = "Unexpected error occurred.";
        //    }
        //}

        private void SetAuthCookieSafe(string userName)
        {
            // Create Forms Authentication ticket
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                version: 1,
                name: userName,
                issueDate: DateTime.Now,
                expiration: DateTime.Now.AddMinutes(60), // same as JWT expiry
                isPersistent: false,
                userData: string.Empty,
                cookiePath: FormsAuthentication.FormsCookiePath
            );

            // Encrypt the ticket
            string encryptedTicket = FormsAuthentication.Encrypt(ticket);

            // Create auth cookie
            HttpCookie authCookie = new HttpCookie(
                FormsAuthentication.FormsCookieName,
                encryptedTicket
            )
            {
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                Expires = ticket.Expiration
            };

            Response.Cookies.Add(authCookie);
        }
        protected void btnLogin4_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            try
            {
                string userName = txtUserIdentifier.Text.Trim();
                string passwordPayload = txtPassword.Text.Trim();
                string captcha = txtCaptcha.Text.Trim();

                // 1️⃣ Mandatory validation
                if (!ValidationHelper.IsRequired(userName) ||
                    !ValidationHelper.IsRequired(passwordPayload) ||
                    !ValidationHelper.IsRequired(captcha))
                {
                    lblMessage.Text = "All fields are required.";
                    return;
                }

                // 2️⃣ Input safety
                if (GlobalInputValidator.IsUnsafeInput(userName) ||
                    GlobalInputValidator.IsUnsafeInput(captcha))
                {
                    lblMessage.Text = "Invalid characters detected.";
                    return;
                }

                // 3️⃣ CAPTCHA validation
                if (!string.Equals(captcha, hfCaptcha.Value, StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Invalid CAPTCHA.";
                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                // 4️⃣ Password decrypt
                string plainPassword = DecryptPasswordPayload(passwordPayload);
                plainPassword = DecryptPasswordPayload(plainPassword);
                if (string.IsNullOrEmpty(plainPassword) || plainPassword.Length < 6)
                {
                    lblMessage.Text = "Invalid password.";
                    return;
                }

                // 5️⃣ Membership validation
                MembershipUser user = Membership.GetUser(userName);
                if (user == null || !Membership.ValidateUser(userName, plainPassword))
                {
                    lblMessage.Text = "Invalid username or password.";
                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                Guid memberId = (Guid)user.ProviderUserKey;

                // 6️⃣ Terminate old DB sessions (concurrent login protection)
                loginDAL.TerminateActiveSessions(memberId);

                // 7️⃣ Resolve role
                string[] roles = Roles.GetRolesForUser(userName);
                string roleName = roles.Length > 0 ? roles[0] : "User";

                // =====================================================
                // 🔑 JWT TOKEN (ONLY FOR API / AJAX)
                // =====================================================
                string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);

                HttpCookie jwtCookie = new HttpCookie("JWTToken", jwtToken)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Expires = DateTime.Now.AddMinutes(60)
                };
                Response.Cookies.Add(jwtCookie);


                // =====================================================
                // 🔐 FORMS AUTHENTICATION (PRIMARY AUTH)
                // =====================================================
                string userData = memberId + "|" + roleName+"|"+ jwtToken;

                FormsAuthenticationTicket ticket =
                    new FormsAuthenticationTicket(
                        1,
                        userName,
                        DateTime.Now,
                        DateTime.Now.AddMinutes(60),
                        false, // 🔥 NON-PERSISTENT (browser close = logout)
                        userData,
                        FormsAuthentication.FormsCookiePath
                    );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie =
                    new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                    {
                        HttpOnly = true,
                        Secure = Request.IsSecureConnection,
                        SameSite = SameSiteMode.Strict
                        // ❌ Do NOT set Expires
                    };

                Response.Cookies.Add(authCookie);

                // =====================================================
                // 🔁 SESSION FIXATION PROTECTION (SAFE ROTATION)
                // =====================================================
                try
                {
                    var manager = new SessionIDManager();
                    string newSessionId = manager.CreateSessionID(Context);

                    bool redirected = false;
                    bool cookieAdded = false;
                    manager.SaveSessionID(Context, newSessionId, out redirected, out cookieAdded);

                    // Optional (non-auth use only)
                    Session["RotatedSessionID"] = newSessionId;
                }
                catch (Exception ex)
                {
                    // Do not block login if rotation fails
                    ErrorLogger.Log(ex);
                }

                

                // =====================================================
                // 📋 LOGIN HISTORY (SESSION NOT USED FOR AUTH)
                // =====================================================
                int loginId = loginDAL.InsertLogin(
                    membershipUserId: memberId,
                    ipAddress: Request.UserHostAddress,
                    deviceInfo: Request.UserAgent,
                    browserName: $"{Request.Browser.Browser} {Request.Browser.Version}",
                    operatingSystem: Request.UserAgent,
                    geoLocation: null,
                    loginStatus: "Active",
                    loginType: "Manual",
                    sessionId: null, // 🔥 auth does NOT depend on session
                    tokenId: jwtToken,
                    remarks: "User logged in successfully",
                    createdBy: userName
                );

                // Optional session (non-auth data only)
                Session["LoginHistoryId"] = loginId;

                // 8️⃣ Redirect based on role
                RedirectUserBasedOnRole(userName);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblMessage.Text = "Unexpected error occurred.";
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            try
            {
                string userName = txtUserIdentifier.Text.Trim();
                string passwordPayload = txtPassword.Text.Trim();
                string captcha = txtCaptcha.Text.Trim();

                // 1️⃣ Mandatory validation
                if (!ValidationHelper.IsRequired(userName) ||
                    !ValidationHelper.IsRequired(passwordPayload) ||
                    !ValidationHelper.IsRequired(captcha))
                {
                    lblMessage.Text = "All fields are required.";
                    return;
                }

                // 2️⃣ Input safety
                if (GlobalInputValidator.IsUnsafeInput(userName) ||
                    GlobalInputValidator.IsUnsafeInput(captcha))
                {
                    lblMessage.Text = "Invalid characters detected.";
                    return;
                }

                // 3️⃣ CAPTCHA validation
                if (!string.Equals(captcha, hfCaptcha.Value, StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text = "Invalid CAPTCHA.";
                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                // 4️⃣ Password decrypt
                string plainPassword = DecryptPasswordPayload(passwordPayload);
                plainPassword = DecryptPasswordPayload(plainPassword);

                if (string.IsNullOrEmpty(plainPassword) || plainPassword.Length < 6)
                {
                    lblMessage.Text = "Invalid password.";
                    return;
                }

                // 5️⃣ Membership validation
                MembershipUser user = Membership.GetUser(userName);
                if (user == null || !Membership.ValidateUser(userName, plainPassword))
                {
                    lblMessage.Text = "Invalid username or password.";
                    return;
                }

                Guid memberId = (Guid)user.ProviderUserKey;

                // 6️⃣ Terminate old sessions
                loginDAL.TerminateActiveSessions(memberId);

                // 7️⃣ Resolve role
                string[] roles = Roles.GetRolesForUser(userName);
                string roleName = roles.Length > 0 ? roles[0] : "User";

                // =====================================================
                // 🔑 JWT TOKEN
                // =====================================================
                string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);

                Response.Cookies.Add(new HttpCookie("JWTToken", jwtToken)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Expires = DateTime.Now.AddMinutes(60)
                });

                // =====================================================
                // 🔐 FORMS AUTH (PRIMARY)
                // =====================================================
                string userData = memberId + "|" + roleName + "|" + jwtToken;

                FormsAuthenticationTicket ticket =
                    new FormsAuthenticationTicket(
                        1,
                        userName,
                        DateTime.Now,
                        DateTime.Now.AddMinutes(60),
                        false,
                        userData,
                        FormsAuthentication.FormsCookiePath
                    );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie =
                    new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                    {
                        HttpOnly = true,
                        Secure = Request.IsSecureConnection,
                        SameSite = SameSiteMode.Lax,                 // ✅ FIX
                Path = FormsAuthentication.FormsCookiePath   // ✅ MUST
            };

                Response.Cookies.Add(authCookie);

                // =====================================================
                // 📋 LOGIN HISTORY (non-auth)
                // =====================================================
                int loginId = loginDAL.InsertLogin(
                    membershipUserId: memberId,
                    ipAddress: Request.UserHostAddress,
                    deviceInfo: Request.UserAgent,
                    browserName: $"{Request.Browser.Browser} {Request.Browser.Version}",
                    operatingSystem: Request.UserAgent,
                    geoLocation: null,
                    loginStatus: "Active",
                    loginType: "Manual",
                    sessionId: null,
                    tokenId: jwtToken,
                    remarks: "User logged in successfully",
                    createdBy: userName
                );

                Session["LoginHistoryId"] = loginId;

                // 8️⃣ Redirect
                RedirectUserBasedOnRole(userName);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblMessage.Text = "Unexpected error occurred.";
            }
        }

        protected void btnLogin3_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            //EXCEPTION HANDLING
            try
            {
                string userName = txtUserIdentifier.Text.Trim();
                string passwordPayload = txtPassword.Text.Trim();
                string captcha = txtCaptcha.Text.Trim();

                //1 check Mandatory 
                // Step 1: Required Fields
                if (!ValidationHelper.IsRequired(userName))
                {
                    lblMessage.Text = "User Name is required.";
                    return;
                }
                if (!ValidationHelper.IsRequired(passwordPayload))
                {
                    lblMessage.Text = "Password is required.";
                    return;
                }
                if (!ValidationHelper.IsRequired(captcha))
                {
                    lblMessage.Text = "CAPTCHA is required.";
                    return;
                }

                //2.Check Formaula and 
                if (GlobalInputValidator.IsUnsafeInput(userName))
                {
                    lblMessage.Text = "Remarks contain invalid or unsafe characters.";
                    return;
                }
                if (GlobalInputValidator.IsUnsafeInput(captcha))
                {
                    lblMessage.Text = "Remarks contain invalid or unsafe characters.";
                    return;
                }
                // Step 2: Password Decrypt
                string plainPassword = DecryptPasswordPayload(passwordPayload);
                plainPassword = DecryptPasswordPayload(plainPassword);

                if (string.IsNullOrEmpty(plainPassword))
                {
                    lblMessage.Text = "Security error. Please refresh and try again.";
                    return;
                }
                if (GlobalInputValidator.IsUnsafeInput(plainPassword))
                {
                    lblMessage.Text = "Remarks contain invalid or unsafe characters.";
                    return;
                }
                // Step 3: Password Length
                if (plainPassword.Length < 6)
                {
                    lblMessage.Text = "Password must be 6+ characters.";
                    return;
                }

                // Step 4: CAPTCHA Validation
                if (!string.Equals(txtCaptcha.Text.Trim(), hfCaptcha.Value.Trim()))
                {
                    lblMessage.Text = "Invalid CAPTCHA.";
                    txtCaptcha.Text = "";

                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                // Step 5: Membership Validation
                MembershipUser user = Membership.GetUser(userName);
                if (user != null && Membership.ValidateUser(userName, plainPassword))
                {
                    Guid memberId = (Guid)user.ProviderUserKey;
                    // 1️⃣ Terminate old sessions
                    loginDAL.TerminateActiveSessions(memberId);

                    // 2️⃣ SET FORMS AUTH COOKIE (HERE)
                    SetAuthCookieSafe(userName);


                    // ❌ REMOVE THIS ENTIRE BLOCK (CAUSES SESSION NULL)
                    // var manager = new SessionIDManager(); ...

                    // 2. Set Auth Cookie
                    //FormsAuthentication.SetAuthCookie(userName, false);

                    // 3. Resolve User Role
                    string[] roles = Roles.GetRolesForUser(userName);
                    string roleName = roles.Length > 0 ? roles[0] : "User";

                    // 4. Store essential values in Session (must be BEFORE redirect)
                    Session["UserName"] = userName;
                    Session["Role"] = roleName;
                    Session["MemberId"] = memberId;

                    // 5. Generate JWT Token
                    string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);
                    Session["jwtToken"] = jwtToken;

                    HttpCookie jwtCookie = new HttpCookie("JWTToken", jwtToken)
                    {
                        HttpOnly = true,
                        Secure = Request.IsSecureConnection,
                        Expires = DateTime.Now.AddMinutes(60)
                    };
                    Response.Cookies.Add(jwtCookie);

                    // 6. Capture Device Info
                    string ip = Request.UserHostAddress;
                    string browser = $"{Request.Browser.Browser} {Request.Browser.Version}";
                    string os = Request.UserAgent;

                    // 7. Insert Login Record (use current Session.SessionID)
                    int loginId = loginDAL.InsertLogin(
                        membershipUserId: memberId,
                        ipAddress: ip,
                        deviceInfo: os,
                        browserName: browser,
                        operatingSystem: os,
                        geoLocation: null,
                        loginStatus: "Active",
                        loginType: "Manual",
                        sessionId: Session.SessionID,
                        tokenId: jwtToken,
                        remarks: "User logged in successfully",
                        createdBy: userName
                    );

                    Session["LoginHistoryId"] = loginId;

                    // 8. Redirect User
                    RedirectUserBasedOnRole(userName);
                }
                else
                {
                    lblMessage.Text = "Invalid username or password.";
                    txtCaptcha.Text = "";

                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblMessage.Text = "Unexpected error occurred.";
            }
        }
        //protected void btnLogin2_Click(object sender, EventArgs e)
        //{
        //    lblMessage.Text = "";
        //    try
        //    {
        //        string userName = txtUserIdentifier.Text.Trim();
        //        string passwordPayload = txtPassword.Text.Trim();
        //        string captcha = txtCaptcha.Text.Trim();

        //        // Step 0: Basic injection check
        //        if (HasFormulaInjection(userName, passwordPayload, captcha))
        //        {
        //            lblMessage.Text = "Invalid characters detected in input fields.";
        //            return;
        //        }

        //        // Step 1: Required Field Checks
        //        if (!ValidationHelper.IsRequired(userName))
        //        {
        //            lblMessage.Text = "User Name is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(passwordPayload))
        //        {
        //            lblMessage.Text = "Password is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(captcha))
        //        {
        //            lblMessage.Text = "CAPTCHA is required.";
        //            return;
        //        }

        //        // Step 2: Decrypt Password
        //        string plainPassword = DecryptPasswordPayload(passwordPayload);
        //        if (string.IsNullOrEmpty(plainPassword))
        //        {
        //            lblMessage.Text = "Security error. Please refresh the page and try again.";
        //            return;
        //        }

        //        // Step 3: Password Policy Check
        //        if (plainPassword.Length < 6)
        //        {
        //            lblMessage.Text = "Password must be at least 6 characters.";
        //            return;
        //        }

        //        // Step 4: CAPTCHA Validation (session-less)
        //        if (!string.Equals(txtCaptcha.Text.Trim(), hfCaptcha.Value.Trim(), StringComparison.OrdinalIgnoreCase))
        //        {
        //            lblMessage.Text = "Invalid CAPTCHA.";
        //            txtCaptcha.Text = "";

        //            // Generate new CAPTCHA (client and server)
        //            string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
        //            hfCaptcha.Value = newCaptcha;
        //            imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
        //            return;
        //        }

        //        // Step 5: Membership Validation
        //        MembershipUser user = Membership.GetUser(userName);
        //        if (user != null && Membership.ValidateUser(userName, plainPassword))
        //        {
        //            // ---------------- SESSION FIXATION PROTECTION ----------------
        //            try
        //            {
        //                // Regenerate ASP.NET_SessionId using SessionIDManager (preferred)
        //                var manager = new SessionIDManager();
        //                string newId = manager.CreateSessionID(Context);
        //                bool redirected = false;
        //                bool isAdded = false;
        //                manager.SaveSessionID(Context, newId, out redirected, out isAdded);

        //                // As a fallback also expire old cookie (double-safety)
        //                HttpCookie oldSession = new HttpCookie("ASP.NET_SessionId", "");
        //                oldSession.Expires = DateTime.Now.AddSeconds(-1);
        //                oldSession.HttpOnly = true;
        //                oldSession.Secure = Request.IsSecureConnection;
        //                Response.Cookies.Add(oldSession);

        //                string sessionNow = Session.SessionID;
        //            }
        //            catch (Exception exRegen)
        //            {
        //                // Log but don't block login if regen fails
        //                ErrorLogger.Log(exRegen);
        //            }
        //            // ------------------------------------------------------------

        //            // Now set Auth Cookie
        //            FormsAuthentication.SetAuthCookie(userName, false);

        //            // Get user role
        //            string[] roles = Roles.GetRolesForUser(userName);
        //            string roleName = roles.Length > 0 ? roles[0] : "User";

        //            // Generate JWT Token
        //            string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);

        //            HttpCookie jwtCookie = new HttpCookie("JWTToken", jwtToken)
        //            {
        //                HttpOnly = true,
        //                Secure = Request.IsSecureConnection,
        //                Expires = DateTime.Now.AddMinutes(60)
        //            };
        //            Response.Cookies.Add(jwtCookie);

        //            Guid memberId = (Guid)user.ProviderUserKey;
        //            string sessionId = Session.SessionID;
        //            string ip = Request.UserHostAddress;
        //            string browser = $"{Request.Browser.Browser} {Request.Browser.Version}";
        //            string os = Request.UserAgent;
        //            string deviceInfo = Request.UserAgent;

        //            // Terminate active sessions (DB level)
        //            loginDAL.TerminateActiveSessions(memberId);

        //            // Insert login record
        //            int loginId = loginDAL.InsertLogin(
        //                membershipUserId: memberId,
        //                ipAddress: ip,
        //                deviceInfo: deviceInfo,
        //                browserName: browser,
        //                operatingSystem: os,
        //                geoLocation: null,
        //                loginStatus: "Active",
        //                loginType: "Manual",
        //                sessionId: sessionId,
        //                tokenId: jwtToken,
        //                remarks: "User logged in successfully",
        //                createdBy: userName
        //            );

        //            // Redirect based on Role
        //            RedirectUserBasedOnRole(userName);
        //        }
        //        else
        //        {
        //            lblMessage.Text = "Invalid username or password.";
        //            txtCaptcha.Text = string.Empty;

        //            // regenerate a new captcha on failure
        //            string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
        //            hfCaptcha.Value = newCaptcha;
        //            imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogger.Log(ex);
        //        lblMessage.Text = "An unexpected error occurred. Please try again later.";
        //    }
        //}
        //protected void btnLogin_Click(object sender, EventArgs e)
        //{
        //    lblMessage.Text = "";
        //    try
        //    {
        //        string userName = txtUserIdentifier.Text.Trim();
        //        string passwordPayload = txtPassword.Text.Trim();
        //        string captcha = txtCaptcha.Text.Trim();

        //        // ✅ Step 0: Formula Injection Check
        //        if (HasFormulaInjection(userName, passwordPayload, captcha))
        //        {
        //            lblMessage.Text = "Invalid characters detected in input fields.";
        //            return;
        //        }

        //        // ✅ Step 1: Required Field Checks
        //        if (!ValidationHelper.IsRequired(userName))
        //        {
        //            lblMessage.Text = "User Name is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(passwordPayload))
        //        {
        //            lblMessage.Text = "Password is required.";
        //            return;
        //        }
        //        if (!ValidationHelper.IsRequired(captcha))
        //        {
        //            lblMessage.Text = "CAPTCHA is required.";
        //            return;
        //        }

        //        // ✅ Step 2: Decrypt Password
        //        string plainPassword = DecryptPasswordPayload(passwordPayload);
        //        if (string.IsNullOrEmpty(plainPassword))
        //        {
        //            lblMessage.Text = "Security error. Please refresh the page and try again.";
        //            return;
        //        }

        //        // ✅ Step 3: Password Policy Check
        //        if (plainPassword.Length < 6)
        //        {
        //            lblMessage.Text = "Password must be at least 6 characters.";
        //            return;
        //        }

        //        // ✅ Step 4: CAPTCHA Validation
        //        //if (!CaptchaGenerator.ValidateCaptcha(Session, captcha))
        //        //{
        //        //    lblMessage.Text = "Invalid CAPTCHA.";
        //        //    // ❌ Immediately expire old CAPTCHA to prevent reuse
        //        //    CaptchaGenerator.ClearCaptcha(Session);
        //        //    txtCaptcha.Text = string.Empty;
        //        //    GenerateNewCaptcha();
        //        //    return;
        //        //}
        //        //else
        //        //{
        //        //    // ✅ Valid CAPTCHA - expire it after successful validation too
        //        //    CaptchaGenerator.ClearCaptcha(Session);
        //        //}

        //        if (!string.Equals(txtCaptcha.Text.Trim(), hfCaptcha.Value.Trim(), StringComparison.OrdinalIgnoreCase))
        //        {
        //            lblMessage.Text = "Invalid CAPTCHA.";
        //            txtCaptcha.Text = "";

        //            // Generate new CAPTCHA
        //            string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
        //            hfCaptcha.Value = newCaptcha;
        //            imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
        //            return;
        //        }


        //        // ✅ Step 5: Membership Validation
        //        MembershipUser user = Membership.GetUser(userName);
        //        if (user != null && Membership.ValidateUser(userName, plainPassword))
        //        {
        //            // Set Authentication Cookie
        //            FormsAuthentication.SetAuthCookie(userName, false);

        //            // Get user role
        //            string[] roles = Roles.GetRolesForUser(userName);
        //            string roleName = roles.Length > 0 ? roles[0] : "User";

        //            // ✅ Generate JWT Token
        //            string jwtToken = JwtTokenGeneratorHelper.GenerateToken(userName, roleName);

        //            // ✅ Save JWT in Session and Cookie
        //            Session["JWTToken"] = jwtToken;
        //            HttpCookie jwtCookie = new HttpCookie("JWTToken", jwtToken)
        //            {
        //                HttpOnly = true,
        //                Secure = Request.IsSecureConnection, // Automatically secure if HTTPS
        //                Expires = DateTime.Now.AddMinutes(60)
        //            };
        //            Response.Cookies.Add(jwtCookie);


        //            Guid memberId = (Guid)user.ProviderUserKey;
        //            string sessionId = Session.SessionID;
        //            string ip = Request.UserHostAddress;
        //            string browser = $"{Request.Browser.Browser} {Request.Browser.Version}";
        //            string os = Request.UserAgent;
        //            string deviceInfo = Request.UserAgent;

        //            // Step 1: Terminate Active Sessions
        //            loginDAL.TerminateActiveSessions(memberId);

        //            // Step 2: Insert Login Record
        //            int loginId = loginDAL.InsertLogin(
        //                membershipUserId: memberId,
        //                ipAddress: ip,
        //                deviceInfo: deviceInfo,
        //                browserName: browser,
        //                operatingSystem: os,
        //                geoLocation: null,
        //                loginStatus: "Active",
        //                loginType: "Manual",
        //                sessionId: sessionId,
        //                tokenId: jwtToken,
        //                remarks: "User logged in successfully",
        //                createdBy: userName
        //            );

        //            Session["LoginHistoryId"] = loginId;
        //            Session["SessionID"] = sessionId;


        //            // ✅ Redirect based on Role
        //            RedirectUserBasedOnRole(userName);
        //        }
        //        else
        //        {
        //            lblMessage.Text = "Invalid username or password.";
        //            txtCaptcha.Text = string.Empty;
        //            //GenerateNewCaptcha();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogger.Log(ex);
        //        lblMessage.Text = "An unexpected error occurred. Please try again later. ";
        //    }
        //}
        #endregion
        #region Custom Methods
        private void RedirectUserBasedOnRole(string username)
        {
            try
            {
                LoginDAL obj = new LoginDAL();

                string[] roles = Roles.GetRolesForUser(username);

                if (roles.Length == 0)
                {
                    lblMessage.Text = "No role assigned to this user.";
                    return;
                }

                string role = roles[0];
                string redirectUrl = string.Empty;

                // *************** DISTRICT-BASED SESSION SETUP ***************
                // These roles MUST have DistrictCode stored in session
                if (role == "SP" || role == "DTO" || role == "DLC")
                {
                    int? districtCode = obj.GetDistrictCodeByUserName(username);

                    if (districtCode == null)
                    {
                        // SECURITY: If district not found → force logout
                        FormsAuthentication.SignOut();
                        Session.Clear();
                        Session.Abandon();
                        lblMessage.Text = "DistrictCode missing for this user. Contact admin.";
                        return;
                    }

                    // Store district code safely in session
                    Session["DistrictCode"] = districtCode;
                }
                else
                {
                    // Other roles must not carry district code
                    Session.Remove("DistrictCode");
                }

                // *************** ROLE BASED REDIRECTION ***************
                switch (role)
                {
                    case "Homestay":
                    case "B&B":
                    case "BandB":
                        redirectUrl = "~/Owner/OwnerDashboard.aspx";
                        break;

                    case "SP":
                        redirectUrl = "~/SP/Dashboard.aspx";
                        break;

                    case "DTO":
                        redirectUrl = "~/DTO/Dashboard.aspx";
                        break;

                    case "DLC":
                        redirectUrl = "~/DLC/Dashboard.aspx";
                        break;

                    case "Admin":
                        redirectUrl = "~/Admin/Dashboard.aspx";
                        break;

                    case "CEO":
                        redirectUrl = "~/CEO/CEODashboard.aspx";
                        break;

                    default:
                        lblMessage.Text = "Role not recognized.";
                        return;
                }

                // *************** SAFE REDIRECT ***************
                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblMessage.Text = "Error while redirecting user. Please try again.";
            }
        }
        [System.Web.Services.WebMethod(EnableSession = true)]
        [System.Web.Script.Services.ScriptMethod(ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
        public static object GetEncMaterial()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] encKey = new byte[32]; // AES-256
                byte[] hmacKey = new byte[32]; // HMAC-SHA256
                rng.GetBytes(encKey);
                rng.GetBytes(hmacKey);

                string sessionNonce = Guid.NewGuid().ToString("N");

                HttpContext.Current.Session["ENC_KEY"] = encKey;
                HttpContext.Current.Session["HMAC_KEY"] = hmacKey;
                HttpContext.Current.Session["SESSION_NONCE"] = sessionNonce;
                HttpContext.Current.Session["KEYS_ISSUED_AT"] = DateTime.UtcNow;

                return new
                {
                    EncKeyB64 = Convert.ToBase64String(encKey),
                    HmacKeyB64 = Convert.ToBase64String(hmacKey),
                    SessionNonce = sessionNonce
                };
            }
        }
        private string DecryptPasswordPayload(string payload)
        {
            try
            {
                // Payload format: ivB64:cipherB64:nonce:macB64
                var parts = payload.Split(':');
                if (parts.Length != 4) return null;

                string ivB64 = parts[0];
                string cipherB64 = parts[1];
                string nonce = parts[2];
                string macB64 = parts[3];

                // Get session keys
                var encKey = HttpContext.Current.Session["ENC_KEY"] as byte[];
                var hmacKey = HttpContext.Current.Session["HMAC_KEY"] as byte[];
                var sessionNonce = HttpContext.Current.Session["SESSION_NONCE"] as string;

                if (encKey == null || hmacKey == null || sessionNonce == null) return null;

                // Verify nonce
                if (!string.Equals(sessionNonce, nonce, StringComparison.Ordinal)) return null;

                // Verify HMAC
                var message = $"{ivB64}:{cipherB64}:{nonce}";
                using (var hmac = new HMACSHA256(hmacKey))
                {
                    var macBytes = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(message));
                    string macCheckB64 = Convert.ToBase64String(macBytes);
                    if (!macCheckB64.Equals(macB64)) return null; // tampered
                }

                // Decrypt AES-CBC
                byte[] iv = Convert.FromBase64String(ivB64);
                byte[] cipherBytes = Convert.FromBase64String(cipherB64);

                using (var aes = Aes.Create())
                {
                    aes.Key = encKey;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var decryptor = aes.CreateDecryptor())
                    {
                        byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                        return Encoding.UTF8.GetString(plainBytes);
                    }
                }
            }
            catch
            {
                return null;
            }
        }
        #endregion
    }
}