using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace KumariCinemas1
{
    public partial class TheatreCityHallMovie : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadTheatres();
        }

        void LoadTheatres()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT THEATRE_ID,
                               THEATRE_NAME || ' - ' || THEATRE_CITY AS THEATRE_INFO
                        FROM THEATRE_3
                        ORDER BY THEATRE_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlTheatre.DataSource = dt;
                    ddlTheatre.DataTextField = "THEATRE_INFO";
                    ddlTheatre.DataValueField = "THEATRE_ID";
                    ddlTheatre.DataBind();
                    ddlTheatre.Items.Insert(0, "-- Select Theatre --");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadTheatres error: " + ex.Message);
            }
        }

        protected void SearchMovies(object sender, EventArgs e)
        {
            if (ddlTheatre.SelectedValue == "" || ddlTheatre.SelectedValue == "-- Select Theatre --")
                return;

            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    
                    OracleCommand cmd = new OracleCommand(@"
                        SELECT
                            T.THEATRE_NAME,
                            T.THEATRE_CITY,
                            T.THEATRE_LOCATION,
                            H.HALL_TYPE,
                            H.HALL_CAPACITY,
                            M.TITLE      AS MOVIE_TITLE,
                            M.LANGUAGE,
                            M.GENRE,
                            S.SHOW_DATE,
                            S.SHOW_TIME,
                            S.BASE_PRICE
                        FROM THEATRECITYHALL_3 TCH
                        JOIN THEATRE_3 T ON TCH.THEATRE_ID = T.THEATRE_ID
                        JOIN HALL_3    H ON TCH.HALL_ID    = H.HALL_ID
                        JOIN SHOW_3    S ON TCH.SHOW_ID    = S.SHOW_ID
                        JOIN MOVIE_3   M ON S.MOVIE_ID     = M.MOVIE_ID
                        WHERE TCH.THEATRE_ID = :theatreid
                        ORDER BY S.SHOW_DATE, S.SHOW_TIME", conn);
                    cmd.Parameters.Add("theatreid", OracleDbType.Int32).Value = int.Parse(ddlTheatre.SelectedValue);
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewMovies.DataSource = dt;
                    GridViewMovies.DataBind();
                }
            }
            catch (Exception ex)
            {
                GridViewMovies.DataSource = null;
                GridViewMovies.DataBind();
                System.Diagnostics.Debug.WriteLine("SearchMovies error: " + ex.Message);
            }
        }
    }
}