using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;

namespace KumariCinemas1
{
    public partial class Home : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        void LoadStats()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                lblUsers.Text = GetCount("SELECT COUNT(*) FROM USER_3", conn).ToString();
                lblMovies.Text = GetCount("SELECT COUNT(*) FROM MOVIE_3", conn).ToString();
                lblTheatres.Text = GetCount("SELECT COUNT(*) FROM THEATRE_3", conn).ToString();
                lblBookings.Text = GetCount("SELECT COUNT(*) FROM BOOKING_3", conn).ToString();
                lblTickets.Text = GetCount("SELECT COUNT(*) FROM TICKET_3", conn).ToString();
            }
        }

        int GetCount(string query, OracleConnection conn)
        {
            OracleCommand cmd = new OracleCommand(query, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}