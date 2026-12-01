using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_home : Form
    {
        public frm_home()
        {
            InitializeComponent();
        }

        private void frm_home_Load(object sender, EventArgs e)
        {
            dgv_books.Columns["Cover"].Width = 100;
            dgv_books.RowTemplate.Height = 170;

            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT * FROM Membership WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", SessionData.Email);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                ts_btn_member.Visible = false;
                ts_seperator.Visible = false;
            }
            else
            {
                ts_btn_member.Visible = true;
                ts_seperator.Visible = true;
                
                frm_membership member = new frm_membership();
                member.ShowDialog();
            }

            string value = SessionData.Email;
            tsb_acc.Text = value;

            GetBooksList();
        }

        private async void GetBooksList()
        {
            string connString = SessionData.connString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                await conn.OpenAsync();

                string query = "SELECT bookId, name, category, authorId, coverImg FROM Books";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                int row = 0;

                while (await reader.ReadAsync())
                {
                    int id = reader.GetInt32(0);
                    string title = reader.GetString(1);
                    string category = reader.GetString(2);
                    int authorId = reader.GetInt32(3);
                    string img = reader.GetString(4);

                    SqlConnection conn1 = new SqlConnection(connString);
                    conn1.Open();

                    string query1 = "SELECT name FROM Author WHERE authorId = @aid";
                    SqlCommand cmd1 = new SqlCommand(query1, conn1);

                    cmd1.Parameters.AddWithValue("aid", authorId);

                    string author = cmd1.ExecuteScalar().ToString();

                    conn1.Close();

                    dgv_books.Rows.Add(id, null, title, author, category);
                    dgv_books.Columns["Id"].Visible = false;

                    LoadImageAsync(row, img);

                    row++;
                }
                conn.Close();
            }
        }

        public Image DownloadAndResizeImage(string url, int width, int height)
        {
            using (WebClient webClient = new WebClient())
            {
                byte[] imageData = webClient.DownloadData(url);
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    Image originalImage = Image.FromStream(ms);

                    // Resize the image
                    Bitmap resizedImage = new Bitmap(width, height);
                    using (Graphics g = Graphics.FromImage(resizedImage))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(originalImage, 0, 0, width, height);
                    }

                    return resizedImage;
                }
            }
        }

        private async void LoadImageAsync(int rowIndex, string imageUrl)
        {
            // Load image asynchronously
            Image image = await Task.Run(() => DownloadAndResizeImage(imageUrl, 100, 160));

            // Update DataGridView on the main UI thread
            dgv_books.Rows[rowIndex].Cells["Cover"].Value = image;
        }



        private void dgv_books_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string id = dgv_books.Rows[e.RowIndex].Cells[0].Value.ToString();
            frm_bookDetails bookDetails = new frm_bookDetails(id);
            bookDetails.Show();
            this.Hide();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.email = "logout";
            Properties.Settings.Default.Save();

            frm_login login = new frm_login();
            login.Show();
            this.Close();
        }

        private void myAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_myAcc myAcc = new frm_myAcc();
            myAcc.ShowDialog();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frm_searchBooks sBooks = new frm_searchBooks();
            sBooks.Show();
            this.Close();
        }

        private void ts_btn_member_Click(object sender, EventArgs e)
        {
            frm_membership member = new frm_membership();
            member.ShowDialog();
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            frm_myReservations myRes = new frm_myReservations();
            myRes.ShowDialog();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            frm_help help = new frm_help();
            help.ShowDialog();
        }
    }
}