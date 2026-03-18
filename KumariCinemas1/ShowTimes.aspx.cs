using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace KumariCinemas1
{
    public partial class ShowtimesDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) { LoadMovieDropdown(); LoadShows(); }
        }

      
        void LoadMovieDropdown()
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
                    ddlMovieId.DataSource = dt;
                    ddlMovieId.DataTextField = "TITLE";
                    ddlMovieId.DataValueField = "MOVIE_ID";
                    ddlMovieId.DataBind();
                    ddlMovieId.Items.Insert(0, new ListItem("-- Select Movie --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Movie Load Error: " + ex.Message;
            }
        }

        protected void InsertShow(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtShowId.Text.Trim() == "" || txtShowDate.Text.Trim() == "" ||
                txtShowTime.Text.Trim() == "" || txtBasePrice.Text.Trim() == "" ||
                ddlMovieId.SelectedValue == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please fill in all fields and select a Movie!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(@"
                        INSERT INTO SHOW_3 (SHOW_ID, SHOW_DATE, SHOW_TIME, BASE_PRICE, MOVIE_ID)
                        VALUES (:id, TO_DATE(:showdate,'YYYY-MM-DD'), :showtime, :baseprice, :movieid)", conn);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtShowId.Text.Trim());
                    cmd.Parameters.Add("showdate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim();
                    cmd.Parameters.Add("showtime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add("baseprice", OracleDbType.Decimal).Value = decimal.Parse(txtBasePrice.Text.Trim());
                    cmd.Parameters.Add("movieid", OracleDbType.Int32).Value = int.Parse(ddlMovieId.SelectedValue);
                    cmd.ExecuteNonQuery();
                    lblMessage.CssClass = "msg-success";
                    lblMessage.Text = "✅ Show added successfully! ID=" + txtShowId.Text.Trim();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Insert Error: " + ex.Message;
            }
            LoadMovieDropdown(); LoadShows();
        }

        protected void UpdateShow(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtShowId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Show ID to update!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(@"
                        UPDATE SHOW_3
                        SET SHOW_DATE  = TO_DATE(:showdate,'YYYY-MM-DD'),
                            SHOW_TIME  = :showtime,
                            BASE_PRICE = :baseprice,
                            MOVIE_ID   = :movieid
                        WHERE SHOW_ID  = :id", conn);
                    cmd.Parameters.Add("showdate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim();
                    cmd.Parameters.Add("showtime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add("baseprice", OracleDbType.Decimal).Value = decimal.Parse(txtBasePrice.Text.Trim());
                    cmd.Parameters.Add("movieid", OracleDbType.Int32).Value = int.Parse(ddlMovieId.SelectedValue);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtShowId.Text.Trim());
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Show updated successfully! ID=" + txtShowId.Text.Trim();
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No show found with ID=" + txtShowId.Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Update Error: " + ex.Message;
            }
            LoadMovieDropdown(); LoadShows();
        }

        protected void DeleteShow(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtShowId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter Show ID to delete!";
                return;
            }
            try
            {
                int sid = int.Parse(txtShowId.Text.Trim());
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleTransaction trans = conn.BeginTransaction();
                    try
                    {
                        OracleCommand c1 = new OracleCommand(
                            "DELETE FROM THEATRECITYHALL_3 WHERE SHOW_ID=:id", conn);
                        c1.Transaction = trans;
                        c1.Parameters.Add("id", OracleDbType.Int32).Value = sid;
                        c1.ExecuteNonQuery();

                        OracleCommand c2 = new OracleCommand(
                            "DELETE FROM SHOWBOOKING_3 WHERE SHOW_ID=:id", conn);
                        c2.Transaction = trans;
                        c2.Parameters.Add("id", OracleDbType.Int32).Value = sid;
                        c2.ExecuteNonQuery();

                        OracleCommand c3 = new OracleCommand(
                            "DELETE FROM SHOW_3 WHERE SHOW_ID=:id", conn);
                        c3.Transaction = trans;
                        c3.Parameters.Add("id", OracleDbType.Int32).Value = sid;
                        c3.ExecuteNonQuery();

                        trans.Commit();
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Show deleted successfully! ID=" + sid;
                        txtShowId.Text = ""; txtShowDate.Text = "";
                        txtShowTime.Text = ""; txtBasePrice.Text = "";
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
            LoadMovieDropdown(); LoadShows();
        }

        protected void ClearFields(object sender, EventArgs e)
        {
            txtShowId.Text = ""; txtShowDate.Text = ""; txtShowTime.Text = "";
            txtBasePrice.Text = ""; ddlMovieId.SelectedIndex = 0; lblMessage.Text = "";
        }

        void LoadShows()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT S.SHOW_ID, S.SHOW_DATE, S.SHOW_TIME, S.BASE_PRICE,
                               S.MOVIE_ID, M.TITLE AS MOVIE_TITLE
                        FROM SHOW_3 S
                        JOIN MOVIE_3 M ON S.MOVIE_ID = M.MOVIE_ID
                        ORDER BY S.SHOW_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewShows.DataSource = dt;
                    GridViewShows.DataBind();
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