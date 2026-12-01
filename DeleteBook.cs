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
    public partial class frm_deleteBook : Form
    {
        public frm_deleteBook()
        {
            InitializeComponent();
        }

        private void ts_txt_query_TextChanged(object sender, EventArgs e)
        {
            dgv_books.DataSource = null;
            dgv_books.Rows.Clear();

            if (ts_txt_query.Text != "")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT bookId, name FROM Books WHERE name LIKE '%' + @query + '%'";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", ts_txt_query.Text);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_books.DataSource = dt;
            }
        }

        private void dgv_books_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure? '" + dgv_books.Rows[e.RowIndex].Cells[1].Value.ToString() + "' will be deleted forever!'", "This action cannot be undone!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "DELETE FROM Books WHERE bookId = @bId";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("bId", dgv_books.Rows[e.RowIndex].Cells[0].Value.ToString());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Book has been deleted!");
            }
        }
    }
}
