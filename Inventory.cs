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
    public partial class frm_inventory : Form
    {
        public frm_inventory()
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

                string query = "SELECT bookId, name, quantity FROM Books WHERE name LIKE '%' + @query + '%' ORDER BY quantity ASC";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("query", ts_txt_query.Text);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_books.DataSource = dt;
            }
            else
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT bookId, name, quantity FROM Books ORDER BY quantity ASC";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgv_books.DataSource = dt;
            }
        }

        private void frm_inventory_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT bookId, name, quantity FROM Books ORDER BY quantity ASC";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            dgv_books.DataSource = dt;
        }
    }
}
