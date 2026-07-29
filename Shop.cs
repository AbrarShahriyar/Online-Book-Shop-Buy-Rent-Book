using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    public partial class Shop : Form
    {

        UserDetails user;
        public Shop(UserDetails user)
        {
            InitializeComponent();
            this.user = user;

           
        }

        public Shop()
        {
            InitializeComponent();
        }

        private void LoadBooks(string titleFilter = "", string categoryFilter = "")
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True"))
            {
                StringBuilder queryBuilder = new StringBuilder("SELECT BookID, BookTitle, Categories, BookImage FROM Book WHERE Status = 'Available'");

                if (!string.IsNullOrEmpty(titleFilter))
                {
                    queryBuilder.Append(" AND BookTitle LIKE @BookTitle");
                }

                if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                {
                    queryBuilder.Append(" AND Categories = @Categories");
                }

                SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), con);

                if (!string.IsNullOrEmpty(titleFilter))
                    cmd.Parameters.AddWithValue("@BookTitle", "%" + titleFilter + "%");

                if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                    cmd.Parameters.AddWithValue("@Categories", categoryFilter);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    flowLayoutPanelBooks.Controls.Clear();

                    while (reader.Read())
                    {
                        int bookId = Convert.ToInt32(reader["BookID"]);
                        string title = reader["BookTitle"].ToString();
                        string category = reader["Categories"].ToString();

                        PictureBox pb = new PictureBox
                        {
                            Width = 150,
                            Height = 210,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            Cursor = Cursors.Hand,
                            Tag = bookId
                        };

                        if (reader["BookImage"] != DBNull.Value)
                        {
                            byte[] imgBytes = (byte[])reader["BookImage"];
                            using (MemoryStream ms = new MemoryStream(imgBytes))
                            {
                                pb.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            string path = Path.Combine(Application.StartupPath, "Images", "placeholder.png");
                            if (File.Exists(path))
                            {
                                pb.Image = Image.FromFile(path);
                            }
                            else
                            {
                                pb.BackColor = Color.LightGray; // Fallback if not found
                            }
                        }


                        ToolTip tooltip = new ToolTip();
                        tooltip.SetToolTip(pb, $"{title}\nCategory: {category}");

                        pb.Click += BookPicture_Click;
                        flowLayoutPanelBooks.Controls.Add(pb);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void BookPicture_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            if (pb != null && pb.Tag != null)
            {
                int bookId = (int)pb.Tag;
                BookDetailsForm detailsForm = new BookDetailsForm(bookId,user);
                detailsForm.ShowDialog();
            }
        }

        private void Books_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All");

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-UT1KM8N;Initial Catalog=Online_Book_Shop;Integrated Security=True;TrustServerCertificate=True"))
            {
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Categories FROM Book", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["Categories"].ToString());
                }
                con.Close();
            }

            comboBox1.SelectedIndex = 0; // Default to "All"
            LoadBooks(); // Load all books initially
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();
            string category = comboBox1.SelectedItem?.ToString() ?? "";
            LoadBooks(title, category);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();
            string category = comboBox1.SelectedItem?.ToString() ?? "";
            LoadBooks(title, category);
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void flowLayoutPanelBooks_Paint(object sender, PaintEventArgs e) { }

        private void Profile_Click(object sender, EventArgs e)
        {   
     
            new UserProfile(user).Show();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
}
