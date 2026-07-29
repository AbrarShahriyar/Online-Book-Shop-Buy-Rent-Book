using System.Drawing;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    partial class Cart
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Heading_level = new System.Windows.Forms.Label();
            this.customer_name = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Customer_mobile_no = new System.Windows.Forms.Label();
            this.product_details_label = new System.Windows.Forms.Label();
            this.quantity_label = new System.Windows.Forms.Label();
            this.price_label = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_back = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_next = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Heading_level
            // 
            this.Heading_level.AutoSize = true;
            this.Heading_level.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Heading_level.Font = new System.Drawing.Font("Segoe Script", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Heading_level.ForeColor = System.Drawing.Color.Tomato;
            this.Heading_level.Location = new System.Drawing.Point(12, 22);
            this.Heading_level.Name = "Heading_level";
            this.Heading_level.Size = new System.Drawing.Size(287, 44);
            this.Heading_level.TabIndex = 0;
            this.Heading_level.Text = "Online Book Shop";
            // 
            // customer_name
            // 
            this.customer_name.AutoSize = true;
            this.customer_name.ForeColor = System.Drawing.SystemColors.Highlight;
            this.customer_name.Location = new System.Drawing.Point(172, 74);
            this.customer_name.Name = "customer_name";
            this.customer_name.Size = new System.Drawing.Size(104, 16);
            this.customer_name.TabIndex = 4;
            this.customer_name.Text = "Customer Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(612, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 5;
            // 
            // Customer_mobile_no
            // 
            this.Customer_mobile_no.AutoSize = true;
            this.Customer_mobile_no.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Customer_mobile_no.Location = new System.Drawing.Point(172, 98);
            this.Customer_mobile_no.Name = "Customer_mobile_no";
            this.Customer_mobile_no.Size = new System.Drawing.Size(134, 16);
            this.Customer_mobile_no.TabIndex = 6;
            this.Customer_mobile_no.Text = "Customer Mobile NO:";
            // 
            // product_details_label
            // 
            this.product_details_label.AutoSize = true;
            this.product_details_label.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.product_details_label.Location = new System.Drawing.Point(51, 146);
            this.product_details_label.Name = "product_details_label";
            this.product_details_label.Size = new System.Drawing.Size(166, 27);
            this.product_details_label.TabIndex = 7;
            this.product_details_label.Text = "Product Details ";
            // 
            // quantity_label
            // 
            this.quantity_label.AutoSize = true;
            this.quantity_label.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantity_label.Location = new System.Drawing.Point(308, 146);
            this.quantity_label.Name = "quantity_label";
            this.quantity_label.Size = new System.Drawing.Size(101, 27);
            this.quantity_label.TabIndex = 8;
            this.quantity_label.Text = "Quantity:";
            // 
            // price_label
            // 
            this.price_label.AutoSize = true;
            this.price_label.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price_label.Location = new System.Drawing.Point(522, 146);
            this.price_label.Name = "price_label";
            this.price_label.Size = new System.Drawing.Size(59, 27);
            this.price_label.TabIndex = 9;
            this.price_label.Text = "Price";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(34, 186);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(687, 214);
            this.panel1.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 2);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(682, 208);
            this.dataGridView1.TabIndex = 0;
            // 
            // btn_back
            // 
            this.btn_back.BackgroundImage = global::Online_Book_Shop.Properties.Resources.back;
            this.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_back.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_back.ForeColor = System.Drawing.Color.Green;
            this.btn_back.Location = new System.Drawing.Point(3, 48);
            this.btn_back.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_back.Name = "btn_back";
            this.btn_back.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_back.Size = new System.Drawing.Size(60, 42);
            this.btn_back.TabIndex = 11;
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Online_Book_Shop.Properties.Resources.Online_Payment1;
            this.pictureBox1.Location = new System.Drawing.Point(744, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(567, 518);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // btn_next
            // 
            this.btn_next.BackgroundImage = global::Online_Book_Shop.Properties.Resources.ChatGPT_Image_Jun_28__2025__03_38_52_AM;
            this.btn_next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_next.ForeColor = System.Drawing.Color.Green;
            this.btn_next.Location = new System.Drawing.Point(621, 430);
            this.btn_next.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_next.Name = "btn_next";
            this.btn_next.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_next.Size = new System.Drawing.Size(100, 34);
            this.btn_next.TabIndex = 1;
            this.btn_next.Text = "Next";
            this.btn_next.UseVisualStyleBackColor = true;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click_1);
            // 
            // Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(1307, 511);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.price_label);
            this.Controls.Add(this.quantity_label);
            this.Controls.Add(this.product_details_label);
            this.Controls.Add(this.Customer_mobile_no);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.customer_name);
            this.Controls.Add(this.btn_next);
            this.Controls.Add(this.Heading_level);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Cart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cart";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label Heading_level;
        private Button btn_next;
        private Label customer_name;
        private Label label1;
        private Label Customer_mobile_no;
        private Label product_details_label;
        private Label quantity_label;
        private Label price_label;
        private PictureBox pictureBox1;
        private Button btn_back;
        private Panel panel1;
        private DataGridView dataGridView1;
    }
}