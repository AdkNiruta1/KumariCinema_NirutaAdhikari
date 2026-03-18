<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheatreCityHall.aspx.cs" Inherits="KumariCinemas1.TheatreCityHallDetails" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>TheatreCityHall Details</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: 'Segoe UI', sans-serif; background: #f0f2f5; }
        .header { background: linear-gradient(135deg, #1a1a2e, #16213e); padding: 15px 30px; color: white; display: flex; justify-content: space-between; align-items: center; }
        .header h1 { font-size: 22px; color: #e94560; }
        .header a { color: #aaa; text-decoration: none; font-size: 13px; }
        .header a:hover { color: #e94560; }
        .container { max-width: 1100px; margin: 30px auto; padding: 0 20px; }
        .form-card { background: white; border-radius: 12px; padding: 25px 30px; box-shadow: 0 2px 15px rgba(0,0,0,0.1); margin-bottom: 25px; }
        .form-card h2 { font-size: 20px; color: #1a1a2e; margin-bottom: 20px; padding-bottom: 10px; border-bottom: 2px solid #e94560; }
        .form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin-bottom: 15px; }
        .form-group { display: flex; flex-direction: column; }
        .form-group label { font-size: 13px; font-weight: 600; color: #555; margin-bottom: 5px; }
        .form-group select { padding: 8px 12px; border: 1px solid #ddd; border-radius: 6px; font-size: 14px; outline: none; background: white; transition: border 0.2s; }
        .form-group select:focus { border-color: #e94560; }
        .update-note { font-size: 12px; color: #888; font-style: italic; margin-bottom: 10px; }
        .btn-group { display: flex; gap: 10px; flex-wrap: wrap; margin-top: 15px; }
        .btn { padding: 9px 20px; border: none; border-radius: 6px; font-size: 14px; font-weight: 600; cursor: pointer; transition: all 0.2s; }
        .btn-add    { background: #28a745; color: white; } .btn-add:hover    { background: #218838; }
        .btn-update { background: #007bff; color: white; } .btn-update:hover { background: #0056b3; }
        .btn-delete { background: #dc3545; color: white; } .btn-delete:hover { background: #c82333; }
        .btn-clear  { background: #6c757d; color: white; } .btn-clear:hover  { background: #545b62; }
        .msg-success { color: #155724; background: #d4edda; border: 1px solid #c3e6cb; padding: 10px 15px; border-radius: 6px; font-weight: bold; margin-top: 15px; display: block; font-size: 14px; }
        .msg-error   { color: #721c24; background: #f8d7da; border: 1px solid #f5c6cb; padding: 10px 15px; border-radius: 6px; font-weight: bold; margin-top: 15px; display: block; font-size: 14px; }
        .grid-card { background: white; border-radius: 12px; padding: 25px 30px; box-shadow: 0 2px 15px rgba(0,0,0,0.1); }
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
        <div class="form-card">
            <h2>🏛️ TheatreCityHall Details</h2>

            <div class="form-grid">
                <div class="form-group">
                    <label>Theatre (Foreign Key)</label>
                    <asp:DropDownList ID="ddlTheatreId" runat="server"/>
                </div>
                <div class="form-group">
                    <label>Hall (Foreign Key)</label>
                    <asp:DropDownList ID="ddlHallId" runat="server"/>
                </div>
            </div>

            <div class="form-grid">
                <div class="form-group">
                    <label>Current Show (Foreign Key)</label>
                    <asp:DropDownList ID="ddlShowId" runat="server"/>
                </div>
                <div class="form-group">
                    <label>New Show (Foreign Key — For Update Only)</label>
                    <asp:DropDownList ID="ddlNewShowId" runat="server"/>
                </div>
            </div>
            <p class="update-note">* For UPDATE: select Theatre + Hall + Current Show to identify record, then select New Show to replace it.</p>

            <div class="btn-group">
                <asp:Button CssClass="btn btn-add"    Text="Add"    runat="server" OnClick="InsertTCH"/>
                <asp:Button CssClass="btn btn-update" Text="Update" runat="server" OnClick="UpdateTCH"/>
                <asp:Button CssClass="btn btn-delete" Text="Delete" runat="server" OnClick="DeleteTCH"/>
                <asp:Button CssClass="btn btn-clear"  Text="Clear"  runat="server" OnClick="ClearFields"/>
            </div>
            <asp:Label ID="lblMessage" runat="server" Text="" style="margin-top:15px;"/>
        </div>

        <div class="grid-card">
            <h3>📋 All TheatreCityHall Records</h3>
            <div class="grid-wrapper">
                <asp:GridView ID="GridViewTCH" runat="server" AutoGenerateColumns="true"
                    BorderStyle="None" GridLines="None" Width="100%"/>
            </div>
        </div>
    </form>
    </div>
</body>
</html>