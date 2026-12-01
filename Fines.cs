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
    public partial class frm_fines : Form
    {
        int resId;

        public frm_fines(int resId)
        {
            InitializeComponent();

            this.resId = resId;
        }

        private void frm_fines_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT dueDate from Reservation WHERE reserveId = @resId";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("resId", resId);

            int dueDate = Convert.ToInt32(cmd.ExecuteScalar());

            DateTime oldDate = DateTimeOffset.FromUnixTimeSeconds(dueDate).DateTime;

            DateTime today = DateTime.Today;

            TimeSpan difference = today - oldDate;

            int daysDifference = difference.Days;

            int fine = 100 * daysDifference;

            lbl_fine.Text = "Rs." + fine.ToString();
        }

        private void btn_inPerson_Click(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "UPDATE Reservation SET status = @status WHERE reserveId = @resId";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("status", "returnRequested");
            cmd.Parameters.AddWithValue("resId", resId);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Return requested, visit the library to return the book within today!");
            this.Close();
        }

        private void btn_online_Click(object sender, EventArgs e)
        {
            frm_cardPay pay = new frm_cardPay(resId);
            this.Close();
            pay.Show();
        }
    }
}
