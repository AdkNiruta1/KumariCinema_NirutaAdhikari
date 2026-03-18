using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace KumariCinemas1
{
    public partial class UserTicket : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadUsers();
        }

        void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT USER_ID, USERNAME FROM USER_3 ORDER BY USER_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "USERNAME";
                    ddlUser.DataValueField = "USER_ID";
                    ddlUser.DataBind();
                    ddlUser.Items.Insert(0, "-- Select User --");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadUsers error: " + ex.Message);
            }
        }

        protected void SearchTickets(object sender, EventArgs e)
        {
            if (ddlUser.SelectedValue == "" || ddlUser.SelectedValue == "-- Select User --")
                return;

            try
            {
                int userId = int.Parse(ddlUser.SelectedValue);
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                    // User details
                    OracleCommand userCmd = new OracleCommand(@"
                        SELECT USER_ID, USERNAME, ADDRESS, EMAIL, PHONENUMBER
                        FROM USER_3
                        WHERE USER_ID = :userid", conn);
                    userCmd.Parameters.Add("userid", OracleDbType.Int32).Value = userId;
                    OracleDataAdapter userDa = new OracleDataAdapter(userCmd);
                    DataTable userDt = new DataTable();
                    userDa.Fill(userDt);
                    GridViewUser.DataSource = userDt;
                    GridViewUser.DataBind();

                    
                    OracleCommand ticketCmd = new OracleCommand(@"
                        SELECT
                            T.TICKET_ID,
                            T.TICKET_PRICE,
                            B.BOOKING_ID,
                            B.BOOKING_STATUS,
                            B.BOOKING_TIMESTAMP,
                            M.TITLE      AS MOVIE_TITLE,
                            S.SHOW_DATE,
                            S.SHOW_TIME
                        FROM TICKET_3 T
                        JOIN BOOKING_3     B  ON T.BOOKING_ID = B.BOOKING_ID
                        JOIN SHOWBOOKING_3 SB ON B.BOOKING_ID = SB.BOOKING_ID
                        JOIN SHOW_3        S  ON SB.SHOW_ID   = S.SHOW_ID
                        JOIN MOVIE_3       M  ON S.MOVIE_ID   = M.MOVIE_ID
                        WHERE B.USER_ID            = :userid
                          AND B.BOOKING_STATUS     = 'Confirmed'
                          AND B.BOOKING_TIMESTAMP >= ADD_MONTHS(SYSDATE, -6)
                        ORDER BY B.BOOKING_TIMESTAMP DESC", conn);
                    ticketCmd.Parameters.Add("userid", OracleDbType.Int32).Value = userId;
                    OracleDataAdapter ticketDa = new OracleDataAdapter(ticketCmd);
                    DataTable ticketDt = new DataTable();
                    ticketDa.Fill(ticketDt);
                    GridViewTickets.DataSource = ticketDt;
                    GridViewTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                GridViewUser.DataSource = null; GridViewUser.DataBind();
                GridViewTickets.DataSource = null; GridViewTickets.DataBind();
                System.Diagnostics.Debug.WriteLine("SearchTickets error: " + ex.Message);
            }
        }
    }
}