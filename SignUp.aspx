<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="APTHS.SignUp" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Sign Up</title>
    <link rel="shortcut icon" href="<%= ResolveUrl("~/assets_v1/images/mb-homestay.png") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/assets_v1/css/Style.css") %>" />
    <link href="<%= ResolveUrl("~/assets_v1/css/all.min.css") %>" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/assets_v1/css/v4-shims.min.css") %>" rel="stylesheet" />
    <link rel="preload" href="<%= ResolveUrl("~/assets_v1/webfonts/fa-solid-900.woff2") %>" as="font" type="font/woff2" crossorigin="anonymous" />
    <script src="<%= ResolveUrl("~/assets_v1/js/signup-validation.js") %>"></script>
    <script src="<%= ResolveUrl("~/assets_v1/js/signup-ui.js") %>"></script>
</head>
<body class="ss_bgimg">
    <div class="wrapper">
        <form id="form1" runat="server" autocomplete="off">
            <asp:Panel ID="pnlRegisterForm" runat="server">
                <asp:HiddenField ID="hfCaptcha" runat="server" />
                <asp:HiddenField ID="hfEstablishmentChanged" runat="server" />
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
                    <h2 class="ss-heading-title">Sign Up
                    </h2>
                    <p class="ss-heading-subtitle">
                        Create your Homestay Portal account
                    </p>
                </div>
                <!-- Establishment Type -->
                <div class="input-group">
                    <i class="fa fa-building"></i>
                    <%-- <asp:DropDownList runat="server" ID="ddlEstablishment" CssClass="form-control ss_regdwn"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlEstablishment_SelectedIndexChanged">
                        <asp:ListItem Text="Select Establishment" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Homestay" Value="Homestay"></asp:ListItem>
                        <asp:ListItem Text="B&B" Value="B&B"></asp:ListItem>
                    </asp:DropDownList>--%>
                    <asp:DropDownList
                        ID="ddlEstablishment"
                        runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control ss_regdwn" 
                         
                        >
                        <asp:ListItem Text="Select Establishment" Value="0" />
                        <asp:ListItem Text="Homestay" Value="Homestay" />
                        <asp:ListItem Text="B&B" Value="B&B" />
                    </asp:DropDownList>

                    <span id="errEstablishment" class="field-error"></span>
                </div>
                <!-- B&B Type (Sub Role) -->
                <div class="input-group hidden" id="divSubRole" runat="server">
                    <i class="fa fa-user-tag"></i>
                    <asp:DropDownList ID="ddlSubRole" runat="server" ClientIDMode="Static"
                        CssClass="form-control ss_regdwn">
                        <asp:ListItem Text="Select B&B Type" Value="0" />
                        <asp:ListItem Text="Owner" Value="Owner" />
                        <asp:ListItem Text="Aggregator" Value="Aggregator" />
                        <asp:ListItem Text="Promoter" Value="Promoter" />
                    </asp:DropDownList>

                    <span id="errSubRole" class="field-error"></span>
                </div>
                <!-- Owner Name -->
                <div class="input-group">
                    <i class="fa fa-user"></i>
                    <asp:TextBox ID="txtOwnerName" runat="server" CssClass="form-control" placeholder="Owner Name" AutoCompleteType="Disabled" ClientIDMode="Static" ></asp:TextBox>
                    <span id="errOwnerName" class="field-error"></span>
                </div>
                <!-- Mobile -->
                <div class="input-group">
                    <i class="fa fa-mobile"></i>
                    <asp:TextBox ID="txtOwnerMobile" runat="server" MaxLength="10" CssClass="form-control" AutoCompleteType="Disabled" ClientIDMode="Static"
                        placeholder="Mobile Number"></asp:TextBox>
                    <span id="errMobile" class="field-error"></span>
                </div>
                <!-- Email -->
                <div class="input-group">
                    <i class="fa fa-envelope"></i>
                    <asp:TextBox ID="txtOwnerEmail" runat="server" CssClass="form-control" AutoCompleteType="Disabled" ClientIDMode="Static"
                        placeholder="Email Address" TextMode="Email"></asp:TextBox>
                    <span id="errEmail" class="field-error"></span>
                </div>
                <!-- Password -->
                <div class="row">
                    <div class="col-lg-6">
                        <div class="input-group">
                            <i class="fa fa-lock"></i>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"  ClientIDMode="Static"
                                placeholder="Password" TextMode="Password" AutoCompleteType="Disabled"></asp:TextBox>
                            <span class="toggle-password" data-target="txtPassword">
                                <i class="fa fa-eye"></i>
                            </span>
                            <span id="errPassword" class="field-error"></span>
                        </div>
                    </div>

                    <!-- Confirm Password -->
                    <div class="col-lg-6">
                        <div class="input-group">
                            <i class="fa fa-lock"></i>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control"  ClientIDMode="Static"
                                placeholder="Confirm Password" TextMode="Password" AutoCompleteType="Disabled"></asp:TextBox>
                            <span class="toggle-password" data-target="txtConfirmPassword">
                                <i class="fa fa-eye"></i>
                            </span>
                            <span id="errConfirmPwd" class="field-error"></span>
                        </div>
                    </div>
                </div>
                <!-- CAPTCHA -->
                <div class="col-lg-6">
                    <div class="input-group">
                        <asp:Image ID="imgCaptcha" runat="server" AlternateText="Captcha" CssClass="captcha-img-border" />
                        <asp:ImageButton runat="server" ID="btnRefreshCaptcha" ImageUrl="~/assets/images/refresh.png"
                            CssClass="btn-refresh captcha-refresh-btn" />
                        <i class="fa fa-robot"></i>
                        <asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-control" placeholder="Enter CAPTCHA" AutoCompleteType="Disabled" ClientIDMode="Static"
                            MaxLength="6"></asp:TextBox>
                        <span id="errCaptcha" class="field-error"></span>
                    </div>
                </div>
                <!-- Submit Button -->
                <asp:Button runat="server" ID="btnRegister" CssClass="button"
                    OnClick="btnRegister_Click" ValidationGroup="validcheck" ClientIDMode="Static"
                    Text="SEND OTP & CONTINUE " ForeColor="White" Font-Size="Small" />
                <br />
                <div id="globalErrorBox" runat="server" class="global-error" visible="false">
                    <span id="lblGlobalError" runat="server"></span>
                </div>
                <br />
                <a href="/Login.aspx" class="learn-more login-btn">
                    <span class="circle" aria-hidden="true">
                        <span class="icon arrow"></span>
                    </span>
                    <span class="button-text">Login</span>
                </a>
            </asp:Panel>
            <asp:Panel ID="pnlOtp" runat="server" Visible="false">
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

                <h5 class="ss_otphdr">Verify Your Mobile</h5>

                <p class="ss_otppara">
                    Please Enter The Verification Code We Sent To
                    <asp:Label ID="lblOTPMobileNumber" runat="server"></asp:Label>
                </p>

                <div class="row">
                    <div class="col-lg-6">
                        <div class="input-group">
                            <i class="fa fa-key"></i>

                            <!-- FIXED OTP TEXTBOX (NO JS ERRORS) -->
                            <asp:TextBox
                                ID="txtEnteredOtp"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="6"
                                placeholder="Enter 6-digit OTP"
                                TextMode="Number"
                                inputmode="numeric"
                                pattern="[0-9]*"
                                ClientIDMode="Static"
                                >
                            </asp:TextBox>
                            <span id="errOtp" class="field-error"></span>
                        </div>
                    </div>
                </div>

                <div>
                    <asp:Label runat="server" ID="lblMsg" CssClass="lbl-msg" ClientIDMode="Static"></asp:Label>
                    <br />
                </div>

                <div class="ss_otpbtn">
                    <asp:Button
                        ID="btnVerifyOtp"
                        runat="server"
                        Text="Submit OTP"
                        CssClass="ss_verifybtn"
                        OnClientClick="return validateOtp();"
                        ValidationGroup="verifyOtpGroup" ClientIDMode="Static" />

                    <asp:Button
                        ID="btnResendOtp"
                        runat="server"
                        Text="Re-Send Code"
                        CssClass="ss_recntbtn"
                        OnClick="btnResendOtp_Click" ClientIDMode="Static" />
                </div>
            </asp:Panel>

        </form>
    </div>
</body>
</html>
