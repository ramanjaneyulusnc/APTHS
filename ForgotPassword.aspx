<%@ Page Language="C#" Title="Forgot Password | AP Homestay Portal" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="APTHS.ForgotPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <!-- META TAGS (Always first) -->
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="description" content="Login to AP Homestay & BnB Registration Portal" />
    <meta name="author" content="AP Tourism Department" />
    <!-- FAVICON (Load early) -->
    <link rel="shortcut icon" href="<%= ResolveUrl("~/assets_v1/images/mb-homestay.png") %>" />
    <!-- CORE STYLES (Your main UI CSS file) -->
    <link rel="stylesheet" href="<%= ResolveUrl("~/assets_v1/css/Style.css") %>" />
    <script src='<%= ResolveUrl("~/assets_v1/js/jquery-3.7.1.js") %>'></script>
    <script src='<%= ResolveUrl("~/assets_v1/js/main.js") %>'></script>
    <link href="<%= ResolveUrl("~/assets_v1/css/all.min.css") %>" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/assets_v1/css/v4-shims.min.css") %>" rel="stylesheet" />
    <link rel="preload" href="<%= ResolveUrl("~/assets_v1/webfonts/fa-solid-900.woff2") %>" as="font" type="font/woff2" crossorigin="anonymous" />
    <script src='<%= ResolveUrl("~/assets_v1/js/forgot-password-validation.js") %>'></script>
    <script src='<%= ResolveUrl("~/assets_v1/js/password-toggle.js") %>'></script>

