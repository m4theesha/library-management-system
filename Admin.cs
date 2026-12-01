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
    public partial class frm_admin : Form
    {
        public frm_admin()
        {
            InitializeComponent();
        }

        private void frm_admin_Load(object sender, EventArgs e)
        {
            ts_lbl_acc.Text = SessionData.Email;

            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT role from Accounts WHERE email = @email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("email", SessionData.Email);

            string role = cmd.ExecuteScalar().ToString();

            if(role == "librarian")
            {
                ts_addAcc.Visible = false;
                ts_updateAcc.Visible = false;
                ts_deleteAcc.Visible = false;
            }
            else
            {
                ts_addAcc.Visible = true;
                ts_updateAcc.Visible = true;
                ts_deleteAcc.Visible = true;
            }
            conn.Close();
        }

        private void myAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_myAcc myAcc = new frm_myAcc();
            myAcc.ShowDialog();
        }

        private void switchToUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_home home = new frm_home();
            home.Show();
            this.Close();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.email = "logout";
            Properties.Settings.Default.Save();

            frm_login login = new frm_login();
            login.Show();
            this.Close();
        }

        private void aCCOUNTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_addAcc aAcc = new frm_addAcc();
            aAcc.ShowDialog();
        }

        private void bOOKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_addBook aBook = new frm_addBook();
            aBook.ShowDialog();
        }

        private void aUTHORToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_addAuthor aAuthor = new frm_addAuthor();
            aAuthor.ShowDialog();
        }

        private void ts_updateAcc_Click(object sender, EventArgs e)
        {
            frm_updateAccount upAcc = new frm_updateAccount();
            upAcc.ShowDialog();
        }

        private void bOOKToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_updateBook upBook = new frm_updateBook();
            upBook.ShowDialog();
        }

        private void aUTHORToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_updateAuthor upAuthor = new frm_updateAuthor();
            upAuthor.ShowDialog();
        }

        private void ts_deleteAcc_Click(object sender, EventArgs e)
        {
            frm_deleteAcc dAcc = new frm_deleteAcc();
            dAcc.ShowDialog();
        }

        private void bOOKToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm_deleteBook dBook = new frm_deleteBook();
            dBook.ShowDialog();
        }

        private void aUTHORToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frm_deleteAuthor dAuthor = new frm_deleteAuthor();
            dAuthor.ShowDialog();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            frm_reservations res = new frm_reservations();
            res.ShowDialog();
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            frm_inventory inventory = new frm_inventory();
            inventory.ShowDialog();
        }
    }
}
