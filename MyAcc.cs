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
    public partial class frm_myAcc : Form
    {
        public frm_myAcc()
        {
            InitializeComponent();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_myAcc_Load(object sender, EventArgs e)
        {
            string fname, lname, address, mNum;

            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT firstName, lastName, address, mobileNum FROM Users WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", SessionData.Email);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                fname = dt.Rows[0]["firstName"].ToString();
                lname = dt.Rows[0]["lastName"].ToString();
                address = dt.Rows[0]["address"].ToString();
                mNum = dt.Rows[0]["mobileNum"].ToString();
            }
            else
            {
                fname = "Not added";
                lname = "Not added";
                address = "Not added";
                mNum = "Not added";
            }

            conn.Close();

            txt_fName.Text = fname;
            txt_lName.Text = lname;
            txt_address.Text = address;
            txt_mNum.Text = mNum;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string fname, lname, address, mNum;

            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            fname = txt_fName.Text;
            lname = txt_lName.Text;
            address = txt_address.Text;
            mNum = txt_mNum.Text;

            string query = "UPDATE Users SET firstName = @fname, lastName = @lname, address = @address, mobileNum = @mNum WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("fname", fname);
            cmd.Parameters.AddWithValue("lname", lname);
            cmd.Parameters.AddWithValue("address", address);
            cmd.Parameters.AddWithValue("mNum", mNum);
            cmd.Parameters.AddWithValue("email", SessionData.Email);

            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Changes saved!");
        }
    }
}
