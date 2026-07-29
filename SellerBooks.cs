using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Online_Book_Shop
{
    public partial class SellerBooks : Form
    {


        string  bookId;
        string bookTitle;
        string bookAuthor;
        int bookQuantity;
        int bookPrice;
        string bookCategories;
        string bookStatus;
        int bookSellerId;
        
        public string BookId { get => bookId; set => bookId = value; }
        public string BookTitle { get => bookTitle; set => bookTitle = value; }
        public string BookAuthor { get => bookAuthor; set => bookAuthor = value; }
        public int BookQuantity { get => bookQuantity; set => bookQuantity = value; }
        public int BookPrice { get => bookPrice; set => bookPrice = value; }
        public string BookCategories { get => bookCategories; set => bookCategories = value; }
        public string BookStatus { get => bookStatus; set => bookStatus = value; }
        public int BookSellerId { get => bookSellerId; set => bookSellerId = value; }



        public SellerBooks()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

        

        public void sellerAccess()
        {
            
        
        
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {if (string.IsNullOrWhiteSpace(book_title_textbox.Text) || string.IsNullOrWhiteSpace(author_textBox.Text) || string.IsNullOrWhiteSpace(quantity_textBox.Text) || string.IsNullOrWhiteSpace(price_textBox.Text) || string.IsNullOrWhiteSpace(categories_combobox.Text) || string.IsNullOrWhiteSpace(status_combobox.Text) || string.IsNullOrWhiteSpace(sellerid_textbox.Text))
                {
                    throw new Exception("All fields are required.");
                }
                else
                {
                    Database.insertBookData(book_title_textbox.Text, author_textBox.Text, Convert.ToInt32(quantity_textBox.Text), Convert.ToInt32(price_textBox.Text), categories_combobox.Text, status_combobox.Text, Convert.ToInt32(sellerid_textbox.Text));
                    book_title_textbox.ResetText();
                    author_textBox.ResetText();
                    quantity_textBox.ResetText();
                    price_textBox.ResetText();
                    categories_combobox.ResetText();
                    status_combobox.ResetText();
                    sellerid_textbox.ResetText();
                    
                }
                


                ShowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Fill All Information " + ex.Message);

            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnX_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void ShowBooks()
        {
            string query = "select * from Book";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }
        public void UpdateBookss() 
        {

            string query = "Update Book Set " +
               "BookTitle = '" + book_title_textbox.Text + "', " +
               "Author = '" + author_textBox.Text + "', " +
               "Quantity = " + Convert.ToInt32(quantity_textBox.Text) + ", " +
               "Price = " + Convert.ToInt32(price_textBox.Text) + ", " +
               "Categories = '" + categories_combobox.Text + "', " +
               "Status = '" + status_combobox.Text + "', " +
               "SellerID = " + Convert.ToInt32(sellerid_textbox.Text) +
               " Where BookId = '" + bookId + "'  ;";




            Database.updateData(query);

        }



        
       


        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex !=-1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
               
                book_title_textbox.Text = row.Cells[0].Value.ToString();
                author_textBox.Text = row.Cells[1].Value.ToString();
                quantity_textBox.Text = row.Cells[2].Value.ToString();
                price_textBox.Text = row.Cells[3].Value.ToString();
                categories_combobox.Text = row.Cells[4].Value.ToString();
                status_combobox.Text = row.Cells[5].Value.ToString();
                sellerid_textbox.Text = row.Cells[6].Value.ToString();
                BookId = row.Cells[8].Value.ToString();
                bookid_textBox.Text = row.Cells[8].Value.ToString();




            }
        }
        public void DeleteBooks()
        {
            string query = "Delete From Book Where BookId = '" + BookId + "';";

            Database.deleteData(query);
        }

       


        

       

        private void status_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        
        private void btnReset_Click_1(object sender, EventArgs e)
        {
            book_title_textbox.ResetText();
            author_textBox.ResetText();
            quantity_textBox.ResetText();
            price_textBox.ResetText();
            categories_combobox.ResetText();
            status_combobox.ResetText();
            sellerid_textbox.ResetText();
            bookId = String.Empty; // Reset the BookId variable
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(book_title_textbox.Text) || string.IsNullOrWhiteSpace(author_textBox.Text) || string.IsNullOrWhiteSpace(quantity_textBox.Text) || string.IsNullOrWhiteSpace(price_textBox.Text) || string.IsNullOrWhiteSpace(categories_combobox.Text) || string.IsNullOrWhiteSpace(status_combobox.Text) || string.IsNullOrWhiteSpace(sellerid_textbox.Text))
                {
                    throw new Exception("All fields are required.");
                }
                else
                {
                    UpdateBookss();
                    book_title_textbox.ResetText();
                    author_textBox.ResetText();
                    quantity_textBox.ResetText();
                    price_textBox.ResetText();
                    categories_combobox.ResetText();
                    status_combobox.ResetText();
                    sellerid_textbox.ResetText();
                    bookid_textBox.ResetText();

                }
                    
                ShowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Fill All Information " + ex.Message);

            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(bookId))
                {
                    throw new Exception("Please select a book to delete.");
                }
                else
                {
                    DeleteBooks();
                    book_title_textbox.ResetText();
                    author_textBox.ResetText();
                    quantity_textBox.ResetText();
                    price_textBox.ResetText();
                    categories_combobox.ResetText();
                    status_combobox.ResetText();
                    sellerid_textbox.ResetText();
                    bookid_textBox.ResetText();
                    

                }
                    
                ShowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Select a Book to Delete " + ex.Message);


            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            ShowBooks();
        }

        private void search_textBox_TextChanged_1(object sender, EventArgs e)
        {
            string query = "select BookTitle,Author,Quantity,Price,Categories,Status,Sellerid,BookImage,BookId from Book where BookTitle like '%" + search_textBox.Text + "%'";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            sda.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}
