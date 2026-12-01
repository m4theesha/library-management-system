using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_author : Form
    {

        string aId;
        string bId;

        public frm_author(string id, string bId)
        {
            InitializeComponent();
            aId = id;
            this.bId = bId;
        }

        private async void frm_author_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT name, aPic FROM Author WHERE authorId = @aId";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("aId", aId);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            lbl_author.Text = dt.Rows[0]["name"].ToString();

            if (dt.Rows[0]["aPic"].ToString() != "")
            {
                await SetPictureBoxImageAsync(pb_author, dt.Rows[0]["aPic"].ToString());
            }

            string query2 = "SELECT bookId, name FROM Books WHERE authorId = @aId";
            SqlCommand cmd2 = new SqlCommand(query2, conn);

            cmd2.Parameters.AddWithValue("aId", aId);

            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);

            dgv_books.DataSource = dt2;
            dgv_books.Columns["bookId"].Visible = false;

            conn.Close();
            
        }

        private async Task SetPictureBoxImageAsync(PictureBox pictureBox, string imageUrl)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    // Download the image
                    var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        // Set the PictureBox image
                        pictureBox.Image = Image.FromStream(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
            }
        }

        private void dgv_books_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string id = dgv_books.Rows[e.RowIndex].Cells[0].Value.ToString();
            frm_bookDetails bookDetails = new frm_bookDetails(id);
            bookDetails.Show();
            this.Close();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frm_bookDetails bookDetails = new frm_bookDetails(bId);
            bookDetails.Show();
            this.Close();
        }
    }
}
