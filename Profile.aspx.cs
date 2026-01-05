using APTHS.AppCode.Security;
using APTHS.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;


namespace APTHS
{
    public partial class Profile : GlobalPages
    {
        string connectionString = ConfigurationManager.ConnectionStrings["HS"].ConnectionString;
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            try
            {
                // ✅ JWT + Role validation (single place)
                AccessControlHelper.ValidateJwtAndRole(new[]
                {
                    "SP",
                    "DTO",
                    "DLC",
                    "CEO"
                });
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ForceLogout();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                errorAlert.Visible = false;
                if (!IsPostBack)
                {
                    Session["UserName"] = User.Identity.Name;
                    DataTable dt = GetUserProfileData();
                    BindProfileUI(dt);
                    string[] userRoles = Roles.GetRolesForUser(Context.User.Identity.Name);
                    string role = userRoles.Length > 0 ? userRoles[0] : string.Empty;
                    Session["role"] = role;
                    if (role == "DLC" || role == "CEO")
                    {
                        divSignature.Visible = pnlSignature.Visible = true;
                    }
                    else
                    {
                        divSignature.Visible = pnlSignature.Visible = false;
                    }
                }
            }
            catch
            {
                ShowError("Something went wrong. Please try again later.");
            }
        }
        //protected void btnSaveProfile_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string fullName = txtEditFullName.Text.Trim();
        //        string email = txtEditEmail.Text.Trim();
        //        string phone = txtEditPhone.Text.Trim();

        //        // Full name validation
        //        if (!ValidationHelper.IsValidName(fullName))
        //        {
        //            lblMsg.Text = "Full name must contain alphabets only.";
        //            return;
        //        }

        //        // Phone validation
        //        if (!ValidationHelper.IsValidMobile(phone))
        //        {
        //            lblMsg.Text = "Enter valid 10-digit phone number.";
        //            return;
        //        }

        //        // Email validation
        //        if (!string.IsNullOrWhiteSpace(email) && !ValidationHelper.IsValidEmail(email))
        //        {
        //            lblMsg.Text = "Please enter valid email address.";
        //            return;
        //        }

        //        if (GlobalInputValidator.IsUnsafeInput(fullName))
        //        {
        //            lblMsg.Text = "Remark contains invalid or unsafe characters.";
        //            return;
        //        }

        //        if (GlobalInputValidator.IsUnsafeInput(email))
        //        {
        //            lblMsg.Text = "Remark contains invalid or unsafe characters.";
        //            return;
        //        }

        //        if (GlobalInputValidator.IsUnsafeInput(fullName))
        //        {
        //            lblMsg.Text = "Remark contains invalid or unsafe characters.";
        //            return;
        //        }





        //        string signaturePath = imgPreview.ImageUrl; // keep old image if new not uploaded

        //        if (fuSignature.HasFile)
        //        {


        //            string fext = Path.GetExtension(fuSignature.FileName).ToLower();

        //            // ⚠️ ALLOW ONLY PNG AS PER REQUEST
        //            if (fext != ".png")
        //            {
        //                AlertHelper.ShowError(this, "Invalid File", "Only PNG files are allowed.");
        //                return;
        //            }

        //            string errorMessage;

        //            // Strong validation (MIME + Magic Bytes + Size + Dangerous filename)
        //            bool isValid = FileUploadSecurityHelper.ValidateFile(fuSignature.PostedFile, out errorMessage);
        //            if (!isValid)
        //            {
        //                AlertHelper.ShowError(this, "Invalid File", errorMessage);
        //                return;
        //            }


        //            // ✔ Folder create if missing
        //            string folderPath = Server.MapPath("~/Uploads/Signatures/");
        //            if (!Directory.Exists(folderPath))
        //                Directory.CreateDirectory(folderPath);

        //            // ✔ Safe filename
        //            string role = Session["role"]?.ToString() ?? "User";
        //            string appUserId = Session["APPUSERID"]?.ToString() ?? "0";
        //            string ts = DateTime.Now.ToString("yyyyMMddHHmmss");
        //            string ext = Path.GetExtension(fuSignature.FileName).ToLower();
        //            string fileName = $"{role}_{appUserId}_{ts}{ext}";
        //            string fullPath = Path.Combine(folderPath, fileName);

        //            // ✔ Save with transparent background
        //            using (Bitmap original = new Bitmap(fuSignature.PostedFile.InputStream))
        //            {
        //                Color bg = original.GetPixel(0, 0);
        //                original.MakeTransparent(bg);
        //                original.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);
        //            }

