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
    public partial class Books : Form
    {
        string bookId;
        string bookTitle;
        string bookAuthor;
        int bookQuantity;
        int bookPrice;
        string bookCategories;
        string bookStatus;
        int bookSellerId;
        int bookAdminId;
        string bookGenre;

        public string BookId { get => bookId; set => bookId = value; }
        public string BookTitle { get => bookTitle; set => bookTitle = value; }
        public string BookAuthor { get => bookAuthor; set => bookAuthor = value; }
        public int BookQuantity { get => bookQuantity; set => bookQuantity = value; }
        public int BookPrice { get => bookPrice; set => bookPrice = value; }
        public string BookCategories { get => bookCategories; set => bookCategories = value; }
        public string BookStatus { get => bookStatus; set => bookStatus = value; }
        public int BookSellerId { get => bookSellerId; set => bookSellerId = value; }
        public int BookAdminId { get => bookAdminId; set => bookAdminId = value; }
        public string BookGenre { get => bookGenre; set => bookGenre = value; }

        public Books()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

        private void label2_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(book_title_textbox.Text) ||
                    string.IsNullOrWhiteSpace(author_textBox.Text) ||
                    string.IsNullOrWhiteSpace(quantity_textBox.Text) ||
                    string.IsNullOrWhiteSpace(price_textBox.Text) ||
                    string.IsNullOrWhiteSpace(categories_combobox.Text) ||
                    string.IsNullOrWhiteSpace(status_combobox.Text) ||
                    string.IsNullOrWhiteSpace(adminid_textbox.Text) ||
                    string.IsNullOrWhiteSpace(genre_textbox.Text))
                {
                    throw new Exception("All fields are required.");
                }
                else
                {
                    Database.insertAdminBookData(
                        book_title_textbox.Text,
                        author_textBox.Text,
                        Convert.ToInt32(quantity_textBox.Text),
                        Convert.ToInt32(price_textBox.Text),
                        categories_combobox.Text,
                        status_combobox.Text,
                        Convert.ToInt32(adminid_textbox.Text),
                        genre_textbox.Text
                    );




                    book_title_textbox.ResetText();
                    author_textBox.ResetText();
                    quantity_textBox.ResetText();
                    price_textBox.ResetText();
                    categories_combobox.ResetText();
                    status_combobox.ResetText();
                    adminid_textbox.ResetText();
                    genre_textbox.ResetText();
                    bookid_textBox.ResetText();
                    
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
            Admin a1 = new Admin();
            a1.Show();
            this.Visible = false;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void ShowBooks()
        {
            string query = "SELECT BookTitle, Author, Quantity, Price, Categories, Status, AdminID, Genre, BookId FROM Book";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        public void UpdateBooks()
        {
            string query = "UPDATE Book SET " +
                           "BookTitle = '" + book_title_textbox.Text + "', " +
                           "Author = '" + author_textBox.Text + "', " +
                           "Quantity = " + Convert.ToInt32(quantity_textBox.Text) + ", " +
                           "Price = " + Convert.ToInt32(price_textBox.Text) + ", " +
                           "Categories = '" + categories_combobox.Text + "', " +
                           "Status = '" + status_combobox.Text + "', " +
                           "AdminId = " + Convert.ToInt32(adminid_textbox.Text) + ", " +
                           "Genre = '" + genre_textbox.Text + "' " +
                           "WHERE BookId = '" + bookId + "';";

            Database.updateData(query);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(book_title_textbox.Text) ||
                    string.IsNullOrWhiteSpace(author_textBox.Text) ||
                    string.IsNullOrWhiteSpace(quantity_textBox.Text) ||
                    string.IsNullOrWhiteSpace(price_textBox.Text) ||
                    string.IsNullOrWhiteSpace(categories_combobox.Text) ||
                    string.IsNullOrWhiteSpace(status_combobox.Text) ||
                    string.IsNullOrWhiteSpace(adminid_textbox.Text) ||
                    string.IsNullOrWhiteSpace(genre_textbox.Text))
                {
                    throw new Exception("All fields are required.");
                }
                else
                {
                    UpdateBooks();
                    book_title_textbox.ResetText();
                    author_textBox.ResetText();
                    quantity_textBox.ResetText();
                    price_textBox.ResetText();
                    categories_combobox.ResetText();
                    status_combobox.ResetText();
                    adminid_textbox.ResetText();
                    genre_textbox.ResetText();
                    bookid_textBox.ResetText();

                }
                    
                ShowBooks();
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

                book_title_textbox.Text = row.Cells[0].Value.ToString();
                author_textBox.Text = row.Cells[1].Value.ToString();
                quantity_textBox.Text = row.Cells[2].Value.ToString();
                price_textBox.Text = row.Cells[3].Value.ToString();
                categories_combobox.Text = row.Cells[4].Value.ToString();
                status_combobox.Text = row.Cells[5].Value.ToString();
                adminid_textbox.Text = row.Cells[6].Value.ToString();
                genre_textbox.Text = row.Cells[7].Value.ToString();
                BookId = row.Cells[8].Value.ToString();
                bookid_textBox.Text = row.Cells[8].Value.ToString();
            }
        }

        public void DeleteBooks()
        {
            string query = "DELETE FROM Book WHERE BookId = '" + BookId + "';";
            Database.deleteData(query);
        }

        private void btnDelete_Click(object sender, EventArgs e)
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
                    adminid_textbox.ResetText();
                    genre_textbox.ResetText();
                    bookid_textBox.ResetText();

                }
                    
                ShowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Select a Book to Delete " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            book_title_textbox.ResetText();
            author_textBox.ResetText();
            quantity_textBox.ResetText();
            price_textBox.ResetText();
            categories_combobox.ResetText();
            status_combobox.ResetText();
            adminid_textbox.ResetText();
            genre_textbox.ResetText();
            bookId = String.Empty;
        }

        private void status_combobox_SelectedIndexChanged(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e) 
        {
            new Login().Show();
            this.Hide();
        }

        private void search_textBox_TextChanged(object sender, EventArgs e)
        {
            string query = "SELECT BookTitle, Author, Quantity, Price, Categories, Status, SellerId, BookImage, BookId FROM Book WHERE BookTitle LIKE '%" + search_textBox.Text + "%'";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void bookid_textBox_TextChanged(object sender, EventArgs e) { }

        private void label11_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged_1(object sender, EventArgs e) { }
    }
}
