using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace KumariCinemas1
{
    public partial class TicketDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { LoadBookingDropdown(); LoadTickets(); }
        }

        void LoadBookingDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT B.BOOKING_ID,
                               B.BOOKING_ID || ' - ' || U.USERNAME || ' (' || B.BOOKING_STATUS || ')' AS DISPLAY
                        FROM BOOKING_3 B
                        JOIN USER_3 U ON B.USER_ID = U.USER_ID
                        ORDER BY B.BOOKING_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlBookingId.DataSource = dt;
                    ddlBookingId.DataTextField = "DISPLAY";
                    ddlBookingId.DataValueField = "BOOKING_ID";
                    ddlBookingId.DataBind();
                    ddlBookingId.Items.Insert(0, new ListItem("-- Select Booking --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Booking Load Error: " + ex.Message;
            }
        }

        protected void InsertTicket(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtTicketId.Text.Trim() == "" || txtTicketPrice.Text.Trim() == "" || ddlBookingId.SelectedValue == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please fill in all fields and select a Booking!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO TICKET_3 (TICKET_ID, TICKET_PRICE, BOOKING_ID) VALUES (:id, :price, :bookingid)", conn);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtTicketId.Text.Trim());
                    cmd.Parameters.Add("price", OracleDbType.Decimal).Value = decimal.Parse(txtTicketPrice.Text.Trim());
                    cmd.Parameters.Add("bookingid", OracleDbType.Int32).Value = int.Parse(ddlBookingId.SelectedValue);
                    cmd.ExecuteNonQuery();
                    lblMessage.CssClass = "msg-success";
                    lblMessage.Text = "✅ Ticket added successfully! ID=" + txtTicketId.Text.Trim();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Insert Error: " + ex.Message;
            }
            LoadBookingDropdown(); LoadTickets();
        }

        protected void UpdateTicket(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtTicketId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Ticket ID to update!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(
                        "UPDATE TICKET_3 SET TICKET_PRICE=:price, BOOKING_ID=:bookingid WHERE TICKET_ID=:id", conn);
                    cmd.Parameters.Add("price", OracleDbType.Decimal).Value = decimal.Parse(txtTicketPrice.Text.Trim());
                    cmd.Parameters.Add("bookingid", OracleDbType.Int32).Value = int.Parse(ddlBookingId.SelectedValue);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtTicketId.Text.Trim());
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Ticket updated successfully! ID=" + txtTicketId.Text.Trim();
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No ticket found with ID=" + txtTicketId.Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Update Error: " + ex.Message;
            }
            LoadBookingDropdown(); LoadTickets();
        }

        protected void DeleteTicket(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtTicketId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Ticket ID to delete!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(
                        "DELETE FROM TICKET_3 WHERE TICKET_ID=:id", conn);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtTicketId.Text.Trim());
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Ticket deleted successfully! ID=" + txtTicketId.Text.Trim();
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No ticket found with ID=" + txtTicketId.Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Delete Error: " + ex.Message;
            }
            LoadBookingDropdown(); LoadTickets();
        }

        protected void ClearFields(object sender, EventArgs e)
        {
            txtTicketId.Text = ""; txtTicketPrice.Text = "";
            ddlBookingId.SelectedIndex = 0; lblMessage.Text = "";
        }

        void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT T.TICKET_ID, T.TICKET_PRICE, T.BOOKING_ID,
                               B.BOOKING_STATUS, U.USERNAME, M.TITLE AS MOVIE_TITLE
                        FROM TICKET_3 T
                        JOIN BOOKING_3     B  ON T.BOOKING_ID = B.BOOKING_ID
                        JOIN USER_3        U  ON B.USER_ID    = U.USER_ID
                        JOIN SHOWBOOKING_3 SB ON B.BOOKING_ID = SB.BOOKING_ID
                        JOIN SHOW_3        S  ON SB.SHOW_ID   = S.SHOW_ID
                        JOIN MOVIE_3       M  ON S.MOVIE_ID   = M.MOVIE_ID
                        ORDER BY T.TICKET_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewTickets.DataSource = dt;
                    GridViewTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Load Error: " + ex.Message;
            }
        }
    }
}