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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_Management_System__Final_project_
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_email.Text))
            {
                MessageBox.Show("Email field cannot be empty!");
            }
            else if (string.IsNullOrEmpty(txt_email.Text))
            {
                MessageBox.Show("Password field cannot be empty!");
            }
            else {

                string email, pass;

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                email = txt_email.Text;
                pass = txt_pass.Text;

                string query = "SELECT * FROM Accounts WHERE email = @Email AND pass = @Pass";
                SqlCommand comm = new SqlCommand(query, conn);

                comm.Parameters.AddWithValue("Email", email);
                comm.Parameters.AddWithValue("Pass", pass);

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter(comm);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    conn.Close();

                    //if user with provided credentials exist
                    if (dt.Rows.Count > 0)
                    {
                        //save the email (primary key) locally if remember me is checked to access the email from any form
                        if (cb_remember.Checked)
                        {
                            Properties.Settings.Default.email = email;
                            Properties.Settings.Default.Save();
                        }

                        SessionData.Email = email;

                        if (dt.Rows[0]["role"].ToString() == "admin")
                        {
                            //show a prompt to select account type if a admin is trying to login
                            frm_accType accType = new frm_accType();
                            conn.Close();
                            accType.Show();
                            this.Hide();
                        }
                        else
                        {
                            //take user to home page
                            frm_home home = new frm_home();
                            conn.Close();
                            home.Show();
                            this.Hide();
                            MessageBox.Show("Logged in as: " + email);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials");
                    }
                }

                catch (Exception error)
                {
                    {
                        MessageBox.Show(error.Message);
                    }
                }
            }
        }

        private void lbl_signUn_Click(object sender, EventArgs e)
        {
            frm_reg reg = new frm_reg();
            reg.Show();
            this.Hide();
        }

        private void frm_login_Load(object sender, EventArgs e)
        {

            if (Properties.Settings.Default.email != "logout" && Properties.Settings.Default.email != "")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                string query = "SELECT * FROM Accounts WHERE email = @email";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("email", Properties.Settings.Default.email);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    string email = Properties.Settings.Default.email;
                    
                        SessionData.Email = email;

                        string connString2 = SessionData.connString;
                        SqlConnection conn2 = new SqlConnection(connString);
                        conn2.Open();

                        string query2 = "SELECT role FROM Accounts WHERE email = @email";
                        SqlCommand cmd2 = new SqlCommand(query2, conn);

                        cmd2.Parameters.AddWithValue("email", email);

                        string role = cmd2.ExecuteScalar().ToString();

                        if (role == "admin" || role == "librarian")
                        {
                            frm_accType aType = new frm_accType();
                            aType.Show();
                            conn.Close();

                            this.WindowState = FormWindowState.Minimized;
                            this.ShowInTaskbar = false;
                            this.Hide();
                        }
                        else
                        {
                            frm_home home = new frm_home();
                            home.Show();
                            conn.Close();

                            this.WindowState = FormWindowState.Minimized;
                            this.ShowInTaskbar = false;
                            this.Hide();
                        }
                }
                else
                {
                    Properties.Settings.Default.email = "";
                    Properties.Settings.Default.Save();
                }
                conn.Close();
            }
        }
    }
}