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
    public partial class frm_deleteAuthor : Form
    {
        public frm_deleteAuthor()
        {
            InitializeComponent();
        }

        private void ts_txt_query_TextChanged(object sender, EventArgs e)
        {
            dgv_authors.DataSource = null;
            dgv_authors.Rows.Clear();

            if (ts_txt_query.Text != "")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT authorId, name FROM Author WHERE name LIKE '%' + @query + '%'";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", ts_txt_query.Text);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_authors.DataSource = dt;
            }
        }

        private void dgv_authors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure? '" + dgv_authors.Rows[e.RowIndex].Cells[1].Value.ToString() + "' and all books linked to this author will be deleted forever!'", "This action cannot be undone!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "DELETE FROM Author WHERE authorId = @aId DELETE FROM Books WHERE authorId = @aId";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("bId", dgv_authors.Rows[e.RowIndex].Cells[0].Value.ToString());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Author has been deleted!");
            }
        }
    }
}
