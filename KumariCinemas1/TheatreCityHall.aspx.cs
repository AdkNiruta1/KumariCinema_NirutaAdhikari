using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace KumariCinemas1
{
    public partial class TheatreCityHallDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatreDropdown();
                LoadHallDropdown();
                LoadShowDropdown();
                LoadNewShowDropdown();
                LoadTCH();
            }
        }

        //  Theatre Dropdown 
        void LoadTheatreDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT THEATRE_ID,
                               THEATRE_ID || ' - ' || THEATRE_NAME || ' (' || THEATRE_CITY || ')' AS DISPLAY
                        FROM THEATRE_3 ORDER BY THEATRE_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlTheatreId.DataSource = dt;
                    ddlTheatreId.DataTextField = "DISPLAY";
                    ddlTheatreId.DataValueField = "THEATRE_ID";
                    ddlTheatreId.DataBind();
                    ddlTheatreId.Items.Insert(0, new ListItem("-- Select Theatre --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Theatre Load Error: " + ex.Message;
            }
        }

        //  Hall Dropdown 
        void LoadHallDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT HALL_ID,
                               HALL_ID || ' - ' || HALL_TYPE || ' (Cap: ' || HALL_CAPACITY || ')' AS DISPLAY
                        FROM HALL_3 ORDER BY HALL_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlHallId.DataSource = dt;
                    ddlHallId.DataTextField = "DISPLAY";
                    ddlHallId.DataValueField = "HALL_ID";
                    ddlHallId.DataBind();
                    ddlHallId.Items.Insert(0, new ListItem("-- Select Hall --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Hall Load Error: " + ex.Message;
            }
        }

        //  Current Show Dropdown
        void LoadShowDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT S.SHOW_ID,
                               S.SHOW_ID || ' - ' || M.TITLE || ' (' || S.SHOW_TIME || ')' AS DISPLAY
                        FROM SHOW_3 S
                        JOIN MOVIE_3 M ON S.MOVIE_ID = M.MOVIE_ID
                        ORDER BY S.SHOW_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlShowId.DataSource = dt;
                    ddlShowId.DataTextField = "DISPLAY";
                    ddlShowId.DataValueField = "SHOW_ID";
                    ddlShowId.DataBind();
                    ddlShowId.Items.Insert(0, new ListItem("-- Select Show --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Show Load Error: " + ex.Message;
            }
        }

        // New Show Dropdown (for Update only)
        void LoadNewShowDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT S.SHOW_ID,
                               S.SHOW_ID || ' - ' || M.TITLE || ' (' || S.SHOW_TIME || ')' AS DISPLAY
                        FROM SHOW_3 S
                        JOIN MOVIE_3 M ON S.MOVIE_ID = M.MOVIE_ID
                        ORDER BY S.SHOW_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlNewShowId.DataSource = dt;
                    ddlNewShowId.DataTextField = "DISPLAY";
                    ddlNewShowId.DataValueField = "SHOW_ID";
                    ddlNewShowId.DataBind();
                    ddlNewShowId.Items.Insert(0, new ListItem("-- Select New Show --", ""));
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ New Show Load Error: " + ex.Message;
            }
        }

        //  Helping to reload everything 
        void ReloadAll()
        {
            LoadTheatreDropdown();
            LoadHallDropdown();
            LoadShowDropdown();
            LoadNewShowDropdown();
            LoadTCH();
        }

        // INSERT 
        protected void InsertTCH(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (ddlTheatreId.SelectedValue == "" || ddlHallId.SelectedValue == "" || ddlShowId.SelectedValue == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please select Theatre, Hall and Show!";
                ReloadAll(); return;
            }
            try
            {
                int tid = int.Parse(ddlTheatreId.SelectedValue);
                int hid = int.Parse(ddlHallId.SelectedValue);
                int sid = int.Parse(ddlShowId.SelectedValue);
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(
                        "INSERT INTO THEATRECITYHALL_3 (THEATRE_ID, HALL_ID, SHOW_ID) VALUES (:tid, :hid, :sid)", conn);
                    cmd.Parameters.Add("tid", OracleDbType.Int32).Value = tid;
                    cmd.Parameters.Add("hid", OracleDbType.Int32).Value = hid;
                    cmd.Parameters.Add("sid", OracleDbType.Int32).Value = sid;
                    cmd.ExecuteNonQuery();
                    lblMessage.CssClass = "msg-success";
                    lblMessage.Text = "✅ Record added successfully! Theatre=" + tid + " Hall=" + hid + " Show=" + sid;
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Insert Error: " + ex.Message;
            }
            ReloadAll();
        }

        //  UPDATE 
       
        protected void UpdateTCH(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (ddlTheatreId.SelectedValue == "" || ddlHallId.SelectedValue == "" ||
                ddlShowId.SelectedValue == "" || ddlNewShowId.SelectedValue == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please select Theatre, Hall, Current Show AND New Show to update!";
                ReloadAll(); return;
            }
            try
            {
                int tid = int.Parse(ddlTheatreId.SelectedValue);
                int hid = int.Parse(ddlHallId.SelectedValue);
                int oldSid = int.Parse(ddlShowId.SelectedValue);
                int newSid = int.Parse(ddlNewShowId.SelectedValue);

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleTransaction trans = conn.BeginTransaction();
                    try
                    {
                        
                        OracleCommand delCmd = new OracleCommand(
                            "DELETE FROM THEATRECITYHALL_3 WHERE THEATRE_ID=:tid AND HALL_ID=:hid AND SHOW_ID=:oldsid", conn);
                        delCmd.Transaction = trans;
                        delCmd.Parameters.Add("tid", OracleDbType.Int32).Value = tid;
                        delCmd.Parameters.Add("hid", OracleDbType.Int32).Value = hid;
                        delCmd.Parameters.Add("oldsid", OracleDbType.Int32).Value = oldSid;
                        int deleted = delCmd.ExecuteNonQuery();

                        if (deleted == 0)
                        {
                            trans.Rollback();
                            lblMessage.CssClass = "msg-error";
                            lblMessage.Text = "❌ No record found with Theatre=" + tid + " Hall=" + hid + " Show=" + oldSid;
                            ReloadAll(); return;
                        }

                      
                        OracleCommand insCmd = new OracleCommand(
                            "INSERT INTO THEATRECITYHALL_3 (THEATRE_ID, HALL_ID, SHOW_ID) VALUES (:tid2, :hid2, :newsid)", conn);
                        insCmd.Transaction = trans;
                        insCmd.Parameters.Add("tid2", OracleDbType.Int32).Value = tid;
                        insCmd.Parameters.Add("hid2", OracleDbType.Int32).Value = hid;
                        insCmd.Parameters.Add("newsid", OracleDbType.Int32).Value = newSid;
                        insCmd.ExecuteNonQuery();

                        trans.Commit();
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Record updated! Show changed from " + oldSid + " → " + newSid;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ Update Error: " + ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Error: " + ex.Message;
            }
            ReloadAll();
        }

        //  DELETE 
        protected void DeleteTCH(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (ddlTheatreId.SelectedValue == "" || ddlHallId.SelectedValue == "" || ddlShowId.SelectedValue == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please select Theatre, Hall and Show to delete!";
                ReloadAll(); return;
            }
            try
            {
                int tid = int.Parse(ddlTheatreId.SelectedValue);
                int hid = int.Parse(ddlHallId.SelectedValue);
                int sid = int.Parse(ddlShowId.SelectedValue);
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(
                        "DELETE FROM THEATRECITYHALL_3 WHERE THEATRE_ID=:tid AND HALL_ID=:hid AND SHOW_ID=:sid", conn);
                    cmd.Parameters.Add("tid", OracleDbType.Int32).Value = tid;
                    cmd.Parameters.Add("hid", OracleDbType.Int32).Value = hid;
                    cmd.Parameters.Add("sid", OracleDbType.Int32).Value = sid;
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ Record deleted successfully! Theatre=" + tid + " Hall=" + hid + " Show=" + sid;
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No matching record found!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Delete Error: " + ex.Message;
            }
            ReloadAll();
        }

        //  CLEAR
        protected void ClearFields(object sender, EventArgs e)
        {
            ddlTheatreId.SelectedIndex = 0;
            ddlHallId.SelectedIndex = 0;
            ddlShowId.SelectedIndex = 0;
            ddlNewShowId.SelectedIndex = 0;
            lblMessage.Text = "";
        }

        // LOAD GRID 
        void LoadTCH()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(@"
                        SELECT TCH.THEATRE_ID, T.THEATRE_NAME, T.THEATRE_CITY,
                               TCH.HALL_ID, H.HALL_TYPE, H.HALL_CAPACITY,
                               TCH.SHOW_ID, S.SHOW_DATE, S.SHOW_TIME, M.TITLE AS MOVIE_TITLE
                        FROM THEATRECITYHALL_3 TCH
                        JOIN THEATRE_3 T ON TCH.THEATRE_ID = T.THEATRE_ID
                        JOIN HALL_3    H ON TCH.HALL_ID    = H.HALL_ID
                        JOIN SHOW_3    S ON TCH.SHOW_ID    = S.SHOW_ID
                        JOIN MOVIE_3   M ON S.MOVIE_ID     = M.MOVIE_ID
                        ORDER BY TCH.THEATRE_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewTCH.DataSource = dt;
                    GridViewTCH.DataBind();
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