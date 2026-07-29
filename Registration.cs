using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Online_Book_Shop
{
    public partial class Registration : Form
    {
        private readonly SqlConnection _con = new SqlConnection(
            "Data Source=DESKTOP-UT1KM8N;" +
            "Initial Catalog=Online_Book_Shop;" +
            "Integrated Security=True;TrustServerCertificate=True"
        );
        public Registration()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string email = textBox2.Text.Trim();
            string password = textBox3.Text;
            string userType = comboBox1.SelectedItem?.ToString();

            // Validate number: must be exactly 11 digits (string)
            string numberText = textBox4.Text.Trim();
            if (!numberText.All(char.IsDigit))//numberText.Length != 11 || 
            {
                MessageBox.Show("Please enter a valid 11-digit number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(userType))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate email: must be gmail.com
            if (!IsValidGmail(email))
            {
                MessageBox.Show("Please enter a valid Gmail address (example@gmail.com).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _con.Open();

                // Step 1: Check for duplicate name or email
                string checkQuery = "SELECT COUNT(*) FROM [User] WHERE Email = @Email OR Name = @Name";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, _con))
                {
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    checkCmd.Parameters.AddWithValue("@Name", name);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("A user with the same name or email already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Step 2: Insert into User and get inserted UserID
                string sql = "INSERT INTO [User] (Name, Email, Password, UserType, Numbers, Status) " +
                             "VALUES (@Name, @Email, @Password, @UserType, @Numbers, @Status); " +
                             "SELECT SCOPE_IDENTITY();";

                int newUserId;
                using (SqlCommand cmd = new SqlCommand(sql, _con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@UserType", userType);
                    cmd.Parameters.AddWithValue("@Numbers", numberText);
                    cmd.Parameters.AddWithValue("@Status", 0); // Always 0

                    object result = cmd.ExecuteScalar();
                    newUserId = Convert.ToInt32(result);
                }

                // Step 3: Insert into Buyer or Seller table
                if (userType == "Buyer")
                {
                    string insertBuyer = "INSERT INTO Buyer (UserID, Name, Email) VALUES (@UserID, @Name, @Email)";
                    using (SqlCommand buyerCmd = new SqlCommand(insertBuyer, _con))
                    {
                        buyerCmd.Parameters.AddWithValue("@UserID", newUserId);
                        buyerCmd.Parameters.AddWithValue("@Name", name);
                        buyerCmd.Parameters.AddWithValue("@Email", email);
                        buyerCmd.ExecuteNonQuery();
                    }
                }
                else if (userType == "Seller")
                {
                    string insertSeller = "INSERT INTO Seller (UserID, Name, Email) VALUES (@UserID, @Name, @Email)";
                    using (SqlCommand sellerCmd = new SqlCommand(insertSeller, _con))
                    {
                        sellerCmd.Parameters.AddWithValue("@UserID", newUserId);
                        sellerCmd.Parameters.AddWithValue("@Name", name);
                        sellerCmd.Parameters.AddWithValue("@Email", email);
                        sellerCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear fields and redirect
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBox1.SelectedIndex = 0;

                this.Hide();
                 new Login().Show();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _con.Close();
            }
        }


        // Helper method to validate Gmail addresses


        private bool IsValidGmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        email = email.Trim();

        // Regex pattern to check valid Gmail: valid username + @gmail.com
        string pattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";

        return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
    }





    private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
