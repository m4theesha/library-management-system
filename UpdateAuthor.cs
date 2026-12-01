using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_updateAuthor : Form
    {
        string filePath = "";
        string url;
        public frm_updateAuthor()
        {
            InitializeComponent();
        }

        private void txt_searchAuthors_TextChanged(object sender, EventArgs e)
        {
            dgv_authors.DataSource = null;
            dgv_authors.Rows.Clear();

            if (txt_searchAuthors.Text != "")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT authorId, name FROM Author WHERE name LIKE '%' + @query + '%'";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", txt_searchAuthors.Text);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_authors.DataSource = dt;
            }
        }

        private void frm_updateAuthor_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT authorId FROM Author";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cb_author.Items.Add(reader.GetInt32(0));
            }

            reader.Close();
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

        public class ImgBBUploader
        {
            private const string ApiKey = "4bbc3ccc7c99be2a69a8044546a31016";

            public async Task<string> UploadImage(string filePath)
            {
                var client = new HttpClient();
                var form = new MultipartFormDataContent();
                var stream = File.OpenRead(filePath);
                var fileName = Path.GetFileName(filePath);
                var content = new StreamContent(stream);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                form.Add(content, "image", fileName);
                form.Add(new StringContent(ApiKey), "key");

                var response = await client.PostAsync("https://api.imgbb.com/1/upload", form);
                var json = await response.Content.ReadAsStringAsync();

                return JObject.Parse(json)["data"]?["url"]?.ToString();
            }
        }

        private async void btn_update_Click(object sender, EventArgs e)
        {
            if(filePath != "")
            {
                var uploader = new ImgBBUploader();
                url = await uploader.UploadImage(filePath);
            }
            else
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "UPDATE Author SET name = @name, aPic = @aPic WHERE authorId = @aId";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("name", txt_name.Text);
                cmd.Parameters.AddWithValue("aPic", url);
                cmd.Parameters.AddWithValue("aId", cb_author.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Successfully updated!");
                this.Close();
            }
        }

        private void cb_author_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT * FROM Author WHERE authorId = @aId";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("aId", cb_author.Text);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txt_name.Text = dt.Rows[0]["name"].ToString();

                url = dt.Rows[0]["aPic"].ToString();

                SetPictureBoxImageAsync(pb_img, url);

            }
        }
    }
}
