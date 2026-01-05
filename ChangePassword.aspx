<%@ Page Title="Change Password" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="APTHS.ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">
        <div class="row justify-content-center">

            <!-- MAIN CONTENT -->
            <div class="col-12 col-md-8 col-lg-6 col-xl-4 py-5">

                <!-- CARD -->
                <div class="card shadow border-0">

                    <!-- HEADER -->
                    <div class="card-header bg-warning text-dark text-center fw-bold fs-5">
                        <i class="fa fa-key me-2"></i>Change Password
                    </div>

                    <div class="card-body px-4 py-4">

                        <!-- OLD PASSWORD -->
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Old Password</label>

                            <div class="input-group ss_inptg">
                                <span class="input-group-text ss_ipt">
                                    <i class="fa fa-lock"></i>
                                </span>

                                <asp:TextBox
                                    ID="txtOldPassword"
                                    runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control s_fcinput"
                                    TextMode="Password"
                                    placeholder="Enter old password" />
                            </div>

                            <small id="errOldPassword" class="text-danger"></small>
                        </div>

                        <!-- NEW PASSWORD -->
                        <div class="mb-3">
                            <label class="form-label fw-semibold">New Password</label>

                            <div class="input-group ss_inptg">
                                <span class="input-group-text ss_ipt">
                                    <i class="fa fa-lock"></i>
                                </span>

                                <asp:TextBox
                                    ID="txtNewPassword"
                                    runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control s_fcinput"
                                    TextMode="Password"
                                    placeholder="Enter new password" />
                            </div>

                            <small id="errNewPassword" class="text-danger"></small>
                        </div>

                        <!-- CONFIRM PASSWORD -->
                        <div class="mb-4">
                            <label class="form-label fw-semibold">Confirm New Password</label>

                            <div class="input-group ss_inptg">
                                <span class="input-group-text ss_ipt">
                                    <i class="fa fa-lock"></i>
                                </span>

                                <asp:TextBox
                                    ID="txtConfirmPassword"
                                    runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control s_fcinput"
                                    TextMode="Password"
                                    placeholder="Re-enter new password" />
                            </div>

                            <small id="errConfirmPassword" class="text-danger"></small>
                        </div>

                        <!-- SUBMIT BUTTON -->
                        <div class="d-grid">
                            <asp:Button
                                ID="btnChangePasswordUser"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="btn btn-warning fw-bold text-dark"
                                Text="Change Password"
                                OnClick="btnChangePasswordUser_Click" />
                        </div>
                        <br />
                        <div
                            id="errorAlert"
                            runat="server"
                            class="alert alert-danger alert-dismissible fade show d-none"
                            role="alert">
                            <asp:Label
                                ID="lblError"
                                runat="server">
                            </asp:Label>
                            <button
                                type="button"
                                class="btn-close"
                                data-bs-dismiss="alert"
                                aria-label="Close">
                            </button>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <!-- External JS (CSP safe) -->
    <script src="<%= ResolveUrl("~/assets_v1/js/change-password-validation.js") %>"></script>

</asp:Content>

