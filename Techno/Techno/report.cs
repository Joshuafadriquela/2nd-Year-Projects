using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Techno
{
    public partial class report : Form
    {
        public report()
        {
            InitializeComponent();
            // subscribe to sales changes and initialize
            SalesStore.SalesList.ListChanged += SalesList_ListChanged;
            UpdateChartAndTotal();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void SalesList_ListChanged(object? sender, ListChangedEventArgs e)
        {
            UpdateChartAndTotal();
        }

        private List<(string Name, double Total)> chartData = new List<(string, double)>();

        private void UpdateChartAndTotal()
        {
            // aggregate sales by product
            chartData = SalesStore.SalesList.GroupBy(s => s.ProductName)
                .Select(g => (Name: g.Key, Total: g.Sum(x => x.Total)))
                .OrderBy(x => x.Name)
                .ToList();

            double total = SalesStore.SalesList.Sum(s => s.Total);
            if (labelTotal.InvokeRequired)
            {
                labelTotal.Invoke(() => labelTotal.Text = total.ToString("C2"));
            }
            else
            {
                labelTotal.Text = total.ToString("C2");
            }

            chartPanel?.Invalidate();
        }

        private void chartPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(chartPanel.BackColor);

            if (chartData == null || chartData.Count == 0)
            {
                using var ft = new Font("Segoe UI", 12);
                g.DrawString("No sales yet", ft, Brushes.Black, new PointF(10, 10));
                return;
            }

            int w = chartPanel.ClientSize.Width;
            int h = chartPanel.ClientSize.Height;
            int margin = 50;
            int plotW = w - margin * 2;
            int plotH = h - margin * 2;

            double max = chartData.Max(x => x.Total);
            if (max <= 0) max = 1;

            int n = chartData.Count;
            int barWidth = Math.Max(20, plotW / (n * 2));
            int spacing = (plotW - n * barWidth) / (n + 1);
            int x = margin + spacing;

            using var axisPen = new Pen(Color.Black, 1);
            g.DrawLine(axisPen, margin, h - margin, w - margin, h - margin);

            for (int i = 0; i < n; i++)
            {
                var item = chartData[i];
                double value = item.Total;
                int barH = (int)(value / max * (plotH - 20));
                Rectangle rect = new Rectangle(x, h - margin - barH, barWidth, barH);
                g.FillRectangle(Brushes.SteelBlue, rect);
                g.DrawRectangle(Pens.Black, rect);

                using var ft = new Font("Segoe UI", 9);
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(item.Name, ft, Brushes.Black, x + barWidth / 2f, h - margin + 4, sf);

                using var ftv = new Font("Segoe UI", 9, FontStyle.Bold);
                g.DrawString(item.Total.ToString("C0"), ftv, Brushes.Black, x + barWidth / 2f, h - margin - barH - 18, sf);

                x += barWidth + spacing;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Hide();
        }
    }
}
