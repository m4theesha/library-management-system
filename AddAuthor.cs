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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management_System__Final_project_
{
    public partial class frm_addAuthor : Form
    {
        string filePath;

        public frm_addAuthor()
        {
            InitializeComponent();
        }

        private void btn_image_Click(object sender, EventArgs e)
        {
            OpenFileDialog opd = new OpenFileDialog();
            opd.Filter = "Image Files |*.jpg;*.jpeg;*.png;*.gif";

            if (opd.ShowDialog() == DialogResult.OK)
            {
                pb_img.Image = Image.FromFile(opd.FileName);
                filePath = opd.FileName;
            }
        }

        private async void btn_submit_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txt_name.Text)) {
                MessageBox.Show("Name field is required!");
            }
            else
            {
                var uploader = new ImgBBUploader();

                string url = await uploader.UploadImage(filePath);

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "INSERT INTO Author(name, aPic) VALUES(@name, @aPic)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("name", txt_name.Text);
                cmd.Parameters.AddWithValue("aPic", url);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Successfully added!");
                conn.Close();

                this.Close();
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
    }
}
