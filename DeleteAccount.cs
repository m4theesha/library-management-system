using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_deleteAcc : Form
    {
        public frm_deleteAcc()
        {
            InitializeComponent();
        }

        private void DeleteAccount_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT email FROM Accounts";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cb_user.Items.Add(reader.GetString(0));
            }

            reader.Close();
            conn.Close();
        }

        private void cb_user_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_name.Text = "Name:";
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT firstName, lastName FROM Users WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", cb_user.Text);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                lbl_name.Text = "Name: " + dt.Rows[0]["firstName"].ToString() + " " + dt.Rows[0]["lastName"].ToString();

            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (cb_user.Text != "Not selected")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "DELETE FROM Users WHERE email = @email; DELETE FROM Membership WHERE email = @email; DELETE FROM Reservation WHERE email = @email; DELETE FROM Accounts WHERE email = @email";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("email", SessionData.Email);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account has been deleted!");
            }
            else
            {
                MessageBox.Show("Please select a user!");
            }
        }
    }
}
