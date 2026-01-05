<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="landingpage.aspx.cs" Inherits="APTHS.landingpage" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Homestay - Premium Accommodations</title>
    <link rel="stylesheet" href="<%= ResolveUrl("~/assets_v1/css/bootstrap.min.css") %>" />
    <link href="<%= ResolveUrl("~/assets_v1/css/all.min.css") %>" rel="stylesheet" />
    <link href="<%= ResolveUrl("~/assets_v1/css/v4-shims.min.css") %>" rel="stylesheet" />
    <link rel="preload" href="<%= ResolveUrl("~/assets_v1/webfonts/fa-solid-900.woff2") %>" as="font" type="font/woff2" crossorigin="anonymous" />
    <link href="<%= ResolveUrl("~/assets_v1/css/landing.css") %>" rel="stylesheet" />
    <link rel="shortcut icon" href="<%= ResolveUrl("~/assets_v1/images/favicon.png") %>" />
</head>
<body>
    <!-- Navbar -->
    <nav class="navbar navbar-expand-lg fixed-top">
        <div class="container">
            <!-- Logo / Brand -->
            <a class="navbar-brand fw-bold text-white" href="#home">
                <img src="assets/images/white-logo.png" class="logo-image" />
            </a>
            <a class="nav-link active text-white no_desktop" href="#home">
                <img src="assets/images/favicon.png" class="ap-logo" /></a>
            <!-- Menu Items -->
            <div class="collapse navbar-collapse" id="mainNavbar">
                <ul class="navbar-nav ms-auto mb-2 mb-lg-0">
                    <li class="nav-item">
                        <a class="nav-link active text-white" href="#home">
                            <img src="assets/images/favicon.png" class="ap-logo" /></a>
                    </li>
                </ul>
            </div>
        </div>
    </nav>
    <!-- Hero Banner -->
    <section id="home" class="hero-banner d-flex align-items-center text-center">
        <div class="hero-overlay w-100">
            <div class="container">
                <div class="row min-vh-100 justify-content-center align-items-center">
                    <div class="col-lg-9">

                        <h5 class="fw-semibold hero-txt orange-text">Government of Andhra Pradesh</h5>
                        <h1 class="display-4 fw-bold text-white mb-4">Homestay and Bed & Breakfast Registration Portal
                        </h1>
                        <p class="lead text-white mb-4">
                            Official platform for registering your homestay or bed & breakfast establishment with comprehensive DTO inspection and DLC approval workflow
                        </p>
                        <div class="d-flex justify-content-center gap-3">
                            <a href="/login.aspx" class="btn btn-hero-primary btn-lg ss_btnprimary">Login
                            </a>
                            <a href="/SignUp.aspx" class="btn btn-hero-outline btn-lg">SignUp
                            </a>
                            <a href="/reports.aspx" class="btn btn-hero-outline btn-lg">Reports
                            </a>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </section>
    <section class="workflow-section">
        <div class="container">
            <h2 class="workflow-title">Registration Workflow</h2>
            <p class="workflow-subtitle">Follow our streamlined 5-step process to get your homestay officially registered</p>
            <div class="row justify-content-center position-relative">
                <div class="workflow-line"></div>

                <div class="col-md-2 workflow-step">
                    <div class="workflow-icon">
                        <i class="fa fa-users"></i>
                    </div>
                    <h5>Register & Login</h5>
                    <p>Create your account and verify your mobile and email.</p>
                </div>

                <div class="col-md-2 workflow-step">
                    <div class="workflow-icon">
                        <i class="fa fa-file-text"></i>
                    </div>
                    <h5>Submit Application</h5>
                    <p>Fill in detailed forms about your property and upload required documents.</p>
                </div>

                <div class="col-md-2 workflow-step">
                    <div class="workflow-icon">
                        <i class="fa fa-shield"></i>
                    </div>
                    <h5>DTO Inspection</h5>
                    <p>District Tourism Officer conducts on-site inspection of your property.</p>
                </div>

                <div class="col-md-2 workflow-step">
                    <div class="workflow-icon">
                        <i class="fa fa-check-circle"></i>
                    </div>
                    <h5>DLC Approval</h5>
                    <p>District Level Committee reviews and approves your application.</p>
                </div>

                <div class="col-md-2 workflow-step">
                    <div class="workflow-icon">
                        <i class="fa fa-trophy"></i>
                    </div>
                    <h5>Get Certificate</h5>
                    <p>Receive your official homestay registration certificate.</p>
                </div>
            </div>
        </div>
    </section>
    <div class="container my-5">
        <div id="cardCarousel" class="carousel slide" data-bs-ride="carousel">
            <div class="carousel-inner">
                <!-- First Slide -->
                <div class="carousel-item active">
                    <div class="row g-3">
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img1.jpg" class="card-img" alt="" />
                                <div class="card-overlay">
                                    <h5>Srikakulam</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img2.jpg" class="card-img" alt="" />
                                <div class="card-overlay">
                                    <h5>Vizianagaram</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img3.jpg" class="card-img" alt="" />

                                <div class="card-overlay">
                                    <h5>Visakhapatnam</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img4.jpg" class="card-img" alt="" />

                                <div class="card-overlay">
                                    <h5>Vijayawada</h5>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Second Slide -->
                <div class="carousel-item">
                    <div class="row g-3">
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img5.jpg" class="card-img" alt="" />
                                <div class="card-overlay">
                                    <h5>Guntur</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img6.jpg" class="card-img" alt="" />

                                <div class="card-overlay">
                                    <h5>Anantapuram</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img7.jpg" class="card-img" alt="" />
                                <div class="card-overlay">
                                    <h5>Chittoor</h5>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="card">
                                <img src="assets/images/landing-images/img8.jpg" class="card-img" alt="" />
                                <div class="card-overlay">
                                    <h5>Kurnool</h5>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Controls -->
            <button class="carousel-control-prev" type="button" data-bs-target="#cardCarousel" data-bs-slide="prev">
                <span class="carousel-control-prev-icon"></span>
            </button>
            <button class="carousel-control-next" type="button" data-bs-target="#cardCarousel" data-bs-slide="next">
                <span class="carousel-control-next-icon"></span>
            </button>
        </div>
    </div>
    <div class="container my-5">
        <div class="text-center mb-5">
            <h2 class="fw-bold ">Why Choose Our Platform?</h2>
            <p>A comprehensive, secure, and efficient way to register your homestay with government approval</p>
        </div>
        <div class="row g-4">
            <div class="col-md-3 col-sm-6">
                <div class="feature-card">
                    <div class="feature-icon">
                        <i class="fa fa-file-text"></i>
                    </div>
                    <div class="feature-title">Online Registration</div>
                    <div class="feature-text">
                        Complete your homestay registration entirely online with our step-by-step process.
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6">
                <div class="feature-card">
                    <div class="feature-icon">
                        <i class="fa fa-shield"></i>
                    </div>
                    <div class="feature-title">Official Verification</div>
                    <div class="feature-text">
                        Get verified by District Tourism Officers and approved by District Level Committee.
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6">
                <div class="feature-card">
                    <div class="feature-icon">
                        <i class="fa fa-trophy"></i>
                    </div>
                    <div class="feature-title">Classification System</div>
                    <div class="feature-text">
                        Achieve Silver or Gold classification based on your facilities and services.
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6">
                <div class="feature-card">
                    <div class="feature-icon">
                        <i class="fa fa-check-circle"></i>
                    </div>
                    <div class="feature-title">Digital Certificates</div>
                    <div class="feature-text">
                        Receive official digital certificates valid for 2 years upon approval.
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Hero Banner -->
    <section class="hero-banner position-relative text-center d-flex align-items-center compact-height">
        <!-- Overlay -->
        <div class="hero-overlay position-absolute top-0 start-0 w-100 h-100 dark-overlay"></div>
        <!-- Hero Content -->
        <div class="container position-relative hero-content-overlay">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="col-lg-8">
                    <h1 class="fw-bold text-white mb-3">Ready to Register Your Homestay?</h1>
                    <p class="lead text-white mb-4">
                        Join thousands of registered homestays and start welcoming guests with official government certification
                    </p>
                    <a href="login.aspx" class="btn btn-hero-primary btn-lg">Get Started Now &rarr;
                    </a>
                </div>
            </div>
        </div>
    </section>
    <div class="container py-5">
        <div class="row text-center g-4">

            <!-- Help Desk -->
            <div class="col-md-4">
                <div class="d-flex flex-column align-items-center">
                    <div class="rounded-circle bg-danger p-3 mb-3 d-flex align-items-center justify-content-center contact-icon-circle">
                        <i class="fa fa-phone text-primary fs-3"></i>
                    </div>
                    <h5>Help Desk</h5>
                    <p class="mb-0 fw-semibold">0866-2555525, 2555524</p>
                    <small>Mon-Fri, 9 AM - 6 PM</small>
                </div>
            </div>

            <!-- Email Support -->
            <div class="col-md-4">
                <div class="d-flex flex-column align-items-center">
                    <div class="rounded-circle bg-danger p-3 mb-3 d-flex align-items-center justify-content-center contact-icon-circle">
                        <i class="fa fa-envelope text-primary fs-3"></i>
                    </div>
                    <h5>Email Support</h5>
                    <%--                    <p class="mb-0 fw-semibold">helpdesk@aptdc.in</p>--%>
                    <p class="mb-0 fw-semibold">helpdesk [at] aptdc [dot] in</p>


                    <small>Response within 24 hours</small>
                </div>
            </div>

            <!-- Processing Time -->
            <div class="col-md-4">
                <div class="d-flex flex-column align-items-center">
                    <div class="rounded-circle bg-danger p-3 mb-3 d-flex align-items-center justify-content-center contact-icon-circle">
                        <i class="fa fa-clock-o text-primary fs-3"></i>
                    </div>
                    <h5>Processing Time</h5>
                    <p class="mb-0 fw-semibold">15-30 days</p>
                    <small>After document submission</small>
                </div>
            </div>

        </div>
    </div>
    <footer class="bg-dark text-white py-3">
        <div class="container">
            <div class="text-center">
                <small>&copy; <%: DateTime.Now.Year %> Homestay. All rights reserved.</small>
            </div>
        </div>
    </footer>
    <script src='<%= ResolveUrl("~/assets_v1/js/bootstrap.bundle.min.js") %>'></script>
    <script src='<%= ResolveUrl("~/assets_v1/js/main.js") %>'></script>
</body>
</html>
