<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="KumariCinemas1.Home" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Kumari Cinemas Dashboard</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: 'Segoe UI', sans-serif; background: #0a0a1a; color: white; }

        .header {
            background: linear-gradient(135deg, #1a1a2e, #16213e);
            padding: 20px 40px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            border-bottom: 2px solid #e94560;
        }
        .header h1 { color: #e94560; font-size: 32px; letter-spacing: 2px; }
        .header p { color: #aaa; font-size: 14px; }

        .hero {
            background: linear-gradient(135deg, #1a1a2e 0%, #16213e 50%, #0f3460 100%);
            padding: 60px 40px;
            text-align: center;
        }
        .hero h2 { font-size: 48px; color: #e94560; margin-bottom: 10px; }
        .hero p { font-size: 18px; color: #ccc; margin-bottom: 30px; }

        .stats { display: flex; justify-content: center; gap: 20px; flex-wrap: wrap; padding: 40px; }
        .stat-card {
            background: linear-gradient(135deg, #16213e, #0f3460);
            border: 1px solid #e94560;
            border-radius: 12px;
            padding: 25px 35px;
            text-align: center;
            min-width: 160px;
        }
        .stat-card .number { font-size: 36px; font-weight: bold; color: #e94560; }
        .stat-card .label { font-size: 14px; color: #aaa; margin-top: 5px; }

        .menu-section { padding: 20px 40px; }
        .menu-section h3 {
            font-size: 22px; color: #e94560; margin-bottom: 20px;
            border-bottom: 1px solid #e94560; padding-bottom: 10px;
        }
        .menu-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
        }
        .menu-card {
            background: linear-gradient(135deg, #16213e, #1a1a2e);
            border: 1px solid #333;
            border-radius: 12px;
            padding: 25px;
            text-align: center;
            text-decoration: none;
            color: white;
            transition: all 0.3s ease;
            display: block;
        }
        .menu-card:hover {
            border-color: #e94560;
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(233,69,96,0.3);
            color: white;
        }
        .menu-card .icon { font-size: 40px; margin-bottom: 12px; }
        .menu-card .title { font-size: 16px; font-weight: bold; color: #e94560; }
        .menu-card .desc { font-size: 12px; color: #aaa; margin-top: 5px; }

        .footer {
            background: #1a1a2e; text-align: center; padding: 20px;
            color: #aaa; font-size: 13px;
            border-top: 1px solid #333; margin-top: 40px;
        }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <!-- HEADER -->
    <div class="header">
        <div>
            <h1>🎬 KUMARI CINEMAS</h1>
            <p>Nepal's Premier Cinema Experience</p>
        </div>
        <div style="color:#aaa; font-size:13px;">
            Kumari Cinemas Management System
        </div>
    </div>

    <!-- HERO -->
    <div class="hero">
        <h2>Kumari Cinemas Dashboard</h2>
        <p>Manage movies, theatres, bookings and tickets all in one place</p>
    </div>

    <!-- STATS -->
    <div class="stats">
        <div class="stat-card">
            <div class="number"><asp:Label ID="lblUsers" runat="server" Text="0"/></div>
            <div class="label">👤 Total Users</div>
        </div>
        <div class="stat-card">
            <div class="number"><asp:Label ID="lblMovies" runat="server" Text="0"/></div>
            <div class="label">🎬 Total Movies</div>
        </div>
        <div class="stat-card">
            <div class="number"><asp:Label ID="lblTheatres" runat="server" Text="0"/></div>
            <div class="label">🏛️ Total Theatres</div>
        </div>
        <div class="stat-card">
            <div class="number"><asp:Label ID="lblBookings" runat="server" Text="0"/></div>
            <div class="label">🎟️ Total Bookings</div>
        </div>
        <div class="stat-card">
            <div class="number"><asp:Label ID="lblTickets" runat="server" Text="0"/></div>
            <div class="label">🎫 Total Tickets</div>
        </div>
    </div>

    <!-- BASIC FORMS -->
    <div class="menu-section">
        <h3>⚙️ Basic Forms</h3>
        <div class="menu-grid">
            <a href="UserDetails.aspx" class="menu-card">
                <div class="icon">👤</div>
                <div class="title">User Details</div>
                <div class="desc">Manage all registered users</div>
            </a>
            <a href="MovieDetails.aspx" class="menu-card">
                <div class="icon">🎬</div>
                <div class="title">Movie Details</div>
                <div class="desc">Manage movies and genres</div>
            </a>
            <a href="TicketDetails.aspx" class="menu-card">
                <div class="icon">🎫</div>
                <div class="title">Ticket Details</div>
                <div class="desc">Manage ticket information</div>
            </a>
            <a href="ShowTimes.aspx" class="menu-card">
                <div class="icon">🕐</div>
                <div class="title">ShowTimes Details</div>
                <div class="desc">Manage show dates and times</div>
            </a>
            <a href="TheatreCityHall.aspx" class="menu-card">
                <div class="icon">🏛️</div>
                <div class="title">TheatreCityHall Details</div>
                <div class="desc">Manage theatre hall assignments</div>
            </a>
        </div>
    </div>

    <!-- COMPLEX FORMS -->
    <div class="menu-section">
        <h3>📊 Complex Forms</h3>
        <div class="menu-grid">
            <a href="UserTicket.aspx" class="menu-card">
                <div class="icon">🎟️</div>
                <div class="title">User Ticket</div>
                <div class="desc">View user tickets for last 6 months</div>
            </a>
            <a href="TheatreCityHallMovie.aspx" class="menu-card">
                <div class="icon">🎥</div>
                <div class="title">TheatreCityHall Movie</div>
                <div class="desc">View movies by theatre and showtime</div>
            </a>
            <a href="MovieTheatreCityHallOccupancyPerformer.aspx" class="menu-card">
                <div class="icon">📈</div>
                <div class="title">MovieTheatreHallOccupancyPerformer</div>
                <div class="desc">Top 3 theatres by seat occupancy</div>
            </a>
        </div>
    </div>

    <!-- FOOTER -->
    <div class="footer">
        © 2026 Kumari Cinemas Management System | Built with ASP.NET &amp; Oracle
    </div>

</form>
</body>
</html>