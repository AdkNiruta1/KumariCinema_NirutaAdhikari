using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace KumariCinemas1
{
    public partial class UserDetails : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadUsers();
        }

        protected void InsertUser(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtUserId.Text.Trim() == "" || txtUsername.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "" || txtEmail.Text.Trim() == "" || txtPhone.Text.Trim() == "")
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
                    string query = "INSERT INTO USER_3 (USER_ID, USERNAME, ADDRESS, EMAIL, PHONENUMBER) VALUES (:id, :username, :address, :email, :phone)";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtUserId.Text.Trim());
                    cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = txtPhone.Text.Trim();
                    cmd.ExecuteNonQuery();
                    lblMessage.CssClass = "msg-success";
                    lblMessage.Text = "✅ User added successfully! ID=" + txtUserId.Text.Trim();
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Insert Error: " + ex.Message;
            }
            LoadUsers();
        }

        protected void UpdateUser(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtUserId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter User ID to update!";
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE USER_3 SET USERNAME=:username, ADDRESS=:address, EMAIL=:email, PHONENUMBER=:phone WHERE USER_ID=:id";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("address", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                    cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("phone", OracleDbType.Varchar2).Value = txtPhone.Text.Trim();
                    cmd.Parameters.Add("id", OracleDbType.Int32).Value = int.Parse(txtUserId.Text.Trim());
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ User updated successfully! ID=" + txtUserId.Text.Trim();
                    }
                    else
                    {
                        lblMessage.CssClass = "msg-error";
                        lblMessage.Text = "❌ No user found with ID=" + txtUserId.Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Update Error: " + ex.Message;
            }
            LoadUsers();
        }

        protected void DeleteUser(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (txtUserId.Text.Trim() == "")
            {
                lblMessage.CssClass = "msg-error";
                lblMessage.Text = "❌ Please enter User ID to delete!";
                return;
            }
            try
            {
                int uid = int.Parse(txtUserId.Text.Trim());
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleTransaction trans = conn.BeginTransaction();
                    try
                    {
                        OracleCommand c1 = new OracleCommand(
                            "DELETE FROM TICKET_3 WHERE BOOKING_ID IN (SELECT BOOKING_ID FROM BOOKING_3 WHERE USER_ID=:id)", conn);
                        c1.Transaction = trans;
                        c1.Parameters.Add("id", OracleDbType.Int32).Value = uid;
                        c1.ExecuteNonQuery();

                        OracleCommand c2 = new OracleCommand(
                            "DELETE FROM SHOWBOOKING_3 WHERE BOOKING_ID IN (SELECT BOOKING_ID FROM BOOKING_3 WHERE USER_ID=:id)", conn);
                        c2.Transaction = trans;
                        c2.Parameters.Add("id", OracleDbType.Int32).Value = uid;
                        c2.ExecuteNonQuery();

                        OracleCommand c3 = new OracleCommand(
                            "DELETE FROM BOOKING_3 WHERE USER_ID=:id", conn);
                        c3.Transaction = trans;
                        c3.Parameters.Add("id", OracleDbType.Int32).Value = uid;
                        c3.ExecuteNonQuery();

                        OracleCommand c4 = new OracleCommand(
                            "DELETE FROM USER_3 WHERE USER_ID=:id", conn);
                        c4.Transaction = trans;
                        c4.Parameters.Add("id", OracleDbType.Int32).Value = uid;
                        c4.ExecuteNonQuery();

                        trans.Commit();
                        lblMessage.CssClass = "msg-success";
                        lblMessage.Text = "✅ User deleted successfully! ID=" + uid;
                        txtUserId.Text = ""; txtUsername.Text = "";
                        txtAddress.Text = ""; txtEmail.Text = ""; txtPhone.Text = "";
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
            LoadUsers();
        }

        protected void ClearFields(object sender, EventArgs e)
        {
            txtUserId.Text = ""; txtUsername.Text = ""; txtAddress.Text = "";
            txtEmail.Text = ""; txtPhone.Text = ""; lblMessage.Text = "";
        }

        void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM USER_3 ORDER BY USER_ID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewUsers.DataSource = dt;
                    GridViewUsers.DataBind();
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