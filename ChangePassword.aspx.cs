using APTHS.AppCode.Security;
using APTHS.Helpers;
using System;
using System.Linq;
using System.Web.Security;

namespace APTHS
{
    public partial class ChangePassword : GlobalPages
    {
        #region Events

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            try
            {
                // ✅ JWT + Role validation (single place)
                AccessControlHelper.ValidateJwtAndRole(new[]
                {
                    "Admin",
                    "Homestay",
                    "SP",
                    "DTO",
                    "DLC",
                    "B&B",
                    "CEO"
                });
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ClearFields();
                ForceLogout();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnChangePasswordUser_Click(object sender, EventArgs e)
        {
            // 🔁 Reset alert (hide by default)
            errorAlert.Attributes["class"] =
                "alert alert-danger alert-dismissible fade show d-none";

            try
            {
                string oldPassword = txtOldPassword.Text.Trim();
                string newPassword = txtNewPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();

                // 🔹 Required validations
                if (!ValidationHelper.IsRequired(oldPassword))
                {
                    ShowMessage("Please enter your old password.", false);
                    return;
                }

                if (!ValidationHelper.IsRequired(newPassword))
                {
                    ShowMessage("Please enter new password.", false);
                    return;
                }

                if (!ValidationHelper.IsRequired(confirmPassword))
                {
                    ShowMessage("Please enter confirm password.", false);
                    return;
                }

                // 🔹 Password policy validation
                if (!ValidationHelper.IsValidPassword(newPassword))
                {
                    ShowMessage(
                        "Password must be at least 8 characters and include uppercase, lowercase, number, and special character.",
                        false);
                    return;
                }

                // 🔹 New & confirm match
                if (!newPassword.Equals(confirmPassword))
                {
                    ShowMessage("New password and confirmation password do not match.", false);
                    return;
                }

                // 🔹 NEW CONDITION (IMPORTANT)
                // Old password & new password should NOT be same
                if (oldPassword.Equals(newPassword))
                {
                    ShowMessage("New password must be different from old password.", false);
                    return;
                }

                // 🔹 Get current user
                MembershipUser currentUser = Membership.GetUser();

                if (currentUser == null)
                {
                    ShowMessage("Session expired. Please login again.", false);
                    ForceLogout();
                    return;
                }

                // 🔐 CORE LOGIC:
                bool isChanged = currentUser.ChangePassword(oldPassword, newPassword);

                if (isChanged)
                {
                    // ✅ Old password correct → password changed
                    ShowMessage("Password changed successfully.", true);
                    ClearFields();
                }
                else
                {
                    // ❌ Old password wrong → change NOT allowed
                    ShowMessage("Old password is incorrect.", false);
                }
            }
            catch (MembershipPasswordException ex)
            {
                ErrorLogger.Log(ex);
                ShowMessage("Password change failed due to policy restrictions.", false);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowMessage("Unexpected error occurred. Please try again later.", false);
            }
        }

        #endregion

        #region Helper Methods

        private void ShowMessage(string message, bool success)
        {
            // Set message
            lblError.Text = message;

            // Set alert color
            errorAlert.Attributes["class"] = success
                ? "alert alert-success alert-dismissible fade show"
                : "alert alert-danger alert-dismissible fade show";

            // Set label styling
            lblError.CssClass = success
                ? "fw-bold fs-6 text-success"
                : "fw-semibold fs-6 text-danger";
        }


        private void ClearFields()
        {
            txtOldPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
        }

        #endregion
    }
}
