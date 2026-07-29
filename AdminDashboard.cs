using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Online_Book_Shop
{
    public partial class AdminDashboard : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");
        public AdminDashboard()
        {
            InitializeComponent();

            displayTotalBuyer();

            displayTotalSeller();

            displayTotalBooks();
        }


        public void displayTotalBuyer() 
        { 
            if(con.State == ConnectionState.Closed)
            {
                try
                {
                    con.Open();

                    string selectData = "SELECT COUNT(UserId) FROM [User] WHERE UserType = 'Buyer' AND Status = 1;";

                    using (SqlCommand cmd = new SqlCommand(selectData, con))
                    {
                        cmd.Parameters.AddWithValue("@UserType", "Buyer");
                        cmd.Parameters.AddWithValue("@Status", 1);


                        SqlDataReader reader = cmd.ExecuteReader();


                        if (reader.Read())
                        {
                            int totalUsers = reader.GetInt32(0);
                            labelShowTbuyer.Text = totalUsers.ToString();
                        }
                        reader.Close();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed connection:" +ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                {
                    con.Close();
                }
            }




        }


        public void displayTotalSeller()
        {
            if (con.State == ConnectionState.Closed)
            {
                try
                {
                    con.Open();

                    string selectData = "SELECT COUNT(UserId) FROM [User] WHERE UserType = 'Seller' AND Status = 1;";

                    using (SqlCommand cmd = new SqlCommand(selectData, con))
                    {
                        cmd.Parameters.AddWithValue("@UserType", "Seller");
                        cmd.Parameters.AddWithValue("@Status", 1);


                        SqlDataReader reader = cmd.ExecuteReader();


                        if (reader.Read())
                        {
                            int totalUsers = reader.GetInt32(0);
                            labelShowTseller.Text = totalUsers.ToString();
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed connection:" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }
            }
        }


        public void displayTotalBooks()
        {
            if (con.State == ConnectionState.Closed)
            {
                try
                {
                    con.Open();

                    string selectData = "SELECT COUNT(BookId) FROM Book;";

                    using (SqlCommand cmd = new SqlCommand(selectData, con))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int totalBooks = reader.GetInt32(0);
                            labelShowTbooks.Text = totalBooks.ToString();
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed connection:" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }
            }
        }





        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void labelShowTbuyer_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Admin a1 = new Admin();
            a1.Show();
            this.Visible = false;
        }
    }
}
