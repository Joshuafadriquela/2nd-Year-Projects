namespace Techno
{
    partial class Utang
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label4 = new Label();
            dgvUtang = new DataGridView();
            button3 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUtang).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 13);
            label1.Name = "label1";
            label1.Size = new Size(1355, 61);
            label1.TabIndex = 1;
            label1.Text = "Utang Manager";
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-5, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1355, 83);
            panel1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 175);
            label2.Name = "label2";
            label2.Size = new Size(252, 41);
            label2.TabIndex = 3;
            label2.Text = "Customer Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(189, 266);
            label3.Name = "label3";
            label3.Size = new Size(140, 41);
            label3.TabIndex = 4;
            label3.Text = "Amount:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(344, 175);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(418, 50);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(344, 266);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(418, 50);
            textBox2.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button1.Location = new Point(317, 475);
            button1.Name = "button1";
            button1.Size = new Size(264, 90);
            button1.TabIndex = 7;
            button1.Text = "Add Utang";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            button2.Location = new Point(637, 475);
            button2.Name = "button2";
            button2.Size = new Size(264, 90);
            button2.TabIndex = 8;
            button2.Text = "Record Payment";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 670);
            label4.Name = "label4";
            label4.Size = new Size(1355, 61);
            label4.TabIndex = 9;
            label4.Text = "Customer Balances:";
            // 
            // dgvUtang
            // 
            dgvUtang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUtang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUtang.Location = new Point(77, 734);
            dgvUtang.Name = "dgvUtang";
            dgvUtang.RowHeadersWidth = 51;
            dgvUtang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtang.Size = new Size(1000, 200);
            dgvUtang.TabIndex = 10;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(1242, 101);
            button3.Name = "button3";
            button3.Size = new Size(108, 94);
            button3.TabIndex = 14;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Utang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1379, 1020);
            Controls.Add(button3);
            Controls.Add(dgvUtang);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Utang";
            Text = "utang";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUtang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Label label4;
        private DataGridView dgvUtang;
        private Button button3;
    }
}