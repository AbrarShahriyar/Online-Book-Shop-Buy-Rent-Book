using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public partial class UserProfile : Form
    {
        public UserDetails user;

        public UserProfile(UserDetails user)
        {
            InitializeComponent();
            this.user = user;
        }

        private void UserProfile_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
        }

        private void LoadUserProfile()
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string sql = "SELECT Name, Email, Numbers FROM [User] WHERE UserId = @UserId";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", user.userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                name.Text = reader["Name"].ToString();
                                email.Text = reader["Email"].ToString();
                                num.Text = reader["Numbers"].ToString();  // ✅ Corrected column name
                            }
                            else
                            {
                                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user profile: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void name_Click(object sender, EventArgs e)
        {
            // Optional: Leave empty or remove if not needed
        }

        private void email_Click(object sender, EventArgs e)
        {
            // Optional: Leave empty or remove if not needed
        }

        private void num_Click(object sender, EventArgs e)
        {
            // Optional: Leave empty or remove if not needed
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            this.Hide();  // Hide UserProfile

            new UpdateProfile(user).Show();
              

            this.Show();  // Show UserProfile again
            LoadUserProfile();  // Refresh data
        }



        private void back_Click(object sender, EventArgs e)
        {
            Shop shopForm = new Shop(user); // Pass the userId if needed
            shopForm.Show();
            this.Close();
        }
    }
}
