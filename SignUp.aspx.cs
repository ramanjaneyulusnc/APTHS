using APTHS.DAL;
using APTHS.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace APTHS
{
    public partial class SignUp : System.Web.UI.Page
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

            try
            {
                if (!IsPostBack)
                {
                    string captcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = captcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={captcha}&rnd={Guid.NewGuid()}";
                    hfEstablishmentChanged.Value = "";
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowGlobalError("Something went wrong. Please try again later.");
            }
        }

        private static readonly HashSet<string> ValidEstablishments = new HashSet<string> { "Homestay", "B&B" };

        private static readonly HashSet<string> ValidSubRoles = new HashSet<string> { "Owner", "Aggregator", "Promoter" };


        private void ShowGlobalError(string message)
        {
            globalErrorBox.Visible = true;
            lblGlobalError.InnerText = message;
        }
        private void ClearGlobalError()
        {
            globalErrorBox.Visible = false;
            lblGlobalError.InnerText = string.Empty;
        }
        private bool IsUnsafe(string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value) &&
                GlobalInputValidator.IsUnsafeInput(value))
            {
                ShowGlobalError($"{fieldName} contains invalid or unsafe characters.");
                return true;
            }
            return false;
        }

        #region EVENTS
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                ClearGlobalError();

                string role = ddlEstablishment.SelectedValue;
                string subRole = ddlSubRole.SelectedValue;

                string name = txtOwnerName.Text.Trim();
                string mobile = txtOwnerMobile.Text.Trim();
                string email = txtOwnerEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();

                string captcha = txtCaptcha.Text.Trim();

                if (role == "0")
                {
                    ShowGlobalError("Please select Establishment Type.");
                    return;
                }
                if (!ValidEstablishments.Contains(role))
                {
                    ShowGlobalError("Invalid Establishment Type selected.");
                    return;
                }
                if (role == "B&B" && subRole == "0")
                {
                    ShowGlobalError("Please select B&B Type.");
                    return;
                }
                if (role == "B&B" && !ValidSubRoles.Contains(subRole))
                {
                    ShowGlobalError("Invalid B&B Type selected.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(name))
                {
                    ShowGlobalError("Owner name is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(mobile))
                {
                    ShowGlobalError("Mobile number is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(password))
                {
                    ShowGlobalError("Password is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ShowGlobalError("Confirm password is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(captcha))
                {
                    ShowGlobalError("Captcha is required.");
                    return;
                }
                /* =========================
                   STEP 2: UNSAFE INPUT CHECKS
                ========================= */

                if (IsUnsafe(name, "Owner Name")) return;
                if (IsUnsafe(mobile, "Mobile Number")) return;
                if (IsUnsafe(email, "Email Address")) return;
                if (IsUnsafe(password, "Password")) return;
                if (IsUnsafe(confirmPassword, "Confirm Password")) return;
                if (IsUnsafe(role, "Establishment Type")) return;
                if (IsUnsafe(subRole, "B&B Type")) return;
                if (IsUnsafe(captcha, "Captcha")) return;

                /* =========================
           STEP 3: BUSINESS VALIDATION
        ========================= */

                if (!ValidationHelper.IsValidName(name))
                {
                    ShowGlobalError("Owner name must contain alphabets only.");
                    return;
                }
                if (!ValidationHelper.IsValidMobile(mobile))
                {
                    ShowGlobalError("Enter a valid 10-digit mobile number.");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(email) && !ValidationHelper.IsValidEmail(email))
                {
                    ShowGlobalError("Enter a valid email address.");
                    return;
                }
                if (!ValidationHelper.IsValidPassword(password))
                {
                    ShowGlobalError("Password must be strong.");
                    return;
                }
                if (!ValidationHelper.IsPasswordMatch(password, confirmPassword))
                {
                    ShowGlobalError("Passwords do not match.");
                    return;
                }

                /* =========================
                   STEP 4: CAPTCHA CHECK
                ========================= */
                if (!string.Equals(captcha, hfCaptcha.Value))
                {
                    ShowGlobalError("Invalid captcha. Please try again.");

                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl =
                        $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                // STEP 4: Check if user exists
                string username = mobile;
                string userEmail = string.IsNullOrWhiteSpace(email) ? $"{mobile}@noemail.com" : email;
                if (Membership.GetUser(username) != null)
                {
                    ShowGlobalError("This mobile number already exists.");
                    return;
                }

                /* =========================
          STEP 6: OTP RATE LIMITS
       ========================= */

                OtpRepository repo = new OtpRepository();
                string ip = Request.UserHostAddress;

                if (repo.IsCooldownActive(mobile, 60))
                {
                    ShowGlobalError("Please try again after 60 seconds.");
                    return;
                }

                if (repo.IsDailyLimitReached(mobile, 10))
                {
                    ShowGlobalError("Daily OTP limit reached.");
                    return;
                }

                if (repo.IsIpLimitExceeded(ip, 20))
                {
                    ShowGlobalError("Too many requests from your network.");
                    return;
                }

                if (!repo.TryIncrementRateLimit(mobile, 30, 5))
                {
                    ShowGlobalError("Too many requests. Try again later.");
                    return;
                }

                /* =========================
            STEP 7: GENERATE & SEND OTP
         ========================= */
                string otp = OtpHelper.GenerateOtp();
                var hashed = OtpHelper.HashOtp(otp);

                int otpId = repo.InsertOtp(
                    mobile, hashed.Item1, hashed.Item2,
                    DateTime.Now.AddMinutes(5), 3,
                    "Registration", ip, Request.UserAgent
                );

                if (otpId <= 0)
                {
                    ShowGlobalError("Failed to generate OTP.");
                    return;
                }

                // STEP 7: SEND OTP via MGOV
                string SmsUsername = ConfigurationManager.AppSettings["SmsUsername"];
                string SmsPassword = ConfigurationManager.AppSettings["SmsPassword"];
                string SmsSenderId = ConfigurationManager.AppSettings["SmsSenderId"];
                string SmsSecureKey = ConfigurationManager.AppSettings["SmsSecureKey"];
                string SmsTemplateId = ConfigurationManager.AppSettings["SmsTemplateId"];

                string message = $"Your OTP for Homestay Portal is {otp}. GOVTAP";

                SmsClient sms = new SmsClient();
                var smsResult = sms.sendSingleSMS(SmsUsername, SmsPassword, SmsSenderId, mobile, message, SmsSecureKey, SmsTemplateId);


                // 5. Handle SMS failures safely
                if (smsResult == "SMS_PROVIDER_ERROR" ||
                    smsResult == "SMS_INTERNAL_ERROR")
                {
                    ErrorLogger.Log("SMS Error: " + smsResult);
                    repo.MarkUsed(otpId);
                    ShowGlobalError("OTP service temporarily unavailable.");
                    return;
                }

                // MGOV SUCCESS = "402"
                if (!smsResult.StartsWith("402"))
                {
                    ErrorLogger.Log("SMS Gateway Failure: " + smsResult);
                    repo.MarkUsed(otpId);
                    ShowGlobalError("Unable to send OTP. Please try again later.");
                    return;
                }



                /* =========================
                   STEP 8: SHOW OTP PANEL
                ========================= */
                pnlRegisterForm.Visible = false;
                pnlOtp.Visible = true;

                Session["TempUserName"] = username;
                Session["TempPassword"] = password;
                Session["TempEmail"] = userEmail;
                Session["TempName"] = name;
                Session["TempRole"] = role;
                Session["TempSubRole"] = subRole;
                Session["TempMobile"] = mobile;

                lblOTPMobileNumber.Text = mobile;
                //ShowAlert("success", "OTP Sent", "Please enter the OTP sent to your mobile.");
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowGlobalError("Something went wrong. Please try again later.");
            }
        }
        protected void btnResendOtp_Click(object sender, EventArgs e)
        {
            //1.Exception handling
            try
            {
                string mobile = Session["TempMobile"]?.ToString();

                if (string.IsNullOrEmpty(mobile))
                {
                    lblMsg.Text = "Please fill the registration form again.";
                    return;
                }

                OtpRepository repo = new OtpRepository();

                string ip = Request.UserHostAddress;

                // Rate limits
                if (repo.IsCooldownActive(mobile, 60))
                {
                    lblMsg.Text = "You can request a new OTP after 60 seconds.";
                    return;
                }

                if (repo.IsDailyLimitReached(mobile, 10))
                {
                    lblMsg.Text = "You've reached today's maximum OTP limit.";
                    return;
                }

                if (repo.IsIpLimitExceeded(ip, 20))
                {
                    lblMsg.Text = "Too many OTP requests from your network.";
                    return;
                }

                if (!repo.TryIncrementRateLimit(mobile, 30, 5))
                {
                    lblMsg.Text = "Too many OTPs requested. Try again later.";
                    return;
                }

                // Generate new OTP
                string otp = OtpHelper.GenerateOtp();
                var hashed = OtpHelper.HashOtp(otp);

                repo.InvalidateAll(mobile);
                int otpId = repo.InsertOtp(
                    mobile, hashed.Item1, hashed.Item2,
                    DateTime.Now.AddMinutes(5), 3,
                    "Registration", ip, Request.UserAgent
                );

                // SEND SMS
                string SmsUsername = ConfigurationManager.AppSettings["SmsUsername"];
                string SmsPassword = ConfigurationManager.AppSettings["SmsPassword"];
                string SmsSenderId = ConfigurationManager.AppSettings["SmsSenderId"];
                string SmsSecureKey = ConfigurationManager.AppSettings["SmsSecureKey"];
                string SmsTemplateId = ConfigurationManager.AppSettings["SmsTemplateId"];

                string message = $"Your OTP for Homestay Portal is {otp}. GOVTAP";

                SmsClient sms = new SmsClient();
                string response = sms.sendSingleSMS(SmsUsername, SmsPassword, SmsSenderId, mobile, message, SmsSecureKey, SmsTemplateId);


                // 5. Handle SMS failures safely
                if (response == "SMS_PROVIDER_ERROR" ||
                    response == "SMS_INTERNAL_ERROR")
                {
                    ErrorLogger.Log("SMS Error: " + response);
                    repo.MarkUsed(otpId);
                    lblMsg.Text = "OTP service temporarily unavailable.";
                    lblMsg.Style["color"] = "red";
                    return;

                }

                if (!response.StartsWith("402"))
                {
                    repo.MarkUsed(otpId);
                    lblMsg.Text = "Unable to send OTP. Please try again later.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                lblMsg.Text = "A new OTP has been sent.";
                lblMsg.Style["color"] = "green";
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                //ShowAlert("error", "Error", "Unable to resend OTP.");
            }
        }
        protected void btnVerifyOtp_Click(object sender, EventArgs e)
        {
            //1.Exception handling
            try
            {
                lblMsg.Text = string.Empty;
                string mobile = Session["TempMobile"]?.ToString();
                string enteredOtp = txtEnteredOtp.Text.Trim();

                // SESSION CHECK
                if (string.IsNullOrEmpty(mobile))
                {
                    lblMsg.Text = "Session expired. Please register again.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // EMPTY OTP
                if (string.IsNullOrEmpty(enteredOtp))
                {
                    lblMsg.Text = "Please enter OTP.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // FORMAT CHECK
                if (!enteredOtp.All(char.IsDigit) || enteredOtp.Length != 6)
                {
                    lblMsg.Text = "OTP must be 6 digits.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // FETCH LATEST OTP (fixed)
                OtpRepository repo = new OtpRepository();
                var record = repo.GetLatestOtpByMobile(mobile);

                if (record == null)
                {
                    lblMsg.Text = "OTP not found. Please request again.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // USED CHECK
                if (record.IsUsed)
                {
                    lblMsg.Text = "OTP already used.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // EXPIRED → AUTO SEND NEW OTP
                if (DateTime.Now > record.ExpiresAt)
                {
                    lblMsg.Text = "OTP expired. Sending new OTP...";
                    lblMsg.Style["color"] = "red";

                    var res = SendNewOtp(mobile);

                    if (res.Success)
                    {
                        lblMsg.Text = "A new OTP has been sent.";
                        lblMsg.Style["color"] = "green";
                        txtEnteredOtp.Text = "";
                    }
                    else
                    {
                        lblMsg.Text = res.UserMessage;
                        lblMsg.Style["color"] = "red";
                    }

                    return;
                }

                // VERIFY OTP HASH
                bool isValid = OtpHelper.VerifyOtp(enteredOtp, record.Hash, record.Salt);

                if (!isValid)
                {
                    repo.DecrementAttempts(record.Id);
                    record = repo.GetOtpById(record.Id);

                    // NO ATTEMPTS LEFT → SEND NEW OTP
                    if (record.AttemptsLeft <= 0)
                    {
                        lblMsg.Text = "Too many attempts. Sending new OTP...";
                        lblMsg.Style["color"] = "red";

                        var res = SendNewOtp(mobile);

                        if (res.Success)
                        {
                            lblMsg.Text = "A new OTP has been sent.";
                            lblMsg.Style["color"] = "green";
                            txtEnteredOtp.Text = "";
                        }
                        else
                        {
                            lblMsg.Text = res.UserMessage;
                            lblMsg.Style["color"] = "red";
                        }

                        return;
                    }

                    // WRONG OTP
                    lblMsg.Text = $"Incorrect OTP. {record.AttemptsLeft} attempts left.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // SUCCESS → MARK USED AND REGISTER
                repo.MarkUsed(record.Id);
                FinalRegistration();
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                //ShowAlert("error", "Error", "OTP verification failed.");
            }
        }
        #endregion
        #region Custom Methods
        private void FinalRegistration()
        {
            try
            {
                string mobile = Session["TempMobile"].ToString();  // USERNAME
                string password = Session["TempPassword"].ToString();
                string email = Session["TempEmail"].ToString();
                string name = Session["TempName"].ToString();
                string role = Session["TempRole"].ToString();
                string subRole = Session["TempSubRole"].ToString();

                // CREATE MEMBERSHIP USER - username = mobile only
                MembershipCreateStatus status;
                MembershipUser newUser = Membership.CreateUser(
                    mobile,           // username
                    password,
                    email,            // email (optional)
                    null, null, true, out status
                );

                if (status == MembershipCreateStatus.Success)
                {
                    // Add role
                    if (!Roles.RoleExists(role))
                        Roles.CreateRole(role);

                    Roles.AddUserToRole(mobile, role);

                    // Insert Owner Details
                    SignUpDAL dal = new SignUpDAL();
                    int ownerId;

                    int result = dal.InsertOwner(
                        name,
                        Convert.ToInt64(mobile),
                        email,
                        name,
                        role,
                        subRole == "0" ? null : subRole,
                        out ownerId
                    );

                    if (result == 1 && ownerId > 0)
                    {
                        //ShowAlertRedirect("success", "Registration Successful", "Your account has been created.", "Login.aspx");

                        ClearFields();
                    }
                    else
                    {
                        Membership.DeleteUser(mobile, true);
                        //AlertHelper.ShowError(this, "Failed", "Database insert failed.");
                        //ShowAlert("error", "Database Error", "Failed to store user information.");

                    }
                }
                else
                {
                    //ShowAlert("error", "Membership Error", status.ToString());

                    //AlertHelper.ShowError(this, "Membership Error", status.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                //ShowAlert("error", "Error", "Registration could not be completed.");

            }
        }
        private void ClearFields()
        {
            ddlEstablishment.SelectedIndex = 0;
            ddlSubRole.SelectedIndex = 0;
            txtOwnerName.Text = string.Empty;
            txtOwnerMobile.Text = string.Empty;
            txtOwnerEmail.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            txtCaptcha.Text = string.Empty;
            divSubRole.Visible = false;
            txtEnteredOtp.Text = string.Empty;

            foreach (BaseValidator validator in Page.Validators)
                validator.IsValid = true;


            //// 🧹 Clear old CAPTCHA session
            //CaptchaGenerator.ClearCaptcha(Session);
        }
        #endregion
        #region DTOs
        private OtpSendResult SendNewOtp(string mobile)
        {
            var result = new OtpSendResult();

            try
            {
                OtpRepository repo = new OtpRepository();

                // 1. Invalidate previous OTPs
                repo.InvalidateAll(mobile);

                // 2. Generate new OTP
                string otp = OtpHelper.GenerateOtp();
                var hashed = OtpHelper.HashOtp(otp);

                // 3. Insert new OTP record
                int newId = repo.InsertOtp(
                    mobile,
                    hashed.Item1,
                    hashed.Item2,
                    DateTime.Now.AddMinutes(5),
                    3,
                    "Registration",
                    Request.UserHostAddress,
                    Request.UserAgent
                );

                if (newId <= 0)
                {
                    result.Success = false;
                    result.UserMessage = "OTP generation failed. Please try again.";
                    return result;
                }

                // 4. Prepare SMS
                string SmsUsername = ConfigurationManager.AppSettings["SmsUsername"];
                string SmsPassword = ConfigurationManager.AppSettings["SmsPassword"];
                string SmsSenderId = ConfigurationManager.AppSettings["SmsSenderId"];
                string SmsSecureKey = ConfigurationManager.AppSettings["SmsSecureKey"];
                string SmsTemplateId = ConfigurationManager.AppSettings["SmsTemplateId"];

                string message = $"Your OTP for Homestay Portal is {otp}. GOVTAP";

                SmsClient sms = new SmsClient();
                string smsResponse = sms.sendSingleSMS(
                    SmsUsername, SmsPassword, SmsSenderId,
                    mobile, message, SmsSecureKey, SmsTemplateId
                );

                result.ProviderResponse = smsResponse;



                // 5. Handle SMS failures safely
                if (smsResponse == "SMS_PROVIDER_ERROR" ||
                    smsResponse == "SMS_INTERNAL_ERROR")
                {
                    ErrorLogger.Log("SMS Error: " + smsResponse);
                    result.Success = false;
                    result.UserMessage = "OTP service temporarily unavailable.";
                    return result;
                }

                // 6. MGOV success check
                if (!smsResponse.StartsWith("402"))
                {
                    ErrorLogger.Log("SMS Gateway Failure: " + smsResponse);
                    result.Success = false;
                    result.UserMessage = "Unable to send OTP. Please try again later.";
                    return result;
                }

                // 6. SUCCESS
                result.Success = true;
                result.UserMessage = "A new OTP has been sent to your mobile.";
                return result;
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                result.Success = false;
                result.UserMessage = "Unexpected error while sending OTP.";
                return result;
            }
        }
        public class OtpSendResult
        {
            public bool Success { get; set; }
            public string UserMessage { get; set; }
            public string ProviderResponse { get; set; }
        }
        #endregion
    }
}