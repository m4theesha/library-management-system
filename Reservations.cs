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
    public partial class frm_reservations : Form
    {

        string id;
        public frm_reservations()
        {
            InitializeComponent();
        }

        private void ts_txt_query_TextChanged(object sender, EventArgs e)
        {
            dgv_reservations.DataSource = null;
            dgv_reservations.Rows.Clear();

            if (ts_txt_query.Text != "")
            {
                string query;

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                if (rb_email.Checked)
                {
                    query = "SELECT reserveId, bookId, email, status, reserveDate, dueDate FROM Reservation WHERE email LIKE '%' + @query + '%'";
                }
                else
                {
                    query = "SELECT reserveId, bookId, email, status, reserveDate, dueDate FROM Reservation WHERE bookId LIKE '%' + @query + '%'";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", ts_txt_query.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int resId = reader.GetInt32(0);
                    int bookId = reader.GetInt32(1);
                    string email = reader.GetString(2);
                    string status = reader.GetString(3);

                    int rawDate = reader.GetInt32(4);
                    int rawDue = reader.GetInt32(5);

                    DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(rawDate);
                    DateTime dateTime = dateTimeOffset.DateTime;

                    string date = dateTime.ToString("dd-MM-yyyy");

                    DateTimeOffset dateTimeOffset2 = DateTimeOffset.FromUnixTimeSeconds(rawDue);
                    DateTime dateTime2 = dateTimeOffset2.DateTime;

                    string due = dateTime2.ToString("dd-MM-yyyy");

                    dgv_reservations.Rows.Add(resId,  bookId, email, status, date, due);

                }
            }
        }

        private void dgv_reservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = dgv_reservations.Rows[e.RowIndex].Cells[0].Value.ToString();
            lbl_resId.Text = "Selected reservation Id: " + id;
            cb_status.Text = dgv_reservations.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "UPDATE Reservation SET status = @status";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("status", cb_status.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Status updated!");
        }
    }
}
