<%@ Page Language="C#" MasterPageFile="~/Public.Master" AutoEventWireup="true" CodeBehind="reports.aspx.cs" Inherits="APTHS.reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="<%= ResolveUrl("~/assets_v1/css/Style.css") %>" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Maincontain" runat="server">
        <!-- Main Content -->
    <div class="container mt-5 pt-5 main-content">
        <div class="row justify-content-center">
            <div class="col-lg-10">
                <div class="card shadow-lg h-100">
                    <div class="card-header text-white report-card-header-dark">
                        <div class="row">
                            <div class="col-lg-8">
                                <h4 class="card-title mb-0 report-card-title-pad">
                                    <i class="fas fa-chart-bar me-2"></i>Reports Dashboard
                                </h4>
                            </div>
                            <div class="col-lg-4 m-auto text-end">
                            </div>
                        </div>

                    </div>
                    <div class="card-body p-4 table-container">
                        <div class="table-responsive h-100">
                            <table class="table table-striped table-hover h-100">
                               
                                <tbody>
                                    <tr>
                                        <td class="align-middle">
                                            <a href="/Reports/DistrictWiseStatusReport.aspx" >1. District Wise Status Abstract</a>
                                        </td>
                                        <td class="align-middle">
                                            <a href="/Reports/DistrictwiseHomestaysandBnBs.ASPX">2. District wise Homestay/B&B</a>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>







