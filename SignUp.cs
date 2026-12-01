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
    public partial class frm_reg : Form
    {
        public frm_reg()
        {
            InitializeComponent();

            //panel1.BackColor = ColorTranslator.FromHtml("#50ffffff");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fname, lname, address, mNum, email, pass, cPass;

            fname = txt_fName.Text;
            lname = txt_lName.Text;
            address = txt_address.Text;
            mNum = txt_mNum.Text;
            email = txt_email.Text;
            pass = txt_pass.Text;
            cPass = txt_cPass.Text;

            if (string.IsNullOrEmpty(fname))
            {
                MessageBox.Show("First name is required!");
            }
            else if (string.IsNullOrEmpty(lname))
            {
                MessageBox.Show("Last name is required!");
            }
            else if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("address is required!");
            }
            else if (string.IsNullOrEmpty(mNum))
            {
                MessageBox.Show("Mobile number is required!");
            }
            else if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Email field cannot be empty!");
            }
            else if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Password field cannot be empty!");
            }
            else if (string.IsNullOrEmpty(cPass))
            {
                MessageBox.Show("Confirm password field cannot be empty!");
            }
            else if (pass != cPass)
            {
                MessageBox.Show("Passwords does not match!");
            }
            else
            {

                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                fname = txt_fName.Text;
                lname = txt_lName.Text;
                address = txt_address.Text;
                mNum = txt_mNum.Text;
                email = txt_email.Text;
                pass = txt_pass.Text;

                //query to add personal data and login credentials to the db
                string query = "INSERT INTO Accounts(email, pass, role) VALUES(@email, @pass, 'user') INSERT INTO Users(email, firstName, lastName, address, mobileNum, joinedDate) VALUES(@email, @fname, @lname, @address, @mNum, @jdate)";
                SqlCommand comm = new SqlCommand(query, conn);

                comm.Parameters.AddWithValue("fname", fname);
                comm.Parameters.AddWithValue("lname", lname);
                comm.Parameters.AddWithValue("address", address);
                comm.Parameters.AddWithValue("mNum", mNum);
                comm.Parameters.AddWithValue("email", email);
                comm.Parameters.AddWithValue("pass", pass);
                comm.Parameters.AddWithValue("jdate", DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                //query to check if a user with provided email address already exists
                string query1 = "SELECT * FROM Accounts WHERE email = @email";
                SqlCommand comm2 = new SqlCommand(query1, conn);

                comm2.Parameters.AddWithValue("email", email);

                try
                {
                    SqlDataAdapter sda = new SqlDataAdapter(comm2);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    //if user with provided email address already exists
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Account with this email address already exists, SignIn or try again with another email address!");
                        conn.Close();
                    }
                    else
                    {
                        //add new user data to the db
                        comm.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Successfully registered!");

                        frm_login login = new frm_login();
                        login.Show();
                        this.Hide();
                    }
                }
                catch (Exception error)
                {
                    {
                        MessageBox.Show(error.ToString());
                        conn.Close();
                    }
                }
            }
        }

        private void lbl_signIn_Click(object sender, EventArgs e)
        {
            frm_login login = new frm_login();
            login.Show();
            this.Hide();
        }

        private void txt_cPass_TextChanged(object sender, EventArgs e)
        {
            if(txt_pass.Text == txt_cPass.Text)
            {
                txt_cPass.ForeColor = Color.LightGreen;
            }
            else
            {
                txt_cPass.ForeColor = Color.Red;
            }
        }
    }
}
