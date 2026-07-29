using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Online_Book_Shop
{
    public partial class BookDetailsForm : Form
    {
        private int bookId;
        UserDetails user;

        public BookDetailsForm(int bookId,UserDetails user)
        {
            InitializeComponent();
            this.bookId = bookId;
            this.user = user;
            LoadBookDetails();
        }

        private void BookDetailsForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadBookDetails()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("SELECT * FROM Book WHERE BookID = @BookID", con);
            cmd.Parameters.AddWithValue("@BookID", bookId);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                label1.Text = "Title: " + reader["BookTitle"].ToString();
                label2.Text = "Author: " + reader["Author"].ToString();
                label3.Text = "Genre: " + reader["Genre"].ToString();

                decimal price;
                if (decimal.TryParse(reader["Price"].ToString(), out price))
                    label4.Text = "Price: " + price.ToString("0.00") + " BDT";
                else
                    label4.Text = "Price: N/A";

                label5.Text = "Category: " + reader["Categories"].ToString();
                label6.Text = "Status: " + reader["Status"].ToString() + " | Quantity: " + reader["Quantity"].ToString();

                if (reader["BookImage"] != DBNull.Value)
                {
                    byte[] img = (byte[])reader["BookImage"];
                    using (MemoryStream ms = new MemoryStream(img))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    // Optional: use placeholder if available
                    // pictureBox1.Image = Properties.Resources.placeholder;
                }
            }
            else
            {
                MessageBox.Show("Book not found.");
            }
            con.Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { 
        }
        private void label6_Click(object sender, EventArgs e) { 
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int id = user.userId;

            String userId = Convert.ToString(id);
            


            new Cart(bookId,user).Show();

            this.Hide();

        }
      


        private void button2_Click(object sender, EventArgs e)
        {
            new Rent(bookId,user).Show();
            
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            Shop shop = new Shop(user);
            shop.Show(); // Show the Shop form when the button is clicked
        }
    }
}
