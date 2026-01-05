<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="APTHS.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="description" content="Login to AP Homestay & BnB Registration Portal" />
    <meta name="author" content="AP Tourism Department" />
    <link rel="shortcut icon" href="<%= ResolveUrl("~/assets_v1/images/mb-homestay.png") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/assets_v1/css/Style.css") %>" />
    <link href="<%= ResolveUrl("~/assets_v1/css/all.min.css") %>" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/assets_v1/css/v4-shims.min.css") %>" rel="stylesheet" />
    <link rel="preload" href="<%= ResolveUrl("~/assets_v1/webfonts/fa-solid-900.woff2") %>" as="font" type="font/woff2" crossorigin="anonymous" />
    <link href="<%= ResolveUrl("~/assets_v1/css/login.css") %>" rel="stylesheet" />
    <title>Login | AP Homestay Portal</title>
</head>
<body class="ss_bgimg">
    <div class="wrapper">
        <form id="form1" runat="server" autocomplete="off">
            <asp:HiddenField ID="hfCaptcha" runat="server" ClientIDMode="Static" />
            <!-- Mobile Header -->
            <div class="row mt-3 no_desktop">
                <div class="col-lg-4">
                    <img src="assets/images/mb-logo.png"
                        alt="aptdc"
                        class="mb-aptdc" />
                </div>
                <div class="col-lg-4"></div>
                <div class="col-lg-4">
                    <img src="assets/images/mb-favicon.png"
                        class="mb-favicon" />
                </div>
            </div>
            <!-- Logo -->
            <div class="ss_block">
                <img src="assets/images/mb-homestay.png"
                    alt="logo"
                    class="ss_aplogo no_mobile" />

                <img src="assets/images/mb-homestay.png"
                    class="ss_mbhomestay no_desktop" />
            </div>
            <!-- Heading -->
            <div class="ss_heading text-center mt-10 mb-20">
                <h2 class="login-title">Login</h2>
                <p class="login-subtitle">
                    Access your Homestay Portal account
                </p>
            </div>
            <!-- Username -->
            <div class="input-group">
                <i class="fa-solid fa-user"></i>
                <asp:TextBox ID="txtUserIdentifier"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Email / Mobile Number"
                    AutoCompleteType="Disabled" ClientIDMode="Static" />
                <span id="errUser" class="err_msg"></span>

            </div>
            <!-- Password -->
            <div class="input-group">
                <i class="fa-solid fa-lock"></i>

                <asp:TextBox ID="txtPassword"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Password"
                    TextMode="Password"
                    AutoCompleteType="Disabled"
                    data-role="password" ClientIDMode="Static" />
                <span id="errPassword" class="err_msg"></span>
            </div>
            <!-- CAPTCHA -->
            <div class="input-group captcha-group">

                <asp:Image ID="imgCaptcha"
                    runat="server"
                    AlternateText="Captcha"
                    CssClass="captcha-img"
                    data-role="captcha-img" ClientIDMode="Static" />

                <!-- refresh icon (NO inline JS) -->
                <asp:Image ID="btnNewRefresh"
                    runat="server"
                    ImageUrl="~/assets/images/refresh.png"
                    CssClass="btn-refresh"
                    data-role="captcha-refresh" ClientIDMode="Static" />

                <i class="fa-solid fa-robot"></i>

                <asp:TextBox ID="txtCaptcha"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Enter CAPTCHA"
                    MaxLength="6"
                    AutoCompleteType="Disabled" ClientIDMode="Static" />

                <span id="errCaptcha" class="err_msg"></span>

            </div>
            <!-- Login Button -->
            <asp:Button ID="btnLogin"
                runat="server"
                Text="Login"
                CssClass="button"
                ValidationGroup="check"
                OnClick="btnLogin_Click" ClientIDMode="Static" />
            <br />
            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="text-danger"
                EnableViewState="false" />
            <br />
            <!-- Links -->
            <a href="SignUp.aspx" class="learn-more login-btn">
                <span class="circle"><span class="icon arrow"></span></span>
                <span class="button-text">Sign Up</span>
            </a>

            <a href="ForgotPassword.aspx" class="learn-more signup-btn lm-forgot">
                <span class="circle"><span class="icon arrow"></span></span>
                <span class="button-text">Forgot Password</span>
            </a>

        </form>
    </div>

    <script src="<%= ResolveUrl("~/assets_v1/js/crypto-js.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/assets_v1/js/login-validation.js") %>"></script>
    <script src="<%= ResolveUrl("~/assets_v1/js/login-security.js") %>"></script>

</body>
</html>
