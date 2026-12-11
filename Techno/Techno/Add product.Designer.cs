namespace Techno
{
    partial class Add_product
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
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtProductName = new TextBox();
            numPrice = new TextBox();
            numQuantity = new TextBox();
            btnSave = new Button();
            label6 = new Label();
            dgvProducts = new DataGridView();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 20);
            label1.Name = "label1";
            label1.Size = new Size(1355, 61);
            label1.TabIndex = 0;
            label1.Text = "Add Product";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-7, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1385, 87);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.Location = new Point(70, 131);
            label2.Name = "label2";
            label2.Size = new Size(196, 57);
            label2.TabIndex = 2;
            label2.Text = "Product Name:";
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label3.Location = new Point(170, 207);
            label3.Name = "label3";
            label3.Size = new Size(77, 57);
            label3.TabIndex = 3;
            label3.Text = "Price:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label4.Location = new Point(130, 280);
            label4.Name = "label4";
            label4.Size = new Size(117, 57);
            label4.TabIndex = 4;
            label4.Text = "Quantity:";
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.Location = new Point(60, 352);
            label5.Name = "label5";
            label5.Size = new Size(196, 57);
            label5.TabIndex = 5;
            label5.Text = "Expiration Date:";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(252, 131);
            txtProductName.Multiline = true;
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(326, 41);
            txtProductName.TabIndex = 6;
            // 
            // numPrice
            // 
            numPrice.Location = new Point(253, 207);
            numPrice.Multiline = true;
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(325, 43);
            numPrice.TabIndex = 7;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(253, 280);
            numQuantity.Multiline = true;
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(325, 39);
            numQuantity.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(556, 447);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(267, 107);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save Product";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label6.Location = new Point(109, 633);
            label6.Name = "label6";
            label6.Size = new Size(404, 57);
            label6.TabIndex = 10;
            label6.Text = "Existing Products:";
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(109, 684);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(915, 262);
            dgvProducts.TabIndex = 11;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1201, 93);
            button1.Name = "button1";
            button1.Size = new Size(108, 107);
            button1.TabIndex = 12;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // Add_product
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1379, 974);
            Controls.Add(button1);
            Controls.Add(dgvProducts);
            Controls.Add(label6);
            Controls.Add(btnSave);
            Controls.Add(numQuantity);
            Controls.Add(numPrice);
            Controls.Add(txtProductName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Add_product";
            Text = "Add_product";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtProductName;
        private TextBox numPrice;
        private TextBox numQuantity;
        private Button btnSave;
        private Label label6;
        private DataGridView dgvProducts;
        private Button button1;
    }
}