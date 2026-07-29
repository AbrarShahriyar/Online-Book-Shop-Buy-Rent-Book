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

namespace Online_Book_Shop
{
    public partial class User : Form
    {


        int userId;
        string name;
        string email;
        string password;
        string userType;
        int status;
        string numbers;
        public int UserId { get => userId; set => userId = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public string UserType { get => userType; set => userType = value; }
        public int Status { get => status; set => status = value; }
        public string Numbers { get => numbers; set => numbers = value; }

        public User()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

        private void btnBack_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            admin.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }


        public void DeleteUser()
        {
            string query = "Delete From [User] Where UserId = '" + userId + "';";

            Database.deleteData(query);
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Convert.ToString(UserId)))
                {
                    throw new Exception("Please select a user to delete.");
                }
                else
                {
                    DeleteUser();
                    userid_textbox.ResetText();
                    name_textbox.ResetText();
                    password_textbox.ResetText();
                    email_textbox.ResetText();
                    usertype_combobox.ResetText();
                    status_combobox.ResetText();
                    number_textbox.ResetText();


                }
                    

                    ShowUsers();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Select a User to Delete " + ex.Message);
            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }




        public void ShowUsers()
        {
            string query = "Select * From [User]";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        public void updateUser()
        {
           
            string query = "Update [User] Set " +
                "Name = '" + name_textbox.Text + "', " +
                "Email = '" + email_textbox.Text + "', "+
                "Password = '" + password_textbox.Text + "', " +
                "UserType = '" + usertype_combobox.Text + "', " +
                "Status = '" + status_combobox.Text + "', " +
                "Numbers = '" + number_textbox.Text + "' " +


                "Where UserId = '" + userid_textbox.Text + "';";


            Database.updateData(query);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userid_textbox.Text) || string.IsNullOrWhiteSpace(name_textbox.Text) ||
                    string.IsNullOrWhiteSpace(password_textbox.Text) || string.IsNullOrWhiteSpace(email_textbox.Text) ||
                    string.IsNullOrWhiteSpace(usertype_combobox.Text) || string.IsNullOrWhiteSpace(status_combobox.Text)||
                   string.IsNullOrWhiteSpace(number_textbox.Text) ) 
                    
            
                {
                    throw new Exception("All fields must be filled out.");
                }
                else
                {
                    updateUser();
                    userid_textbox.ResetText();
                    name_textbox.ResetText();
                    password_textbox.ResetText();
                    email_textbox.ResetText();
                    usertype_combobox.ResetText();
                    status_combobox.ResetText();
                    number_textbox.ResetText();

                }
                    
                ShowUsers();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Fill All Information " + ex.Message);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                userid_textbox.Text = row.Cells[0].Value.ToString();
                userId = Convert.ToInt32(row.Cells[0].Value);
                name_textbox.Text = row.Cells[1].Value.ToString();
                password_textbox.Text = row.Cells[2].Value.ToString();
                email_textbox.Text = row.Cells[3].Value.ToString();
                usertype_combobox.Text = row.Cells[4].Value.ToString();
                status_combobox.Text = row.Cells[5].Value.ToString();
                number_textbox.Text = row.Cells[6].Value.ToString();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            userid_textbox.ResetText();
            name_textbox.ResetText();
            password_textbox.ResetText();
            email_textbox.ResetText();
            usertype_combobox.ResetText();
            status_combobox.ResetText();



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name_textbox.Text) || string.IsNullOrWhiteSpace(email_textbox.Text) || string.IsNullOrWhiteSpace(password_textbox.Text) || string.IsNullOrWhiteSpace(usertype_combobox.Text) || string.IsNullOrWhiteSpace(status_combobox.Text))
                {
                    throw new Exception("All fields are required.");
                }

                Database.insertUserData( name_textbox.Text,email_textbox.Text,password_textbox.Text, usertype_combobox.Text , Convert.ToInt32 (status_combobox.Text));


                ShowUsers();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Please Fill All Information " + ex.Message);


            }
        }

        private void search_textBox_TextChanged(object sender, EventArgs e)
        {
            string query = "select UserID,Name,Email,Password,UserType,Status from [User] where Name like '%" + search_textBox.Text + "%'";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}
