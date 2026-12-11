namespace Techno
{
    partial class report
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
            labelTotal = new Label();
            chartPanel = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 26);
            label1.Name = "label1";
            label1.Size = new Size(1355, 61);
            label1.TabIndex = 2;
            label1.Text = "Sales Report";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-2, 18);
            panel1.Name = "panel1";
            panel1.Size = new Size(1385, 87);
            panel1.TabIndex = 3;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 21);
            label2.Name = "label2";
            label2.Size = new Size(380, 61);
            label2.TabIndex = 4;
            label2.Text = "Total Sales This Month:";
            // 
            // labelTotal
            // 
            labelTotal.BackColor = Color.Transparent;
            labelTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotal.Location = new Point(400, 21);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(300, 61);
            labelTotal.TabIndex = 5;
            labelTotal.Text = "₱0.00";
            // 
            // chartPanel
            // 
            chartPanel.BackColor = Color.Transparent;
            chartPanel.Location = new Point(200, 150);
            chartPanel.Name = "chartPanel";
            chartPanel.Size = new Size(900, 350);
            chartPanel.TabIndex = 6;
            chartPanel.Paint += chartPanel_Paint;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(labelTotal);
            panel2.Location = new Point(-2, 571);
            panel2.Name = "panel2";
            panel2.Size = new Size(1385, 91);
            panel2.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.pngimg_com___buttons_PNG128;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1261, -7);
            button1.Name = "button1";
            button1.Size = new Size(108, 94);
            button1.TabIndex = 13;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // report
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._360_F_351512882_2kFH8IaSe4lyA7SXBLzEXyGKNEgbO1iH;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1379, 974);
            Controls.Add(chartPanel);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "report";
            Text = "report";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label labelTotal;
        private Panel chartPanel;
        private Panel panel2;
        private Button button1;
    }
}