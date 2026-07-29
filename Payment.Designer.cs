using System.Drawing;
using System.Windows.Forms;

namespace Online_Book_Shop
{
    partial class Payment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.bkashpictureBox = new System.Windows.Forms.PictureBox();
            this.nogodPictureBox = new System.Windows.Forms.PictureBox();
            this.rocketPictureBox = new System.Windows.Forms.PictureBox();
            this.btn_back = new System.Windows.Forms.Button();
            this.bkashCheckBox = new System.Windows.Forms.CheckBox();
            this.nogodCheckBox = new System.Windows.Forms.CheckBox();
            this.rocketCheckBox = new System.Windows.Forms.CheckBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.order_id_level = new System.Windows.Forms.Label();
            this.order_price = new System.Windows.Forms.Label();
            this.btn_next = new System.Windows.Forms.Button();
            this.cash_on_delivery_text = new System.Windows.Forms.Label();
            this.cashOnDeliveryCheckBox = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.bkashpictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nogodPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rocketPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // bkashpictureBox
            // 
            this.bkashpictureBox.BackgroundImage = global::Online_Book_Shop.Properties.Resources.bkash_payment;
            this.bkashpictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.bkashpictureBox.InitialImage = global::Online_Book_Shop.Properties.Resources.bkash_payment;
            this.bkashpictureBox.Location = new System.Drawing.Point(954, 133);
            this.bkashpictureBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bkashpictureBox.Name = "bkashpictureBox";
            this.bkashpictureBox.Size = new System.Drawing.Size(274, 66);
            this.bkashpictureBox.TabIndex = 0;
            this.bkashpictureBox.TabStop = false;
            // 
            // nogodPictureBox
            // 
            this.nogodPictureBox.BackgroundImage = global::Online_Book_Shop.Properties.Resources.nagad_payment;
            this.nogodPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.nogodPictureBox.InitialImage = global::Online_Book_Shop.Properties.Resources.bkash_payment;
            this.nogodPictureBox.Location = new System.Drawing.Point(955, 204);
            this.nogodPictureBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nogodPictureBox.Name = "nogodPictureBox";
            this.nogodPictureBox.Size = new System.Drawing.Size(273, 58);
            this.nogodPictureBox.TabIndex = 1;
            this.nogodPictureBox.TabStop = false;
            // 
            // rocketPictureBox
            // 
            this.rocketPictureBox.BackgroundImage = global::Online_Book_Shop.Properties.Resources.rocket_payment;
            this.rocketPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.rocketPictureBox.InitialImage = global::Online_Book_Shop.Properties.Resources.bkash_payment;
            this.rocketPictureBox.Location = new System.Drawing.Point(955, 267);
            this.rocketPictureBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rocketPictureBox.Name = "rocketPictureBox";
            this.rocketPictureBox.Size = new System.Drawing.Size(273, 66);
            this.rocketPictureBox.TabIndex = 2;
            this.rocketPictureBox.TabStop = false;
            // 
            // btn_back
            // 
            this.btn_back.BackgroundImage = global::Online_Book_Shop.Properties.Resources.back;
            this.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_back.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_back.ForeColor = System.Drawing.Color.Transparent;
            this.btn_back.Location = new System.Drawing.Point(12, 22);
            this.btn_back.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_back.Name = "btn_back";
            this.btn_back.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_back.Size = new System.Drawing.Size(46, 42);
            this.btn_back.TabIndex = 12;
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click_1);
            // 
            // bkashCheckBox
            // 
            this.bkashCheckBox.AutoSize = true;
            this.bkashCheckBox.Location = new System.Drawing.Point(914, 163);
            this.bkashCheckBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bkashCheckBox.Name = "bkashCheckBox";
            this.bkashCheckBox.Size = new System.Drawing.Size(18, 17);
            this.bkashCheckBox.TabIndex = 13;
            this.bkashCheckBox.UseVisualStyleBackColor = true;
            // 
            // nogodCheckBox
            // 
            this.nogodCheckBox.AutoSize = true;
            this.nogodCheckBox.Location = new System.Drawing.Point(914, 220);
            this.nogodCheckBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nogodCheckBox.Name = "nogodCheckBox";
            this.nogodCheckBox.Size = new System.Drawing.Size(18, 17);
            this.nogodCheckBox.TabIndex = 14;
            this.nogodCheckBox.UseVisualStyleBackColor = true;
            // 
            // rocketCheckBox
            // 
            this.rocketCheckBox.AutoSize = true;
            this.rocketCheckBox.Location = new System.Drawing.Point(916, 284);
            this.rocketCheckBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rocketCheckBox.Name = "rocketCheckBox";
            this.rocketCheckBox.Size = new System.Drawing.Size(18, 17);
            this.rocketCheckBox.TabIndex = 15;
            this.rocketCheckBox.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Online_Book_Shop.Properties.Resources.Online_Payment1;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Location = new System.Drawing.Point(215, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(638, 185);
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // order_id_level
            // 
            this.order_id_level.AutoSize = true;
            this.order_id_level.ForeColor = System.Drawing.SystemColors.Highlight;
            this.order_id_level.Location = new System.Drawing.Point(215, 220);
            this.order_id_level.Name = "order_id_level";
            this.order_id_level.Size = new System.Drawing.Size(71, 16);
            this.order_id_level.TabIndex = 17;
            this.order_id_level.Text = "Book Title:";
            // 
            // order_price
            // 
            this.order_price.AutoSize = true;
            this.order_price.ForeColor = System.Drawing.SystemColors.Highlight;
            this.order_price.Location = new System.Drawing.Point(612, 218);
            this.order_price.Name = "order_price";
            this.order_price.Size = new System.Drawing.Size(50, 16);
            this.order_price.TabIndex = 18;
            this.order_price.Text = "PRICE:";
            // 
            // btn_next
            // 
            this.btn_next.BackgroundImage = global::Online_Book_Shop.Properties.Resources.ChatGPT_Image_Jun_28__2025__03_38_52_AM;
            this.btn_next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_next.ForeColor = System.Drawing.Color.Green;
            this.btn_next.Location = new System.Drawing.Point(1128, 377);
            this.btn_next.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_next.Name = "btn_next";
            this.btn_next.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btn_next.Size = new System.Drawing.Size(100, 34);
            this.btn_next.TabIndex = 19;
            this.btn_next.Text = "Next";
            this.btn_next.UseVisualStyleBackColor = true;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // cash_on_delivery_text
            // 
            this.cash_on_delivery_text.AutoSize = true;
            this.cash_on_delivery_text.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cash_on_delivery_text.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cash_on_delivery_text.Location = new System.Drawing.Point(955, 94);
            this.cash_on_delivery_text.Name = "cash_on_delivery_text";
            this.cash_on_delivery_text.Size = new System.Drawing.Size(145, 20);
            this.cash_on_delivery_text.TabIndex = 20;
            this.cash_on_delivery_text.Text = "CASH ON DELIVERY";
            // 
            // cashOnDeliveryCheckBox
            // 
            this.cashOnDeliveryCheckBox.AutoSize = true;
            this.cashOnDeliveryCheckBox.Location = new System.Drawing.Point(914, 96);
            this.cashOnDeliveryCheckBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cashOnDeliveryCheckBox.Name = "cashOnDeliveryCheckBox";
            this.cashOnDeliveryCheckBox.Size = new System.Drawing.Size(18, 17);
            this.cashOnDeliveryCheckBox.TabIndex = 21;
            this.cashOnDeliveryCheckBox.UseVisualStyleBackColor = true;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(1307, 511);
            this.Controls.Add(this.cashOnDeliveryCheckBox);
            this.Controls.Add(this.cash_on_delivery_text);
            this.Controls.Add(this.btn_next);
            this.Controls.Add(this.order_price);
            this.Controls.Add(this.order_id_level);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.rocketCheckBox);
            this.Controls.Add(this.nogodCheckBox);
            this.Controls.Add(this.bkashCheckBox);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.rocketPictureBox);
            this.Controls.Add(this.nogodPictureBox);
            this.Controls.Add(this.bkashpictureBox);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.Payment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bkashpictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nogodPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rocketPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PictureBox bkashpictureBox;
        private PictureBox nogodPictureBox;
        private PictureBox rocketPictureBox;
        private Button btn_back;
        private CheckBox bkashCheckBox;
        private CheckBox nogodCheckBox;
        private CheckBox rocketCheckBox;
        private PictureBox pictureBox1;
        private Label order_id_level;
        private Label order_price;
        private Button btn_next;
        private Label cash_on_delivery_text;
        private CheckBox cashOnDeliveryCheckBox;
    }
}