<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="APTHS.Profile" %>

<asp:Content ID="Content3" ContentPlaceHolderID="Header" runat="server">
    <link href="assets_v1/css/bootstrap.min.css" rel="stylesheet" />
    <link href="assets_v1/css/Style.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm border-0">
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
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0"><i class="fa fa-user-circle me-2"></i>User Profile</h5>
        </div>
        <div class="card-body">
            <ul class="nav nav-tabs nav-tabs-custom nav-justified" role="tablist">
                <li class="nav-item" role="presentation">
                    <a class="nav-link active" data-bs-toggle="tab" href="#home1" role="tab" aria-selected="true">
                        <span class="d-block d-sm-none"><i class="fas fa-home"></i></span>
                        <span class="d-none d-sm-block">Profile Details</span>
                    </a>
                </li>
                <li class="nav-item" role="presentation">
                    <a class="nav-link" data-bs-toggle="tab" href="#profile1" role="tab" aria-selected="false" tabindex="-1">
                        <span class="d-block d-sm-none"><i class="far fa-user"></i></span>
                        <span class="d-none d-sm-block">Edit Profile</span>
                    </a>
                </li>
            </ul>
            <div class="tab-content p-3 text-muted">
                <div class="tab-pane active show" id="home1" role="tabpanel">
                    <div class="row gy-3">
                        <div class="col-lg-6 col-md-6 col-sm-12">
                            <div class="d-flex justify-content-between">
                                <label class="fw-bold">Full Name:</label>
                                <asp:Label runat="server" ID="lblFullName" ForeColor="Orange"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-12">
                            <div class="d-flex justify-content-between">
                                <label class="fw-bold">Email:</label>
                                <asp:Label runat="server" ID="lblEmail" ForeColor="Orange"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-12">
                            <div class="d-flex justify-content-between">
                                <label class="fw-bold">Phone:</label>
                                <asp:Label runat="server" ID="lblPhone" ForeColor="Orange"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-12">
                            <div class="d-flex justify-content-between">
                                <label class="fw-bold">Role:</label>
                                <asp:Label runat="server" ID="lblRole" ForeColor="Orange"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-12">
                            <div class="d-flex justify-content-between">
                                <label class="fw-bold">District Name:</label>
                                <asp:Label runat="server" ID="lblDistrict" ForeColor="Orange"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-12" id="divSignature" runat="server" visible="false">
                            <div class="d-flex justify-content-between">
                                <label class="form-label">Upload Digital Signature </label>
                                <div class="mt-2">
                                    <asp:Image ID="imgPreview" runat="server" CssClass="img-thumbnail img-thumb-150" Visible="false" />
                                </div>
                            </div>
                        </div>
                        <asp:Label runat="server" ID="lblappuserid" Visible="false" ForeColor="Orange"></asp:Label>
                    </div>
                </div>
                <div class="tab-pane" id="profile1" role="tabpanel">
                    <div class="row g-3">

                        <!-- Full Name -->
                        <div class="col-md-6">
                            <label class="form-label">Full Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditFullName" runat="server"
                                ClientIDMode="Static"
                                CssClass="form-control" />
                            <span id="errFullName" class="text-danger small"></span>
                        </div>

                        <!-- Email -->
                        <div class="col-md-6">
                            <label class="form-label">Email <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditEmail" runat="server"
                                ClientIDMode="Static"
                                CssClass="form-control" TextMode="Email" />
                            <span id="errEmail" class="text-danger small"></span>
                        </div>

                        <!-- Phone -->
                        <div class="col-md-6">
                            <label class="form-label">Phone <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditPhone" runat="server"
                                ClientIDMode="Static"
                                CssClass="form-control" MaxLength="10" />
                            <span id="errPhone" class="text-danger small"></span>
                        </div>

                        <!-- Signature -->
                        <asp:Panel ID="pnlSignature" runat="server" CssClass="col-md-6">
                            <div class="col-md-6">
                                <label class="form-label">Upload Digital Signature (PNG only) <span class="text-danger">*</span></label>
                                <asp:FileUpload ID="fuSignature" runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control" accept=".png" />
                                <small class="text-muted">Max size: 2 MB. PNG only.</small>
                                <span id="errSignature" class="text-danger small"></span>
                            </div>
                        </asp:Panel>

                    </div>

                    <div class="mt-3 text-end">
                        <asp:Button ID="btnSaveProfile" runat="server"
                            ClientIDMode="Static"
                            CssClass="btn btn-success btn-sm"
                            Text="Save"
                            OnClick="btnSaveProfile_Click" />
                    </div>
                    <asp:Label runat="server" ID="lblMsg"  CssClass="text-danger"></asp:Label>
                </div>

                <%--<div class="tab-pane" id="profile1" role="tabpanel">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Full Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditFullName" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
                                ControlToValidate="txtEditFullName"
                                ErrorMessage="Full Name is required."
                                EnableClientScript="false" CssClass="err_msg"
                                Display="Dynamic"
                                ValidationGroup="ProfileSave" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Email <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" TextMode="Email" />
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                                ControlToValidate="txtEditEmail"
                                ErrorMessage="Email is required."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationGroup="ProfileSave" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server"
                                ControlToValidate="txtEditEmail"
                                ErrorMessage="Invalid email format."
                                EnableClientScript="false" CssClass="err_msg"
                                Display="Dynamic"
                                ValidationGroup="ProfileSave"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Phone <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditPhone" runat="server" CssClass="form-control" MaxLength="10" />
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server"
                                ControlToValidate="txtEditPhone"
                                ErrorMessage="Phone number is required."
                                EnableClientScript="false"
                                CssClass="err_msg"
                                Display="Dynamic"
                                ValidationGroup="ProfileSave" />
                            <asp:RegularExpressionValidator ID="revPhone" runat="server"
                                ControlToValidate="txtEditPhone"
                                ErrorMessage="Enter a valid 10-digit phone number."
                                EnableClientScript="false"
                                CssClass="err_msg"
                                Display="Dynamic"
                                ValidationGroup="ProfileSave"
                                ValidationExpression="^\d{10}$" />
                        </div>
                        <div class="col-md-6">
                            <asp:Panel ID="pnlSignature" runat="server" CssClass="col-md-6">
                                <label class="form-label">Upload Digital Signature (PNG only) <span class="text-danger">*</span></label>
                                <asp:FileUpload ID="fuSignature" runat="server" CssClass="form-control" accept=".png" />
                                <small class="text-muted">Max size: 2 MB. PNG only.</small>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="mt-3 text-end ">
                        <asp:Button ID="btnSaveProfile" runat="server" CssClass="btn btn-success btn-sm btn-save-profile"
                            Text="Save" ValidationGroup="ProfileSave" OnClick="btnSaveProfile_Click" />
                    </div>
                </div>--%>
            </div>
        </div>
        <script src='<%= ResolveUrl("~/assets_v1/js/bootstrap.bundle.min.js") %>'></script>
        <script src="<%= ResolveUrl("~/assets_v1/js/profile-validation.js") %>"></script>

    </div>
</asp:Content>
