using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    internal static class Database
    {


        public static void insertBookData(string title, string author, int quantity, int price, string category, string status, int sellerID)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            con.Open();

            string insert_query = "Insert Into Book ( BookTitle, Author, Quantity, Price, Categories, Status, SellerID) VALUES ('" + title + "','" + author + "'," + quantity + ", " + price + ", '" + category + "', '" + status + "', " + sellerID + ")";

            SqlCommand cmd = new SqlCommand(insert_query, con);



            cmd.ExecuteNonQuery();


            con.Close();


            MessageBox.Show("Inserted succesfully");


        }


        public static void updateData(string query)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);


            cmd.ExecuteNonQuery();

            con.Close();


            MessageBox.Show("Updated succesfully");



        }


        public static void deleteData(string query)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");


            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);


            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Deleted succesfully");


        }

        public static void insertUserData(string name, string email, string password, string usertype, int status)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            con.Open();

            string insert_query = "INSERT INTO [User] ( Name,Email,Password,UserType,Status) VALUES ('" + name + "','" + email + "','" + password + "','" + usertype + "','" + status + "')";

            SqlCommand cmd = new SqlCommand(insert_query, con);



            cmd.ExecuteNonQuery();


            con.Close();


            MessageBox.Show("Inserted succesfully");


        }

        public static void insertAdminBookData(string title, string author, int quantity, int price, string category, string status, int adminID, string genre)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            con.Open();

            string insert_query = "Insert Into Book ( BookTitle, Author, Quantity, Price, Categories, Status, AdminID,Genre) VALUES ('" + title + "','" + author + "'," + quantity + ", " + price + ", '" + category + "', '" + status + "', " + adminID + ",'" + genre + "')";

            SqlCommand cmd = new SqlCommand(insert_query, con);



            cmd.ExecuteNonQuery();


            con.Close();


            MessageBox.Show("Inserted succesfully");


        }
        public static void insert(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Inserted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static void search(string query)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");

            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                // Example: show CartId
                MessageBox.Show("Cart ID: " + reader["CartId"].ToString());
            }
            else
            {
                MessageBox.Show("No data found.");
            }

            reader.Close();
            con.Close();
        }
        public static void insertCartData(int buyerId, int bookId, int price)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;"))
            {
                string query = "INSERT INTO Cart (BuyerId, BookID, TotalCost) VALUES (@BuyerId, @BookId, @Price)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BuyerId", buyerId);
                    cmd.Parameters.AddWithValue("@BookId", bookId);
                    cmd.Parameters.AddWithValue("@Price", price);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Cart inserted successfully!");
                    }
                }
            }
        }



        public static DataTable GetData(String query)
        {
            string connectionString = "Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True";


            SqlConnection connection = new SqlConnection(connectionString);

            DataTable totalTable = new DataTable();


            
            
              
                SqlCommand command = new SqlCommand(query, connection);

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                try
                {
                   
                    connection.Open();

                    
                    adapter.Fill(totalTable);

                    
                    connection.Close();
                }
                catch (Exception ex)
                {
                   
                    Console.WriteLine("Something went wrong: " + ex.Message);
                }
            

            return totalTable;





        }








    }
}