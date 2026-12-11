using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Techno
{
    public partial class recsale : Form
    {
        public recsale()
        {
            InitializeComponent();
            // populate combobox and grid from shared product list
            comboBox1.DisplayMember = "ProductName";
            comboBox1.DataSource = Product.Products;

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = Product.Products;

            // wire save button
            btnSave.Click += btnSave_Click;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is Product p)
            {
                if (!int.TryParse(numPrice.Text, out int sold))
                {
                    MessageBox.Show("Please enter a valid quantity sold.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (sold < 0)
                {
                    MessageBox.Show("Quantity sold cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (sold > p.Quantity)
                {
                    MessageBox.Show("Not enough stock available.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                p.Quantity -= sold;

                // record sale in shared sales store
                SalesStore.SalesList.Add(new Sale
                {
                    ProductName = p.ProductName,
                    Quantity = sold,
                    Total = sold * p.Price,
                    Time = DateTime.Now
                });

                // refresh grid to show updated stock
                dataGridView1.Refresh();
                // also refresh combobox in case you want to see updated selection
                comboBox1.Refresh();
            }
            else
            {
                MessageBox.Show("Please select a product.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
