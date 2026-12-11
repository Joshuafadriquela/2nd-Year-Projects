using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Techno
{
    public partial class Utang : Form
    {
        private BindingList<Debt> debts = new BindingList<Debt>();

        private class Debt
        {
            public string Name { get; set; }
            public double Amount { get; set; }
        }

        public Utang()
        {
            InitializeComponent();
            // initialize grid datasource
            dgvUtang.AutoGenerateColumns = true;
            dgvUtang.DataSource = debts;

            // wire button events (designer wires button2 but ensure both are wired)
            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(textBox2.Text, out double amount))
            {
                MessageBox.Show("Please enter a valid numeric amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            debts.Add(new Debt { Name = name, Amount = amount });

            // clear inputs
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvUtang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more rows to remove.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Collect items to remove to avoid modifying collection while iterating selected rows
            var toRemove = new List<Debt>();
            foreach (DataGridViewRow row in dgvUtang.SelectedRows)
            {
                if (row.DataBoundItem is Debt d)
                    toRemove.Add(d);
            }

            foreach (var d in toRemove)
                debts.Remove(d);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
