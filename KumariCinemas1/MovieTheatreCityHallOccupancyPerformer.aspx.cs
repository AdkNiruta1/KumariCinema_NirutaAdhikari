using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace KumariCinemas1
{
    public partial class MovieTheatreCityHallOccupancyPerformer : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadMovies();
        }

        void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT MOVIE_ID, TITLE FROM MOVIE_3 ORDER BY MOVIE_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    ddlMovie.Items.Insert(0, "-- Select Movie --");
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Movie Load Error: " + ex.Message;
            }
        }

        protected void SearchOccupancy(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (ddlMovie.SelectedValue == "" || ddlMovie.SelectedValue == "-- Select Movie --")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please select a Movie!";
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                  
                    OracleCommand cmd = new OracleCommand(@"
                        SELECT * FROM (
                            SELECT
                                T.THEATRE_NAME,
                                T.THEATRE_CITY,
                                T.THEATRE_LOCATION,
                                H.HALL_TYPE,
                                H.HALL_CAPACITY,
                                COUNT(TK.TICKET_ID) AS PAID_TICKETS,
                                TO_CHAR(
                                    ROUND((COUNT(TK.TICKET_ID) / H.HALL_CAPACITY) * 100, 2),
                                    'FM990.99'
                                ) || '%' AS OCCUPANCY_PERCENTAGE
                            FROM THEATRECITYHALL_3 TCH
                            JOIN THEATRE_3     T  ON TCH.THEATRE_ID = T.THEATRE_ID
                            JOIN HALL_3        H  ON TCH.HALL_ID    = H.HALL_ID
                            JOIN SHOW_3        S  ON TCH.SHOW_ID    = S.SHOW_ID
                            JOIN SHOWBOOKING_3 SB ON S.SHOW_ID      = SB.SHOW_ID
                            JOIN BOOKING_3     B  ON SB.BOOKING_ID  = B.BOOKING_ID
                            JOIN TICKET_3      TK ON B.BOOKING_ID   = TK.BOOKING_ID
                            WHERE S.MOVIE_ID       = :movieid
                              AND B.BOOKING_STATUS = 'Confirmed'
                            GROUP BY
                                T.THEATRE_NAME,
                                T.THEATRE_CITY,
                                T.THEATRE_LOCATION,
                                H.HALL_TYPE,
                                H.HALL_CAPACITY
                            ORDER BY
                                ROUND((COUNT(TK.TICKET_ID) / H.HALL_CAPACITY) * 100, 2) DESC
                        ) WHERE ROWNUM <= 3", conn);

                    cmd.Parameters.Add("movieid", OracleDbType.Int32).Value =
                        int.Parse(ddlMovie.SelectedValue);

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No confirmed bookings found for this movie. Please add confirmed ticket data for at least 3 theatres.";
                    }

                    GridViewOccupancy.DataSource = dt;
                    GridViewOccupancy.DataBind();
                }
            }
            catch (Exception ex)
            {
                GridViewOccupancy.DataSource = null;
                GridViewOccupancy.DataBind();
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Search Error: " + ex.Message;
            }
        }
    }
}