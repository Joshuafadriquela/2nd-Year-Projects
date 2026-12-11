using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Techno
{


    public partial class Add_product : Form
    {
        public Add_product()
        {
            InitializeComponent();

            // bind shared product list to grid so products persist across forms
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.DataSource = Product.Products;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void Add_product_Load(object sender, EventArgs e)
        {
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == "")
            {
                MessageBox.Show("Please enter product name.");
                return;
            }

            // Parse price and quantity from the text boxes (they are TextBox controls)
            if (!double.TryParse(numPrice.Text, out double price))
            {
                MessageBox.Show("Please enter a valid numeric price.");
                return;
            }

            if (!int.TryParse(numQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid integer quantity.");
                return;
            }

            Product newProduct = new Product()
            {
                ProductName = txtProductName.Text,
                Price = price,
                Quantity = quantity
            };

            Product.Products.Add(newProduct);

            MessageBox.Show("Product added successfully!");
        }
        private void button1_click(object sender, EventArgs e)
        {
            // Navigate back to the main form
            Form1 main = new Form1();
            main.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Hide();
        }
    }
}
