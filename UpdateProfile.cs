using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public partial class UpdateProfile : Form
    {
        private int userId;
        UserDetails user;

        public UpdateProfile(UserDetails user)
        {
            InitializeComponent();
           this.user = user;
        }

        public UpdateProfile()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string number = txtNumber.Text.Trim();

            // Validate that number is exactly 11 digits and all digits
            if (number.Length != 11 || !long.TryParse(number, out _))
            {
                MessageBox.Show("Please enter a valid 11-digit number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Continue with database update
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True"))
                {
                    con.Open();
                    string sql = "UPDATE [User] SET Name = @Name, Password = @Password, Numbers = @Numbers WHERE UserId = @UserId";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@Numbers", number);
                        cmd.Parameters.AddWithValue("@UserId", user.userId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Update failed. User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UpdateProfile_Load(object sender, EventArgs e)
        {
            // Optional: load existing user data
        }

        private void txtName_TextChanged(object sender, EventArgs e) { }

        private void txtPassword_TextChanged(object sender, EventArgs e) { }

        private void txtNumber_TextChanged(object sender, EventArgs e) { }
    }
}
