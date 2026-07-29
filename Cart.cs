using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public partial class Cart : Form
    {
        int cart_id;
        int buyer_id;
        int BookId;
        int total_cost;
        UserDetails user;

        // For viewing cart only
        public Cart()
        {
            InitializeComponent();
            ShowCart();
        }

        // For inserting specific book
        public Cart( int bookId,UserDetails user)
        {
            InitializeComponent();

            this.user = user;

            


            //this.setBuyer_id(buyerId);
            this.setList_of_books(bookId);
            this.setTotal_cost(getBookPrice(bookId));

            // Show actual values passed and computed
            MessageBox.Show($"buyer_id = {user.userId}\nlist_of_books = {BookId}\ntotal_cost = {total_cost}");

            if (user.userId > 0 && BookId > 0 && total_cost > 0)
            {
                Database.insertCartData(user.userId, BookId, total_cost);
                
            }
            else
            {
                MessageBox.Show("Invalid data, insert skipped.");
            }

            ShowCart();
        }







        // Getter/Setter Methods
        public void setCart_id(int cart_id) => this.cart_id = cart_id;
        public void setBuyer_id(int buyer_id) => this.buyer_id = buyer_id;
        public void setList_of_books(int BookId) => this.BookId = BookId;
        public void setTotal_cost(int total_cost) => this.total_cost = total_cost;

        public int getCart_id() => cart_id;
        public int getBuyer_id() => buyer_id;
        public int getList_of_books() => BookId;
        public int getTotal_cost() => total_cost;

        // Display cart data
        private void ShowCart()
        {
            string query = "SELECT CartId, BuyerId, BookID, TotalCost FROM Cart";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
            using (SqlDataAdapter sda = new SqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dataGridView1.DataSource = null;        // ⬅️ Clear first
                dataGridView1.Rows.Clear();             // ⬅️ Force clear
                dataGridView1.DataSource = dt;          // ⬅️ Set new source
                dataGridView1.Refresh();                // ⬅️ Force UI refresh
            }
        }


        // Latest Buyer ID
        public int getLatestBuyerId()
        {
            int latestBuyerId = -1;
            string query = "SELECT TOP 1 UserID FROM [User] WHERE UserType = 'Buyer' ORDER BY UserID DESC";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    latestBuyerId = Convert.ToInt32(reader["UserID"]);
                reader.Close();
            }

            return latestBuyerId;
        }

        // Latest Book ID
        public int getLatestBookId()
        {
            int latestBookId = -1;
            string query = "SELECT TOP 1 BookId FROM Book ORDER BY BookId DESC";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                    latestBookId = Convert.ToInt32(reader["BookId"]);
                reader.Close();
            }

            return latestBookId;
        }

        // Get price for book
        public static int getBookPrice(int bookId)
        {
            int price = 0;
            string query = "SELECT Price FROM Book WHERE BookId = @BookId";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                var result = cmd.ExecuteScalar();
                if (result != null)
                    price = Convert.ToInt32(result);
            }

            return price;
        }


        // UI Event Methods
        private void btn_next_Click(object sender, EventArgs e)
        {
            Payment p1 = new Payment(BookId,user);
            p1.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Logic here if needed
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            // Logic here if needed
        }

        private void Heading_level_Click(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void customer_name_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btn_back_Click(object sender, EventArgs e)
        {

        }

        private void btn_next_Click_1(object sender, EventArgs e)
        {
            new Payment(BookId,user).Show();
            this.Hide();
        }
    }
}
