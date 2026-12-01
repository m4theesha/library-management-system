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
    public partial class frm_searchBooks : Form
    {
        public frm_searchBooks()
        {
            InitializeComponent();
        }

        private async void GetBooksList(string query)
        {
            string connString = SessionData.connString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                await conn.OpenAsync();

                string query1 = "SELECT bookId, name, category, authorId FROM Books WHERE name LIKE '%' + @query + '%'";
                using (SqlCommand cmd = new SqlCommand(query1, conn))

                {
                    cmd.Parameters.AddWithValue("query", query);

                    // Read the books into a list first
                    List<(int bId, string Title, int AuthorId, string cat)> books = new List<(int bId, string Title, int AuthorId, string cat)>();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(0);
                            string title = reader.GetString(1);
                            string category = reader.GetString(2);
                            int authorId = reader.GetInt32(3);
                            books.Add((id, title, authorId, category));
                        }
                    } // The reader is closed here

                    // Now fetch author names after the reader is closed
                    string query2 = "SELECT name FROM Author WHERE authorId = @aid";
                    using (SqlCommand cmd1 = new SqlCommand(query2, conn))
                    {
                        foreach (var book in books)
                        {
                            cmd1.Parameters.Clear(); // Clear previous parameters
                            cmd1.Parameters.AddWithValue("@aid", book.AuthorId);
                            string author = await cmd1.ExecuteScalarAsync() as string;

                            // Add row with title and author
                            dgv_books.Rows.Add(book.bId, book.Title, author, book.cat);
                            dgv_books.Columns["Id"].Visible = false;
                        }
                    }
                }
                conn.Close();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            dgv_books.Rows.Clear();

            if (tstxt_query.Text != "")
            {
                GetBooksList(tstxt_query.Text);
            }
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            dgv_books.Rows.Clear();

            if (tstxt_query.Text != "")
            {
                GetBooksList(tstxt_query.Text);
            }
        }

        private void dgv_books_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string id = dgv_books.Rows[e.RowIndex].Cells[0].Value.ToString();
            frm_bookDetails bookDetails = new frm_bookDetails(id);
            bookDetails.Show();
            this.Hide();
        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            frm_home home = new frm_home();
            home.Show();
            this.Close();
        }
    }
}
