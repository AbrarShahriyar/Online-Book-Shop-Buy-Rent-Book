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
    public partial class Payment : Form
    {
        int payment_id;
        int order_id;
        int amount;
        string payment_methood;
        string status;

        UserDetails user;

        int BookId;
        public void setPayment_id(int payment_id)
        {
            this.payment_id = payment_id;
        }
        public void setOrder_id(int order_id)
        {
            this.order_id = order_id;
        }
        public void setAmount(int amount)
        {
            this.amount = amount;
        }
        public void setPaymentMethod(string payment_methood)
        {
            this.payment_methood = payment_methood;
        }
        public void setStatus(string Status)
        {
            this.status = status;
        }
        public int getPayment_id()
        {
            return payment_id;
        }
        public int getOrder_id()
        {
            return order_id;
        }
        public int getAmount()
        {
            return amount;
        }

        public string getPaymentMethod()
        {
            return status;
        }
        public string getStatus()
        {
            return status;
        }


        public Payment(int bookId,UserDetails user)
        {
            InitializeComponent();
            // this .setPayment_id(6003);
            this.setOrder_id(6001);
            this.setAmount(6002);
            this.setPaymentMethod("Cash on Delivery");
            this.setStatus("Pending");
            getInsert();
            this.user = user;
            this.BookId = bookId;

            DataTable dt = Database.GetData("SELECT BookTitle,Price FROM Book WHERE BookID = " + bookId);






            String bookTitle = null ;
            String Price = null ;

            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                   
                        bookTitle = row["BookTitle"].ToString();
                        Price = row["Price"].ToString();
                   
                }
                    

            }
            else
            {
                MessageBox.Show("❌ No matching book found.");
            }

                order_id_level.Text = "Book Title : " + bookTitle;
            order_price.Text = "Price : " + Price;

        }








        SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;");
      











        private void getInsert()
        {

            string query = "INSERT INTO Payment( OrderId, Amount, PaymentMethod, Status) " +
                           "VALUES ('" + getOrder_id() + "','" + getAmount() + "','" + getPaymentMethod() + "','" + getStatus() + "');";
            Database.insert(query);
        }







        private void btn_back_Click(object sender, EventArgs e)
        {
            Cart cart = new Cart(); 
            cart.Show();
            Hide();
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cashOnDeliveryCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (cashOnDeliveryCheckBox.Checked = true)
            {
                bkashCheckBox.Visible = false;
                nogodCheckBox.Visible = false;
                rocketCheckBox.Visible = false;
            }
        }

        private void bkashCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (bkashCheckBox.Checked = true)
            {
                cashOnDeliveryCheckBox.Visible = false;
                nogodCheckBox.Visible = false;
                rocketCheckBox.Visible = false;
            }
        }

        private void nogodCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (nogodCheckBox.Checked = true)
            {
                bkashCheckBox.Visible = false;
                cashOnDeliveryCheckBox.Visible = false; rocketCheckBox.Visible = false;
            }
        }

        private void rocketCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (rocketCheckBox.Checked = true)
            {
                cashOnDeliveryCheckBox.Visible = false;
                nogodCheckBox.Visible = false;
                bkashCheckBox.Visible = false;

            }
        }

        private void btn_back_Click_1(object sender, EventArgs e)
        {

        }

        private void Payment_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment Successful! \nThank you for your purchase!");
            new Shop(user);
        }
    }
}
