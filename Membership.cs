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
    public partial class frm_membership : Form
    {
        public frm_membership()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT * FROM Membership WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", SessionData.Email);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count < 1)
            {
                string query1 = "INSERT INTO Membership(email, startDate, dueDate) VALUES(@email, @sDate, @dDate)";
                SqlCommand cmd1 = new SqlCommand(query1, conn);

                cmd1.Parameters.AddWithValue("email", SessionData.Email);
                cmd1.Parameters.AddWithValue("sDate", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                cmd1.Parameters.AddWithValue("dDate", (DateTimeOffset.UtcNow.ToUnixTimeSeconds() + "31622400"));

                cmd1.ExecuteNonQuery();

                this.Close();
                MessageBox.Show("Successfully subscribed to the Membership");
            }
            else
            {
                MessageBox.Show("You are already a Member");
                conn.Close();
            }

            
        }
    }
}
