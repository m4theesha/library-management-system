using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;

namespace Library_Management_System__Final_project_
{
    public partial class frm_addBook : Form
    {
        string filePath;
        public frm_addBook()
        {
            InitializeComponent();
        }

        private async void btn_pickImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog opd = new OpenFileDialog();
            opd.Filter = "Image Files |*.jpg;*.jpeg;*.png;*.gif";

            if (opd.ShowDialog() == DialogResult.OK)
            {
                pb_cover.Image = Image.FromFile(opd.FileName);
                filePath = opd.FileName;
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

        private void txt_des_TextChanged(object sender, EventArgs e)
        {
            lbl_des.Text = "Description (" + txt_des.Text.Length + "/3000)";

            if(txt_des.Text.Length > 3000)
            {
                lbl_des.ForeColor = Color.Red;
            }
        }

        private async void btn_addbook_Click(object sender, EventArgs e)
        {
            string title, des, aId, category, coverImg, quantity;

            title = txt_title.Text;
            des = txt_des.Text;
            aId = cb_author.Text;
            category = cb_category.Text;
            quantity = txt_quantity.Text;

            if (string.IsNullOrEmpty(title))
            {
                errorProvider.SetError(txt_title, "This field is required!");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(des))
            {
                errorProvider.SetError(txt_des, "This field is required!");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (aId == "Select Author")
            {
                errorProvider.SetError(cb_author, "You must select a author!");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (category == "Select Category")
            {
                errorProvider.SetError(cb_category, "You must select a category!");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(quantity))
            {
                errorProvider.SetError(txt_quantity, "This field is required!");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else
            {

                var uploader = new ImgBBUploader();

                lbl_prog.Visible = true;
                pb_upload.Visible = true;

                coverImg = await uploader.UploadImage(filePath);

                lbl_prog.Visible = false;
                pb_upload.Visible = false;

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "INSERT INTO Books(name, des, coverImg, authorId, category, quantity) VALUES(@title, @des, @coverImg, @aId, @category, @quantity)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("des", des);
                cmd.Parameters.AddWithValue("coverImg", coverImg);
                cmd.Parameters.AddWithValue("aId", aId);
                cmd.Parameters.AddWithValue("category", category);
                cmd.Parameters.AddWithValue("quantity", quantity);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Successfully added!");
                this.Close();
            }
        }

        private void frm_addBook_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT authorId, name FROM Author";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cb_author.Items.Add(reader.GetInt32(0));
            }

            reader.Close();
            conn.Close();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            dgv_authors.DataSource = null;
            dgv_authors.Rows.Clear();

            if (txt_search.Text != "")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT authorId, name FROM Author WHERE name LIKE '%' + @query + '%'";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", txt_search.Text);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_authors.DataSource = dt;
            }
        }
    }
}
