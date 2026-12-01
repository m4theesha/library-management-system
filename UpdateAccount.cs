using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_updateAccount : Form
    {
        public frm_updateAccount()
        {
            InitializeComponent();
        }

        private void frm_updateAccount_Load(object sender, EventArgs e)
        {
            string connSting = SessionData.connString;
            SqlConnection conn = new SqlConnection(connSting);
            conn.Open();

            string query = "SELECT email FROM Accounts";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                cb_emails.Items.Add(rdr.GetString(0));
            }


            conn.Close();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if(cb_emails.Text != "Select email")
            {
                string fname, lname, address, mNum, pass;

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                fname = txt_fName.Text;
                lname = txt_lName.Text;
                address = txt_address.Text;
                mNum = txt_mNum.Text;
                pass = txt_pass.Text;

                string query = "UPDATE Users SET firstName = @fname, lastName = @lname, address = @address, mobileNum = @mNum WHERE email = @email UPDATE Accounts SET pass = @pass WHERE email = @email";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("fname", fname);
                cmd.Parameters.AddWithValue("lname", lname);
                cmd.Parameters.AddWithValue("address", address);
                cmd.Parameters.AddWithValue("mNum", mNum);
                cmd.Parameters.AddWithValue("email", SessionData.Email);
                cmd.Parameters.AddWithValue("pass", pass);

                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Changes saved!");
            }
            else
            {
                MessageBox.Show("No account is selected to update!");
            }
        }

        private void cb_emails_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_fName.Text = "";
            txt_lName.Text = "";
            txt_address.Text = "";
            txt_mNum.Text = "";

            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);

            string query = "SELECT * FROM Users WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", cb_emails.Text);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txt_fName.Text = dt.Rows[0]["firstName"].ToString();
                txt_lName.Text = dt.Rows[0]["lastName"].ToString();
                txt_address.Text = dt.Rows[0]["address"].ToString();
                txt_mNum.Text = dt.Rows[0]["mobileNum"].ToString();
            }

            string query2 = "SELECT * FROM Accounts WHERE email = @email";
            SqlCommand cmd2 = new SqlCommand(query2, conn);

            cmd2.Parameters.AddWithValue("email", cb_emails.Text);

            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            if (dt2.Rows.Count > 0)
            {
                txt_email.Text = dt2.Rows[0]["email"].ToString();
                txt_pass.Text = dt2.Rows[0]["pass"].ToString();
            }
            conn.Close();
        }
    }
}
