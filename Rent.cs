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

namespace Online_Book_Shop
{
    public partial class Rent : Form
    {


        private int bookId;

        UserDetails user;
        public Rent(int bookId , UserDetails user)
        {
            InitializeComponent();
            this.bookId = bookId;
            this.user = user;   


            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            string query = "SELECT  BookTitle, Author,Price,Genre, BookId FROM Book where BookId = '"+bookId+"'";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;







        }

     

        private void Next_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNidNumber.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDay.Text))
                {
                    MessageBox.Show("Please fill all the fields.");
                }

                else
                {
                    if(textBoxNidNumber.Text.Length < 10)
                    {
                        MessageBox.Show("NID Number must be at least 10 digits long.");
                    }



                   else
                    {

                      
                        if(Convert.ToInt32(textBoxDay.Text) > 7 )
                        {
                            MessageBox.Show("You can only rent a book for a maximum of 7 days.");
                        }
                        else
                        {
                            MessageBox.Show("Book Rented Successfully!");
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Fill All Information" + ex.Message);
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            new Shop(user).Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
