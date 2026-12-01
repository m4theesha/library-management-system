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
    public partial class frm_myReservations : Form
    {
        public frm_myReservations()
        {
            InitializeComponent();
        }

        private void dgv_reservations_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure? The reservation for '" + dgv_reservations.Rows[e.RowIndex].Cells[1].Value.ToString() + "' will be canceled!", "This action cannot be undone!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "UPDATE Reservation SET status = @status WHERE reserveId = @resId";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("resId", dgv_reservations.Rows[e.RowIndex].Cells[0].Value.ToString());
                cmd.Parameters.AddWithValue("status", "canceled");

                cmd.ExecuteNonQuery();

                MessageBox.Show("Reservation has been canceled!");
            }
        }

        private void frm_myReservations_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT reserveId, bookId, status, dueDate FROM Reservation WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", SessionData.Email);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int resId = reader.GetInt32(0);
                int bookId = reader.GetInt32(1);
                string status = reader.GetString(2);
                int due = reader.GetInt32(3);

                SqlConnection conn2 = new SqlConnection(connString);
                conn2.Open();

                string query2 = "SELECT name FROM Books WHERE bookId = @bId";
                SqlCommand cmd2 = new SqlCommand(query2, conn2);

                cmd2.Parameters.AddWithValue("bId", bookId);

                string bookName = cmd2.ExecuteScalar().ToString();

                dgv_reservations.Rows.Add(resId, bookName, status, due);
                dgv_reservations.Columns["due"].Visible = false;

                conn2.Close();
            }
            conn.Close();
        }

        private void dgv_reservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int resId = Convert.ToInt32(dgv_reservations.Rows[e.RowIndex].Cells[0].Value);
            int dueDate = Convert.ToInt32(dgv_reservations.Rows[e.RowIndex].Cells[3].Value);
            string status = dgv_reservations.Rows[e.RowIndex].Cells[2].Value.ToString();

            if (status == "pickedUp")
            {

                if (dueDate < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                {

                    //check if duedate is passed more than a day ago
                    DateTime oldDate = DateTimeOffset.FromUnixTimeSeconds(dueDate).DateTime;

                    DateTime today = DateTime.Today;

                    TimeSpan difference = today - oldDate;

                    int daysDifference = difference.Days;

                    if (daysDifference > 0)
                    {
                        frm_fines fines = new frm_fines(resId);
                        fines.ShowDialog();
                    }
                    else
                    {
                        string connString = SessionData.connString;
                        SqlConnection conn = new SqlConnection(connString);
                        conn.Open();

                        string query = "UPDATE Reservation SET status = @status WHERE reserveId = @resId";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("status", resId);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Return retuested, return the book within today to avoid more fines!");
                    }
                }
            }
        }
    }
}