        //            signaturePath = "~/Uploads/Signatures/" + fileName;
        //        }

        //        // -------------------------
        //        // STEP 3: Update user profile in database
        //        // -------------------------
        //        using (SqlConnection con = new SqlConnection(connectionString))
        //        {
        //            SqlCommand cmd = new SqlCommand("sp_UpdateAppUser", con);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@UserName", Session["UserName"]?.ToString() ?? "");
        //            cmd.Parameters.AddWithValue("@FullName", fullName);
        //            cmd.Parameters.AddWithValue("@Email", email);
        //            cmd.Parameters.AddWithValue("@PhoneNumber", phone);
        //            cmd.Parameters.AddWithValue("@DigitalSignaturePath", (object)signaturePath ?? DBNull.Value);

        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //            con.Close();
        //        }

        //        // -------------------------
        //        // STEP 4: Success message
        //        // -------------------------
        //        string successScript = "Swal.fire({ " +
        //               "title: 'Profile Updated', " +
        //               "text: 'Your profile has been saved successfully.', " +
        //               "icon: 'success'" +
        //               "}).then(function() { window.location.href = 'Profile.aspx'; });";

        //        ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", successScript, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogger.Log(ex);
        //        AlertHelper.ShowError(this, "Error", "Unable to update profile. Please try again.");
        //    }
        //}


        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                // Reset message
                ClearMessage();

                string fullName = txtEditFullName.Text.Trim();
                string email = txtEditEmail.Text.Trim();
                string phone = txtEditPhone.Text.Trim();

