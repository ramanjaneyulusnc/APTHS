using APTHS.Helpers;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace APTHS
{
    public partial class ForgotPassword : System.Web.UI.Page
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
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                AlertHelper.ShowError(this, "Error", "An unexpected error occurred. Please try again later." + "Page Load");
            }
        }
        protected void btnSendOtp_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";

                string identifier = txtUserIdentifier.Text.Trim();
                string captcha = txtCaptcha.Text.Trim();

                // STEP 3: Basic Validation
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    lblMsg.Text = "Enter UserID / Mobile Number.";
                    lblMsg.Style["color"] = "red";
                    return;
                }
                if (string.IsNullOrWhiteSpace(captcha))
                {
                    lblMsg.Text = "Captcha is required";
                    lblMsg.Style["color"] = "red";
                    return;
                }
                if (GlobalInputValidator.IsUnsafeInput(identifier))
                {
                    lblMsg.Text = "Remarks contain invalid or unsafe characters.";
                    lblMsg.Style["color"] = "red";
                    return;
                }
                if (GlobalInputValidator.IsUnsafeInput(captcha))
                {
                    lblMsg.Text = "Remarks contain invalid or unsafe characters.";
                    lblMsg.Style["color"] = "red";
                    return;
                }
                // CAPTCHA Check
                if (!string.Equals(captcha, hfCaptcha.Value.Trim()))
                {
                    lblMsg.Text = "Invalid CAPTCHA. Try again.";
                    lblMsg.Style["color"] = "red";

                    string newCaptcha = CaptchaGenerator.GenerateCaptchaText();
                    hfCaptcha.Value = newCaptcha;
                    imgCaptcha.ImageUrl = $"CaptchaHandler.ashx?code={newCaptcha}&rnd={Guid.NewGuid()}";
                    return;
                }

                // STEP 4: Membership User Check
                MembershipUser user = Membership.GetUser(identifier)
                                        ?? Membership.GetUser(identifier.ToLower())
                                        ?? Membership.GetUser(identifier.Trim());

                if (user == null)
                {
                    lblMsg.Text = "No user found with this UserID or Mobile Number.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                string userName = user.UserName;

                // Get Role
                string[] roles = Roles.GetRolesForUser(userName);
                if (roles == null || roles.Length == 0)
                {
                    lblMsg.Text = "User role not assigned.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                string role = roles[0];

                // STEP 4.2: Fetch mobile from DB via SP
                APTHS.DAL.SignUpDAL dal = new APTHS.DAL.SignUpDAL();
                DataTable dt = dal.GetUserMobileByRole(userName, role);

                if (dt.Rows.Count == 0)
                {
                    lblMsg.Text = "User details not found.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                Session["UserName"] = user.UserName;

                // Correct mobile extraction
                string mobile = null;

                if (dt.Columns.Contains("MobileNumber"))       // OwnerDetails
                    mobile = dt.Rows[0]["MobileNumber"].ToString();
                else if (dt.Columns.Contains("Mobile"))        // AppUsers
                    mobile = dt.Rows[0]["Mobile"].ToString();
                else if (dt.Columns.Contains("PhoneNumber"))   // fallback
                    mobile = dt.Rows[0]["PhoneNumber"].ToString();

                if (string.IsNullOrEmpty(mobile))
                {
                    lblMsg.Text = "Mobile number not available for this user. Please contact the system administrator.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                if (!ValidationHelper.IsValidMobile(mobile))
                {
                    lblMsg.Text = "Invalid registered mobile number.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                // STEP 5: Rate Limits
                OtpRepository repo = new OtpRepository();
                string ip = Request.UserHostAddress;

                if (repo.IsCooldownActive(mobile, 60))
                {
                    lblMsg.Text = "Wait 60 seconds before requesting another OTP.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                if (repo.IsDailyLimitReached(mobile, 10))
                {
                    lblMsg.Text = "You reached today's OTP limit.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                if (repo.IsIpLimitExceeded(ip, 20))
                {
                    lblMsg.Text = "Too many OTP requests from your network.";
                    lblMsg.Style["color"] = "red";
                    return;
                }

                if (!repo.TryIncrementRateLimit(mobile, 30, 5))
                {
                    lblMsg.Text = "Too many OTP requests. Try later.";
                    lblMsg.Style["color"] = "red";
                    return;
                }
                OtpSendResult result = SendNewOtp(mobile);
                if (!result.Success)
                {
                    lblMsg.Text = result.UserMessage;
                    lblMsg.Style["color"] = "red";
                    return;
                }
                //// STEP 8: Show OTP Panel
                pnlStep1.Visible = false;
                pnlStep2.Visible = true;
                lblOtpMobile.Text = mobile;
                //// SWEETALERT SUCCESS
                //AlertHelper.ShowSuccess(this, "OTP Sent Successfully", "Please check your registered mobile number.");
                lblMsg.Text = "";
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblMsg.Text = "Unexpected error occurred.";
                lblMsg.Style["color"] = "red";
            }
        }
        protected void btnResendOtp_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";

                string mobile = Session["FP_Mobile"]?.ToString();

                if (string.IsNullOrEmpty(mobile))
                {
                    lblOtpMsg.Text = "Session expired. Please restart forgot password.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                if (!GlobalInputValidator.IsValidMobile(mobile))
                {
                    lblOtpMsg.Text = "Please enter a valid 10-digit mobile number.";
                    lblOtpMsg.Visible = true;
                    return;
                }

                OtpRepository repo = new OtpRepository();
                string ip = Request.UserHostAddress;

                // Rate limits
                if (repo.IsCooldownActive(mobile, 60))
                {
                    lblOtpMsg.Text = "You can request a new OTP after 60 seconds.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                if (repo.IsDailyLimitReached(mobile, 10))
                {
                    lblOtpMsg.Text = "You've reached today's maximum OTP limit.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                if (repo.IsIpLimitExceeded(ip, 20))
                {
                    lblOtpMsg.Text = "Too many OTP requests from your network.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                if (!repo.TryIncrementRateLimit(mobile, 30, 5))
                {
                    lblOtpMsg.Text = "Too many OTPs requested. Try again later.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }


                OtpSendResult result = SendNewOtp(mobile);

                if (!result.Success)
                {
                    lblOtpMsg.Text = result.UserMessage;
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                //// STEP 8: Show OTP Panel
                pnlStep1.Visible = false;
                pnlStep2.Visible = true;

                lblOtpMobile.Text = mobile;
                // SWEETALERT SUCCESS
                AlertHelper.ShowSuccess(this, " New OTP Sent Successfully", "A new OTP has been sent.");
                lblOtpMsg.Text = "";
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblOtpMsg.Text = "Unable to resend OTP.";
                lblOtpMsg.Style["color"] = "red";
            }
        }
        protected void btnVerifyOtp_Click(object sender, EventArgs e)
        {
            try
            {
                lblOtpMsg.Text = "";

                string mobile = Session["FP_Mobile"]?.ToString();
                string enteredOtp = txtEnteredOtp.Text.Trim();

                // SESSION CHECK
                if (string.IsNullOrEmpty(mobile))
                {
                    lblOtpMsg.Text = "Session expired. Please restart forgot password.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                // EMPTY OTP
                if (string.IsNullOrEmpty(enteredOtp))
                {
                    lblOtpMsg.Text = "Please enter OTP.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                if (!GlobalInputValidator.IsValidMobile(mobile))
                {
                    lblOtpMsg.Text = "Please enter a valid 10-digit mobile number.";
                    lblOtpMsg.Visible = true;
                    return;
                }

                // FORMAT CHECK
                if (!enteredOtp.All(char.IsDigit) || enteredOtp.Length != 6)
                {
                    lblOtpMsg.Text = "OTP must be exactly 6 digits.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                // FETCH LATEST OTP
                OtpRepository repo = new OtpRepository();
                var record = repo.GetLatestOtpByMobile(mobile);

                if (record == null)
                {
                    lblOtpMsg.Text = "OTP not found. Please request a new OTP.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                // USED CHECK
                if (record.IsUsed)
                {
                    lblOtpMsg.Text = "OTP already used. Please request a new OTP.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                // EXPIRES CHECK
                if (DateTime.Now > record.ExpiresAt)
                {
                    lblOtpMsg.Text = "OTP expired. Sending new OTP...";
                    lblOtpMsg.Style["color"] = "red";

                    var res = SendNewOtp(mobile);

                    if (res.Success)
                    {
                        lblOtpMsg.Text = "A new OTP has been sent.";
                        lblOtpMsg.Style["color"] = "green";
                        txtEnteredOtp.Text = "";
                    }
                    else
                    {
                        lblOtpMsg.Text = res.UserMessage;
                        lblOtpMsg.Style["color"] = "red";
                    }

                    return;
                }

                // VERIFY OTP
                bool isValid = OtpHelper.VerifyOtp(enteredOtp, record.Hash, record.Salt);

                if (!isValid)
                {
                    repo.DecrementAttempts(record.Id);
                    record = repo.GetOtpById(record.Id);

                    if (record.AttemptsLeft <= 0)
                    {
                        lblOtpMsg.Text = "Too many attempts. Sending new OTP...";
                        lblOtpMsg.Style["color"] = "red";

                        var res = SendNewOtp(mobile);

                        if (res.Success)
                        {
                            lblOtpMsg.Text = "A new OTP has been sent.";
                            lblOtpMsg.Style["color"] = "green";
                            txtEnteredOtp.Text = "";
                        }
                        else
                        {
                            lblOtpMsg.Text = res.UserMessage;
                            lblOtpMsg.Style["color"] = "red";
                        }

                        return;
                    }

                    lblOtpMsg.Text = $"Incorrect OTP. {record.AttemptsLeft} attempts left.";
                    lblOtpMsg.Style["color"] = "red";
                    return;
                }

                // SUCCESS
                repo.MarkUsed(record.Id);

                // Open Password Reset Panel
                pnlStep2.Visible = false;
                pnlStep3.Visible = true;

                AlertHelper.ShowSuccess(this, "OTP Verified", "Please set your new password.");

            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblOtpMsg.Text = "OTP verification failed.";
                lblOtpMsg.Style["color"] = "red";
            }
        }
        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            try
            {
                lblcpwdmsg.Text = "";

                // STEP 1: Validate ASP.NET validators
                Page.Validate("vgStep3");
                if (!Page.IsValid)
                {
                lblcpwdmsg.Text = "Please correct the highlighted errors.";
                    return;
                }

                // STEP 2: Get session mobile
                string mobile = Session["FP_Mobile"]?.ToString();
                if (string.IsNullOrEmpty(mobile))
                {
                    lblcpwdmsg.Text = "Session expired. Please start the process again.";
                    return;
                }
                string uname = Session["UserName"]?.ToString();
                if (string.IsNullOrEmpty(uname))
                {
                    lblcpwdmsg.Text = "Session expired. Please start the process again.";
                    return;
                }

                // STEP 3: Get password values
                string newPassword = txtPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();

                // Server-side password validation (same as regex)
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                        newPassword,
                        "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[\\W_]).{8,}$"))
                {
                    lblcpwdmsg.Text = "Password must be 8+ characters with upper, lower, number & symbol.";
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    lblcpwdmsg.Text = "Passwords do not match.";
                    return;
                }

                // STEP 4: Fetch membership user by mobile
                MembershipUser user = Membership.GetUser(uname);
                if (user == null)
                {
                    lblcpwdmsg.Text = "User not found.";
                    return;
                }

                // STEP 5: Reset password and set new one
                string oldResetToken = user.ResetPassword();
                bool changed = user.ChangePassword(oldResetToken, newPassword);

                if (!changed)
                {
                    lblcpwdmsg.Text = "Unable to update password. Please try again.";
                    return;
                }

                // STEP 6: Success
                AlertHelper.ShowSuccess(this, "Password Updated",
                    "Your password has been reset successfully.", "Login.aspx");

                lblcpwdmsg.Text = "";
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                lblcpwdmsg.Text = "Unexpected error while updating password.";
            }
        }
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
                Session["FP_Mobile"] = mobile;
                Session["FP_OTP_ID"] = newId;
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
    }

}
