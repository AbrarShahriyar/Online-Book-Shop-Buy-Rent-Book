using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Online_Book_Shop
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True");

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration regform = new Registration();
            regform.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    string sql = "SELECT UserId, Status, UserType FROM [User] WHERE Email = @Email AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            reader.Read();
                            int status = Convert.ToInt32(reader["Status"]);
                            int userId = Convert.ToInt32(reader["UserId"]);
                            string userType = reader["UserType"].ToString();

                            if (status == 1)
                            {
                                reader.Close();

                                // Log login
                                string insertSql = "INSERT INTO Login (UserID) VALUES (@UserID)";
                                using (SqlCommand insertCmd = new SqlCommand(insertSql, con))
                                {
                                    insertCmd.Parameters.AddWithValue("@UserID", userId);
                                    insertCmd.ExecuteNonQuery();
                                }

                                // Redirect based on UserType
                                if (userType == "Buyer")
                                {
                                    Shop booksForm = new Shop(new UserDetails(email,password));

                                    

                                    booksForm.Show();
                                    this.Hide();
                                }
                                else if (userType == "Admin")
                                {
                                    Admin adminForm = new Admin();
                                    adminForm.Show();
                                    this.Hide();
                                }
                                else if (userType == "Seller")
                                {
                                    Books booksForm = new Books();  
                                    booksForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Your user type is not recognized.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Your account is not yet approved by admin.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }






        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
