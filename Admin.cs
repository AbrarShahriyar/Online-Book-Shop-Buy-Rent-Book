using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            User u1 = new User();
            u1.Show();
            this.Visible = false;

            u1.ShowUsers();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Books b1 = new Books();
            b1.Show();
            b1.ShowBooks();

            this.Visible = false;

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
           AdminDashboard ad1 = new AdminDashboard();
            ad1.Show();
            this.Visible = false;
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Shop shop = new Shop();
            shop.Show();

            this.Visible = false;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }
    }
}
