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
    public partial class frm_bookDetails : Form
    {
        string bId;
        string authorId;

        public frm_bookDetails(string id)
        {
            InitializeComponent();
            bId = id;
        }

        private void frm_bookDetails_Load(object sender, EventArgs e)
        {
            BookDetails(bId);
        }

        private async void BookDetails(string id)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT name, authorId, des, coverImg, category, quantity FROM Books WHERE bookId = @id";
            SqlCommand cmd = new SqlCommand(query, conn);

            string query1 = "SELECT name, aPic FROM Author WHERE authorId = @aId";
            SqlCommand cmd1 = new SqlCommand(query1, conn);

            string query2 = "SELECT * FROM Membership WHERE email = @email";
            SqlCommand cmd2 = new SqlCommand(query2, conn);

            cmd.Parameters.AddWithValue("id", id);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            //get author from authorId in book table
            authorId = dt.Rows[0]["authorId"].ToString();
            cmd1.Parameters.AddWithValue("aId", authorId);

            SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
            DataTable dt1 = new DataTable();
            sda.Fill(dt1);

            cmd2.Parameters.AddWithValue("email", SessionData.Email);

            SqlDataAdapter sda2 = new SqlDataAdapter(cmd1);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);


            lbl_author.Text = dt1.Rows[0]["name"].ToString();

            if (dt1.Rows[0]["aPic"].ToString() != "")
            {
                SetPictureBoxImageAsync(pb_author, dt1.Rows[0]["aPic"].ToString());
            }
            //set title, description and available amount
            lbl_title.Text = dt.Rows[0]["name"].ToString();
            lbl_cat.Text = dt.Rows[0]["category"].ToString();
            lbl_des.Text = dt.Rows[0]["des"].ToString();
            lbl_quantity.Text = dt.Rows[0]["quantity"].ToString() + " Available";

            if (Convert.ToInt32(dt.Rows[0]["quantity"]) > 0 && dt2.Rows.Count > 0)
            {
                btn_reserve.Enabled = true;
                btn_reserve.BackColor = Color.DodgerBlue;
            }
            else
            {
                btn_reserve.Enabled = false;
                btn_reserve.BackColor = Color.Gray;
            }

            if (dt.Rows[0]["coverImg"].ToString() != "")
            {
                SetPictureBoxImageAsync(pb_cover, dt.Rows[0]["coverImg"].ToString());
            }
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

        private void btn_reserve_Click(object sender, EventArgs e)
        {
            frm_reserve reserve = new frm_reserve(bId);
            reserve.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frm_home home = new frm_home();
            home.Show();
            this.Close();
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            frm_author author = new frm_author(authorId, bId);
            author.Show();
            this.Close();
        }

        private void lbl_author_Click(object sender, EventArgs e)
        {
            frm_author author = new frm_author(authorId, bId);
            author.Show();
            this.Close();
        }

        private void pb_author_Click(object sender, EventArgs e)
        {
            frm_author author = new frm_author(authorId, bId);
            author.Show();
            this.Close();
        }
    }
}
