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
    public partial class frm_cardPay : Form
    {
        int resId;
        public frm_cardPay(int resId)
        {
            InitializeComponent();

            this.resId = resId;
        }

        private void frm_cardPay_Load(object sender, EventArgs e)
        {
            string connString = SessionData.connString;
            SqlConnection conn = new SqlConnection(connString);
            conn.Open();

            string query = "SELECT dueDate from Reservation WHERE reserveId = @resId";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("resId", resId);

            int dueDate = Convert.ToInt32(cmd.ExecuteScalar());

            DateTime oldDate = DateTimeOffset.FromUnixTimeSeconds(dueDate).DateTime;

            DateTime today = DateTime.Today;

            TimeSpan difference = today - oldDate;

            int daysDifference = difference.Days;

            int fine = 100 * daysDifference;

            lbl_total.Text = "Total: Rs." + fine.ToString();
        }
    }
}
