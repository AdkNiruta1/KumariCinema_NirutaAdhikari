using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace KumariCinemas1
{
    public partial class MovieDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadMovies();
        }

        protected void InsertMovie(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtMovieId.Text.Trim() == "" || txtTitle.Text.Trim() == "" || txtDuration.Text.Trim() == "" ||
                txtLanguage.Text.Trim() == "" || txtGenre.Text.Trim() == "" || txtReleaseDate.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please fill in all fields!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO MOVIE_3 (MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE) VALUES (:id, :title, :duration, :language, :genre, TO_DATE(:releasedate,'YYYY-MM-DD'))";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtMovieId.Text.Trim());
                    cmd.Parameters.Add("title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                    cmd.Parameters.Add("duration", OracleDbType.Int32).Value = int.Parse(txtDuration.Text.Trim());
                    cmd.Parameters.Add("language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add("genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add("releasedate", OracleDbType.Varchar2).Value = txtReleaseDate.Text.Trim();
                    cmd.ExecuteNonQuery();
                    lblMessage.CssClass = "msg-success";
                    lblMessage.Text = "✅ Movie added successfully! ID=" + txtMovieId.Text.Trim();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Insert Error: " + ex.Message;
            }
            LoadMovies();
        }

        protected void UpdateMovie(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtMovieId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Movie ID to update!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE MOVIE_3 SET TITLE=:title, DURATION=:duration, LANGUAGE=:language, GENRE=:genre, RELEASE_DATE=TO_DATE(:releasedate,'YYYY-MM-DD') WHERE MOVIE_ID=:id";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add("title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                    cmd.Parameters.Add("duration", OracleDbType.Int32).Value = int.Parse(txtDuration.Text.Trim());
                    cmd.Parameters.Add("language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add("genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add("releasedate", OracleDbType.Varchar2).Value = txtReleaseDate.Text.Trim();
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtMovieId.Text.Trim());
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Movie updated successfully! ID=" + txtMovieId.Text.Trim();
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No movie found with ID=" + txtMovieId.Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Update Error: " + ex.Message;
            }
            LoadMovies();
        }

        protected void DeleteMovie(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtMovieId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Movie ID to delete!";
                return;
            }
            try
            {
                int mid = int.Parse(txtMovieId.Text.Trim());
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleTransaction trans = conn.BeginTransaction();
                    try
                    {
                        OracleCommand c1 = new OracleCommand(
                            "DELETE FROM THEATRECITYHALL_3 WHERE SHOW_ID IN (SELECT SHOW_ID FROM SHOW_3 WHERE MOVIE_ID=:id)", conn);
                        c1.Transaction = trans;
                        c1.Parameters.Add("id", OracleDbType.Int32).Value = mid;
                        c1.ExecuteNonQuery();

                        OracleCommand c2 = new OracleCommand(
                            "DELETE FROM SHOWBOOKING_3 WHERE SHOW_ID IN (SELECT SHOW_ID FROM SHOW_3 WHERE MOVIE_ID=:id)", conn);
                        c2.Transaction = trans;
                        c2.Parameters.Add("id", OracleDbType.Int32).Value = mid;
                        c2.ExecuteNonQuery();

                        OracleCommand c3 = new OracleCommand(
                            "DELETE FROM SHOW_3 WHERE MOVIE_ID=:id", conn);
                        c3.Transaction = trans;
                        c3.Parameters.Add("id", OracleDbType.Int32).Value = mid;
                        c3.ExecuteNonQuery();

                        OracleCommand c4 = new OracleCommand(
                            "DELETE FROM MOVIE_3 WHERE MOVIE_ID=:id", conn);
                        c4.Transaction = trans;
                        c4.Parameters.Add("id", OracleDbType.Int32).Value = mid;
                        c4.ExecuteNonQuery();

                        trans.Commit();
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Movie deleted successfully! ID=" + mid;
                        txtMovieId.Text = ""; txtTitle.Text = ""; txtDuration.Text = "";
                        txtLanguage.Text = ""; txtGenre.Text = ""; txtReleaseDate.Text = "";
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ Delete Error: " + ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Error: " + ex.Message;
            }
            LoadMovies();
        }

        protected void ClearFields(object sender, EventArgs e)
        {
            txtMovieId.Text = ""; txtTitle.Text = ""; txtDuration.Text = "";
            txtLanguage.Text = ""; txtGenre.Text = ""; txtReleaseDate.Text = "";
            lblMessage.Text = "";
        }

        void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM MOVIE_3 ORDER BY MOVIE_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewMovies.DataSource = dt;
                    GridViewMovies.DataBind();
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