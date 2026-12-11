namespace Techno
{
    partial class recsale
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
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            btnSave = new Button();
            numPrice = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 21);
            label1.Name = "label1";
            label1.Size = new Size(1355, 61);
            label1.TabIndex = 1;
            label1.Text = "Record Sale";
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-7, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1385, 87);
            panel1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(218, 222);
            label2.Name = "label2";
            label2.Size = new Size(229, 41);
            label2.TabIndex = 4;
            label2.Text = "Select Product:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(297, 327);
            label3.Name = "label3";
            label3.Size = new Size(150, 41);
            label3.TabIndex = 5;
            label3.Text = "Quantity:";
            label3.Click += label3_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(4, 658);
            panel2.Name = "panel2";
            panel2.Size = new Size(1385, 221);
            panel2.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(233, 18);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(590, 169);
            dataGridView1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(8, 18);
            label4.Name = "label4";
            label4.Size = new Size(219, 41);
            label4.TabIndex = 6;
            label4.Text = "Current Stock:";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(457, 466);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(415, 136);
            btnSave.TabIndex = 10;
            btnSave.Text = "CONFIRM SALE";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // numPrice
            // 
            numPrice.Location = new Point(470, 325);
            numPrice.Multiline = true;
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(325, 43);
            numPrice.TabIndex = 11;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(470, 222);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(325, 28);
            comboBox1.TabIndex = 12;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1080, 132);
            button1.Name = "button1";
            button1.Size = new Size(222, 89);
            button1.TabIndex = 13;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // recsale
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1379, 974);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(numPrice);
            Controls.Add(btnSave);
            Controls.Add(panel2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "recsale";
            Text = "recsale";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private Panel panel2;
        private Button btnSave;
        private TextBox numPrice;
        private ComboBox comboBox1;
        private Label label4;
        private DataGridView dataGridView1;
        private Button button1;
    }
}