</head>
<body class="ss_bgimg">
    <div class="wrapper">
        <form id="form1" runat="server" autocomplete="off">
            <div class="row mt-3 no_desktop">
                <div class="col-lg-4">
                    <img src="assets/images/mb-logo.png" alt="aptdc" class="mb-aptdc img-50" />
                </div>
                <div class="col-lg-4"></div>
                <div class="col-lg-4">
                    <img src="assets/images/mb-favicon.png" class="mb-favicon img-50" />
                </div>
            </div>
            <div class="ss_block">
                <img src="assets/images/mb-homestay.png" alt="logo" class="ss_aplogo no_mobile" />
                <img src="assets/images/mb-homestay.png" class="ss_mbhomestay no_desktop" />
            </div>
            <div class="ss_heading text-center ss-heading">
                <h2 class="ss-heading-title">Forgot Password
                </h2>
                <p class="ss-heading-subtitle">
                    Recover access to your Homestay Portal account
                </p>
            </div>
            <asp:Panel ID="pnlStep1" runat="server">
                <asp:HiddenField ID="hfCaptcha" runat="server" ClientIDMode="Static" />
                <!-- User ID / Mobile -->
                <div class="input-group">
                    <i class="fa-solid fa-user"></i>
                    <asp:TextBox ID="txtUserIdentifier" runat="server" AutoCompleteType="Disabled" ClientIDMode="Static"
                        CssClass="form-control"
                        placeholder="UserID / Mobile Number"></asp:TextBox>
                    <span id="errUser" class="err_msg"></span>
                </div>

                <!-- CAPTCHA -->
                <div class="input-group mt-3">
                    <asp:Image ID="imgCaptcha" runat="server" CssClass="captcha-img" />
                    <asp:ImageButton runat="server" ID="btnRefreshCaptcha" ImageUrl="~/assets/images/refresh.png"
                        CssClass="btn-refresh captcha-refresh-btn" OnClientClick="return false;" />
                    <i class="fa-solid fa-robot"></i>
                    <asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-control" AutoCompleteType="Disabled" ClientIDMode="Static"
                        placeholder="Enter CAPTCHA" MaxLength="6"></asp:TextBox>
                    <span id="errCaptcha" class="err_msg"></span>
                </div>
                <!-- SEND OTP -->
                <asp:Button ID="btnSendOtp" runat="server" ClientIDMode="Static"
                    CssClass="button mt-1"
                    Text="SEND OTP"
                    ValidationGroup="vgStep1" OnClick="btnSendOtp_Click" />
                <br />
                <asp:Label runat="server" ID="lblMsg" CssClass="lbl-msg"></asp:Label>
                <br />
                <a href="/Login.aspx" class="learn-more login-btn">
                    <span class="circle" aria-hidden="true">
                        <span class="icon arrow"></span>
                    </span>
                    <span class="button-text">Login</span>
                </a>
            </asp:Panel>
            <asp:Panel ID="pnlStep2" runat="server" Visible="false">
                <label class="text-info">
                    OTP sent to:        
                </label>
                <asp:Label ID="lblOtpMobile" runat="server"></asp:Label>
                <div class="input-group">
                    <i class="fa-solid fa-key"></i>

                    <asp:TextBox ID="txtEnteredOtp" runat="server" AutoCompleteType="Disabled" ClientIDMode="Static"
                        CssClass="form-control"
                        MaxLength="6" placeholder="Enter 6-digit OTP"></asp:TextBox>
                    <span id="errOtp" class="err_msg"></span>
                    <%--<asp:RequiredFieldValidator ID="rfvOtp" runat="server"
                        ControlToValidate="txtEnteredOtp" EnableClientScript="false" CssClass="err_msg"
                        ErrorMessage="OTP required"
                        ValidationGroup="vgStep2" />

                    <asp:RegularExpressionValidator ID="revOtp" runat="server"
                        ControlToValidate="txtEnteredOtp" EnableClientScript="false" CssClass="err_msg"
                        ValidationExpression="^\d{6}$"
                        ErrorMessage="OTP must be 6 digits"
                        ValidationGroup="vgStep2" />--%>
                </div>
                <!-- Validate OTP -->
                <div class="ss_otpbtn">
                    <asp:Button
                        ID="btnVerifyOtp"
                        runat="server"
                        Text="Submit OTP"
                        CssClass="ss_verifybtn"
                        ValidationGroup="vgStep2" OnClick="btnVerifyOtp_Click" ClientIDMode="Static" />

                    <asp:Button
                        ID="btnResendOtp"
                        runat="server"
                        Text="Re-Send Code"
                        CssClass="ss_recntbtn" OnClick="btnResendOtp_Click" ClientIDMode="Static" /><br />
                    <asp:Label ID="lblOtpMsg" runat="server" CssClass="text-danger mt-2"></asp:Label>

                </div>
            </asp:Panel>
            <asp:Panel ID="pnlStep3" runat="server" Visible="false">
                <div class="input-group mt-4">
                    <i class="fa fa-lock"></i>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" ClientIDMode="Static" AutoCompleteType="Disabled"
                        placeholder="Password" TextMode="Password"></asp:TextBox>
                    <span class="toggle-password" data-target="txtPassword">
                        <i class="fa fa-eye"></i>
                    </span>
                    <span id="errPassword" class="field-error"></span>
                </div>
                <div class="input-group mt-3">
                    <i class="fa fa-lock"></i>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" ClientIDMode="Static" AutoCompleteType="Disabled"
                        placeholder="Confirm Password" TextMode="Password"></asp:TextBox>
                    <span class="toggle-password" data-target="txtConfirmPassword">
                        <i class="fa fa-eye"></i>
                    </span>
                    <span id="errConfirmPwd" class="field-error"></span>
                </div>
                <asp:Button ID="btnUpdatePassword" runat="server"
                    CssClass="button mt-4"
                    Text="UPDATE PASSWORD"
                    ValidationGroup="vgStep3" OnClick="btnUpdatePassword_Click" ClientIDMode="Static" />
                <br />
                <asp:Label runat="server" ID="lblcpwdmsg" CssClass="lbl-cpwd-msg" ClientIDMode="Static"></asp:Label>
            </asp:Panel>
        </form>
    </div>
</body>
</html>
