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
    public partial class frm_addAcc : Form
    {
        public frm_addAcc()
        {
            InitializeComponent();
        }

        private async void btn_add_Click(object sender, EventArgs e)
        {
            string fname, lname, address, mNum, email, pass, cPass, role;

            fname = txt_fName.Text;
            lname = txt_lName.Text;
            address = txt_address.Text;
            mNum = txt_mNum.Text;
            email = txt_email.Text;
            pass = txt_pass.Text;
            cPass = txt_cPass.Text;
            role = cb_role.Text;

            if (string.IsNullOrEmpty(fname))
            {
                ShowError("First name shouldn't be empty!");
                errorProvider.SetError(txt_fName, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(lname))
            {
                ShowError("Last name shouldn't be empty!");
                errorProvider.SetError(txt_lName, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(address))
            {
                ShowError("Address shouldn't be empty!");
                errorProvider.SetError(txt_address, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(mNum))
            {
                ShowError("Mobile number shouldn't be empty!");
                errorProvider.SetError(txt_mNum, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(email))
            {
                ShowError("Email is required!");
                errorProvider.SetError(txt_email, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if (string.IsNullOrEmpty(pass))
            {
                ShowError("Password is required!");
                errorProvider.SetError(txt_pass, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if(string.IsNullOrEmpty(cPass))
            {
                ShowError("Password should be confirmed");
                errorProvider.SetError(txt_cPass, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else if(pass != cPass)
            {
                ShowError("Passwords doesn't match!");
                errorProvider.SetError(txt_cPass, "This field is required.");
                await Task.Delay(1500);
                errorProvider.Clear();
            }
            else
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();

                //query to add personal data and login credentials to the db
                string query = "INSERT INTO Accounts(email, pass, role) VALUES(@email, @pass, @role) INSERT INTO Users(email, firstName, lastName, address, mobileNum, joinedDate) VALUES(@email, @fname, @lname, @address, @mNum, @jdate)";
                SqlCommand comm = new SqlCommand(query, conn);

                comm.Parameters.AddWithValue("fname", fname);
                comm.Parameters.AddWithValue("lname", lname);
                comm.Parameters.AddWithValue("address", address);
                comm.Parameters.AddWithValue("mNum", mNum);
                comm.Parameters.AddWithValue("email", email);
                comm.Parameters.AddWithValue("pass", pass);
                comm.Parameters.AddWithValue("role", role);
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

                        MessageBox.Show("Successfully added!");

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

        private async void ShowError(string msg)
        {
            lbl_error.Text = msg;
            lbl_error.Visible = true;

            await Task.Delay(4000);

            lbl_error.Visible = false;
        }
    }
}
