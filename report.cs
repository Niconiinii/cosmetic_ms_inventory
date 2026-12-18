using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class report : Form
    {
        public report()
        {
            InitializeComponent();
            button1.Text = "Generate Report";

            textBox1.Multiline = true;
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.ReadOnly = true;
            textBox1.Font = new Font("Consolas", 10);
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }
        private void GenerateReport()
        {
            StringBuilder reportText = new StringBuilder();

            reportText.AppendLine("COSMETIC SHOP INVENTORY REPORT");
            reportText.AppendLine("==============================");
            reportText.AppendLine("Date: " + DateTime.Now.ToString("MMMM dd, yyyy"));
            reportText.AppendLine();

            reportText.AppendLine("Product Name       Stock");
            reportText.AppendLine("------------------------------");

            // Sample cosmetic products
            string[] products =
            {
                "Lipstick",
                "Foundation",
                "Powder",
                "Mascara",
                "Blush",
                "Concealer"
            };

            int[] stocks = { 20, 15, 12, 25, 18, 10 };

            int totalStock = 0;

            for (int i = 0; i < products.Length; i++)
            {
                reportText.AppendLine(
                    products[i].PadRight(19) + stocks[i]);

                totalStock += stocks[i];
            }

            reportText.AppendLine("------------------------------");
            reportText.AppendLine("Total Products: " + products.Length);
            reportText.AppendLine("Total Stock: " + totalStock);
            reportText.AppendLine("==============================");

            textBox1.Text = reportText.ToString();

            MessageBox.Show(
                "Report Generated Successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
