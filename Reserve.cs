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
    public partial class frm_reserve : Form
    {
        string bId;

        public frm_reserve(string id)
        {
            InitializeComponent();
            bId = id;
        }

        private void frm_reserve_Load(object sender, EventArgs e)
        {

        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (cb_duration.Text != "Select duration")
            {
                string connString = SessionData.connString;
                SqlConnection conn = new SqlConnection(connString);
                conn.Open();
                //check if user has already reserved this item
                string q1 = "SELECT * FROM Reservation WHERE email = @email AND bookId = @bId AND (status = 'onHold' OR status = 'pickedUp')";
                SqlCommand comm = new SqlCommand(q1, conn);

                comm.Parameters.AddWithValue("email", SessionData.Email);
                comm.Parameters.AddWithValue("bId", bId);

                SqlDataAdapter sda = new SqlDataAdapter(comm);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                //prevent user from reserving if it is already onHold or already pickedUp by user
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("You have already put this item onHold or has pickedUp from the library");
                    conn.Close();
                }
                else
                {

                    //get quantity to reduce 1 from it
                    string query = "SELECT quantity FROM Books WHERE bookId = @bId";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("bId", bId);

                    int quantity = Convert.ToInt32(cmd.ExecuteScalar());
                    quantity--;

                    //update quantity in Books table
                    string query1 = "UPDATE Books SET quantity = @quantity WHERE bookId = @bId";
                    SqlCommand cmd1 = new SqlCommand(query1, conn);

                    cmd1.Parameters.AddWithValue("quantity", quantity);
                    cmd1.Parameters.AddWithValue("bId", bId);

                    cmd1.ExecuteNonQuery();

                    //add new reservation to db
                    string query2 = "INSERT INTO Reservation(email, bookId, reserveDate, dueDate, status) VALUES(@email, @bookId, @rDate, @dDate, @status)";
                    SqlCommand cmd2 = new SqlCommand(query2, conn);

                    cmd2.Parameters.AddWithValue("email", SessionData.Email);
                    cmd2.Parameters.AddWithValue("bookId", bId);
                    cmd2.Parameters.AddWithValue("rDate", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                    cmd2.Parameters.AddWithValue("dDate", DateTimeOffset.UtcNow.ToUnixTimeSeconds() + ConvertToSeconds(cb_duration.Text));
                    cmd2.Parameters.AddWithValue("status", "onHold");

                    cmd2.ExecuteNonQuery();

                    this.Close();
                    MessageBox.Show("Book has been put on hold, pick up the book from the library by providing the Reserve Id (Reserve Id can be retrieved from 'My Reservations'");
                }
            }
            else
            {
                MessageBox.Show("Please select a duration to borrow the book!");
            }
        }

        private int ConvertToSeconds(string duration)
        {
            int seconds;

            if (duration == "1 week")
            {
                seconds = 604800;
            }
            else if (duration == "2 weeks")
            {
                seconds = 1209600;
            }
            else if (duration == "3 weeks")
            {
                seconds = 1814400;
            }
            else if (duration == "1 month")
            {
                seconds = 2592000;
            }
            else if (duration == "3 months")
            {
                seconds = 7776000;
            }
            else
            {
                throw new ArgumentException("Invalid duration value");
            }

            return seconds;
        }

    }
}