                /* =========================
                   STEP 1: BASIC VALIDATION
                ========================= */

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    ShowError("Full name is required.");
                    return;
                }

                if (!ValidationHelper.IsValidName(fullName))
                {
                    ShowError("Full name must contain alphabets only.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(phone))
                {
                    ShowError("Phone number is required.");
                    return;
                }

                if (!ValidationHelper.IsValidMobile(phone))
                {
                    ShowError("Enter a valid 10-digit phone number.");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(email) &&
                    !ValidationHelper.IsValidEmail(email))
                {
                    ShowError("Please enter a valid email address.");
                    return;
                }

                /* =========================
                   STEP 2: SECURITY VALIDATION
                ========================= */

                if (GlobalInputValidator.IsUnsafeInput(fullName) ||
                    GlobalInputValidator.IsUnsafeInput(email) ||
                    GlobalInputValidator.IsUnsafeInput(phone))
                {
                    ShowError("Input contains invalid or unsafe characters.");
                    return;
                }

                /* =========================
                   STEP 3: SIGNATURE UPLOAD
                ========================= */

                string signaturePath = imgPreview.ImageUrl; // keep existing

                if (fuSignature.HasFile)
                {
                    string extension = Path.GetExtension(fuSignature.FileName).ToLower();

                    if (extension != ".png")
                    {
                        ShowError("Only PNG files are allowed for signature.");
                        return;
                    }

                    if (!FileUploadSecurityHelper.ValidateFile(
                        fuSignature.PostedFile, out string errorMessage))
                    {
                        ShowError(errorMessage);
                        return;
                    }

                    string folderPath = Server.MapPath("~/Uploads/Signatures/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string role = Session["role"]?.ToString() ?? "User";
                    string userId = Session["APPUSERID"]?.ToString() ?? "0";
                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");

                    string fileName = $"{role}_{userId}_{timeStamp}.png";
                    string fullPath = Path.Combine(folderPath, fileName);

                    using (Bitmap bmp = new Bitmap(fuSignature.PostedFile.InputStream))
                    {
                        Color bg = bmp.GetPixel(0, 0);
                        bmp.MakeTransparent(bg);
                        bmp.Save(fullPath, ImageFormat.Png);
                    }

                    signaturePath = "~/Uploads/Signatures/" + fileName;
                }

                /* =========================
                   STEP 4: DATABASE UPDATE
                ========================= */

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateAppUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", Session["UserName"] ?? "");
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phone);
                    cmd.Parameters.AddWithValue(
                        "@DigitalSignaturePath",
                        string.IsNullOrEmpty(signaturePath) ? (object)DBNull.Value : signaturePath
                    );

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                /* =========================
                   STEP 5: SUCCESS MESSAGE
                ========================= */

                ShowSuccess("Your profile has been updated successfully.");
                DataTable dt = GetUserProfileData();
                BindProfileUI(dt);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                ShowError("Unable to update profile. Please try again later.");
            }
        }

        private DataTable GetUserProfileData()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetUserDetails", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserName", Context.User.Identity.Name);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                throw; // caller handle chesthundi
            }

            return dt;
        }
        private void BindProfileUI(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            lblFullName.Text = GetValueOrNA(row["FullName"]);
            lblEmail.Text = GetValueOrNA(row["Email"]);
            lblPhone.Text = GetValueOrNA(row["PhoneNumber"]);
            lblRole.Text = GetValueOrNA(row["RoleName"]);
            lblDistrict.Text = GetValueOrNA(row["District_Name"]);

            string appUserId = GetValueOrNA(row["APPUSERID"]);
            lblappuserid.Text = appUserId;
            Session["APPUSERID"] = appUserId;

            txtEditFullName.Text = row["FullName"]?.ToString();
            txtEditEmail.Text = row["Email"]?.ToString();
            txtEditPhone.Text = row["PhoneNumber"]?.ToString();

            // Digital Signature
            string signStatus = row["SignStatus"]?.ToString();
            string digitalPath = row["DigitalSignaturePath"]?.ToString();

            if (signStatus == "Upload" && !string.IsNullOrEmpty(digitalPath))
            {
                imgPreview.ImageUrl = digitalPath;
                imgPreview.Visible = true;
            }
            else
            {
                imgPreview.Visible = false;
            }

            fuSignature.Visible = true;
        }
     
        private string GetValueOrNA(object value)
        {
            return string.IsNullOrEmpty(value?.ToString()) ? "NA" : value.ToString();
        }
        protected void btnSaveProfile1_Click(object sender, EventArgs e)
        {



            string signaturePath = null;

            if (fuSignature.HasFile)
            {
                string ext = Path.GetExtension(fuSignature.FileName).ToLower();
                if (ext == ".png" && fuSignature.PostedFile.ContentLength <= 1048576) // 1 MB max
                {
                    string folderPath = Server.MapPath("~/Uploads/Signatures/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // ✅ Build custom file name: Role + APPUSERID + Timestamp
                    string userName = Session["role"]?.ToString() ?? "User";
                    string APPUSERID = Session["APPUSERID"]?.ToString() ?? "0";

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string fileName = $"{userName}_{APPUSERID}_{timeStamp}{ext}";
                    string fullPath = Path.Combine(folderPath, fileName);

                    using (Bitmap original = new Bitmap(fuSignature.PostedFile.InputStream))
                    {
                        // ✅ Remove background color
                        Color bgColor = original.GetPixel(0, 0);
                        original.MakeTransparent(bgColor);

                        // ✅ Save new image
                        original.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);
                    }

                    signaturePath = "~/Uploads/Signatures/" + fileName;
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorMessage", "<script>swal.fire({title: 'Error!', text:'Only PNG files under 1 MB are allowed!', 'error'', icon: 'error'})</script>");
                    string errorScript = "Swal.fire({ " +
                      "title: 'Error!', " +
                      "text: 'Only PNG files under 1 MB are allowed!', " +
                      "icon: 'error', " +
                      "confirmButtonText: 'OK'" +
                      "});";
                    ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", errorScript, true);
                }
            }
            else
            {
                // If no new file uploaded, keep existing one
                signaturePath = imgPreview.ImageUrl;
            }

            // ✅ Update Database
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateAppUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", Session["UserName"]?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@FullName", txtEditFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEditEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@PhoneNumber", txtEditPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@DigitalSignaturePath", (object)signaturePath ?? DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            string successScript = "Swal.fire({ " +
                       "title: 'Success Message', " +
                       "text: 'Profile updated Completed', " +
                       "icon: 'success'" +
                       "}).then(function() { window.location.href = 'Profile.aspx'; });";

            ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", successScript, true);



        }
        protected void ShowError(string message)
        {
            lblMsg.Text = message;
            lblMsg.CssClass = "alert alert-danger mt-2";
            lblMsg.Visible = true;
        }
        protected void ShowSuccess(string message)
        {
            lblMsg.Text = message;
            lblMsg.CssClass = "alert alert-success mt-2";
            lblMsg.Visible = true;
        }
        protected void ClearMessage()
        {
            lblMsg.Text = "";
            lblMsg.CssClass = "";
            lblMsg.Visible = false;
        }

    }
}