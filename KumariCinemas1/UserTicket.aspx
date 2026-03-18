<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="KumariCinemas1.UserTicket" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>User Ticket</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: 'Segoe UI', sans-serif; background: #f0f2f5; }
        .header { background: linear-gradient(135deg, #1a1a2e, #16213e); padding: 15px 30px; color: white; display: flex; justify-content: space-between; align-items: center; }
        .header h1 { font-size: 22px; color: #e94560; }
        .header a { color: #aaa; text-decoration: none; font-size: 13px; }
        .header a:hover { color: #e94560; }
        .container { max-width: 1100px; margin: 30px auto; padding: 0 20px; }
        .filter-card { background: white; border-radius: 12px; padding: 25px 30px; box-shadow: 0 2px 15px rgba(0,0,0,0.1); margin-bottom: 25px; }
        .filter-card h2 { font-size: 20px; color: #1a1a2e; margin-bottom: 20px; padding-bottom: 10px; border-bottom: 2px solid #e94560; }
        .filter-row { display: flex; align-items: center; gap: 15px; flex-wrap: wrap; }
        .filter-row label { font-size: 14px; font-weight: 600; color: #555; }
        .filter-row select { padding: 9px 14px; border: 1px solid #ddd; border-radius: 6px; font-size: 14px; outline: none; min-width: 250px; }
        .filter-row select:focus { border-color: #e94560; }
        .btn-search { padding: 9px 25px; background: #e94560; color: white; border: none; border-radius: 6px; font-size: 14px; font-weight: 600; cursor: pointer; }
        .btn-search:hover { background: #c73652; }
        .grid-card { background: white; border-radius: 12px; padding: 25px 30px; box-shadow: 0 2px 15px rgba(0,0,0,0.1); margin-bottom: 25px; }
        .grid-card h3 { font-size: 18px; color: #1a1a2e; margin-bottom: 15px; padding-bottom: 8px; border-bottom: 2px solid #e94560; }
        .grid-wrapper { overflow-x: auto; }
        table { width: 100%; border-collapse: collapse; font-size: 14px; }
        table th { background: #1a1a2e; color: white; padding: 10px 14px; text-align: left; font-size: 13px; }
        table td { padding: 9px 14px; border-bottom: 1px solid #eee; color: #333; }
        table tr:hover { background: #f8f9fa; }
        table tr:nth-child(even) { background: #fafafa; }
    </style>
</head>
<body>
    <div class="header">
        <h1>🎬 Kumari Cinemas</h1>
        <a href="Home.aspx">← Back to Dashboard</a>
    </div>
    <div class="container">
    <form id="form1" runat="server">
        <div class="filter-card">
            <h2>🎟️ User Ticket Report</h2>
            <div class="filter-row">
                <label>Select User:</label>
                <asp:DropDownList ID="ddlUser" runat="server"/>
                <asp:Button CssClass="btn-search" Text="Search" runat="server" OnClick="SearchTickets"/>
            </div>
        </div>
        <div class="grid-card">
            <h3>👤 User Information</h3>
            <div class="grid-wrapper">
                <asp:GridView ID="GridViewUser" runat="server" AutoGenerateColumns="true"
                    BorderStyle="None" GridLines="None" Width="100%"/>
            </div>
        </div>
        <div class="grid-card">
            <h3>🎫 Tickets Bought (Confirmed) in Last 6 Months</h3>
            <div class="grid-wrapper">
                <asp:GridView ID="GridViewTickets" runat="server" AutoGenerateColumns="true"
                    BorderStyle="None" GridLines="None" Width="100%"/>
            </div>
        </div>
    </form>
    </div>
</body>
</html>