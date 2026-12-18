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
    public partial class stocks : Form
    {
        public stocks()
        {
            InitializeComponent();
            // Stock In (+)
            button1.Text = "+";
            button1.Font = new Font("Arial", 24, FontStyle.Bold);
            button1.TextAlign = ContentAlignment.MiddleCenter;

            // Stock Out (-)
            button2.Text = "-";
            button2.Font = new Font("Arial", 24, FontStyle.Bold);
            button2.TextAlign = ContentAlignment.MiddleCenter;
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("ID", "Product ID");
            dataGridView1.Columns.Add("Name", "Product Name");
            dataGridView1.Columns.Add("Quantity", "Current Stock");

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Sample cosmetic products
            dataGridView1.Rows.Add("PRD-001", "Lipstick" , 20);
            dataGridView1.Rows.Add("PRD-002", "Foundation", 15);
            dataGridView1.Rows.Add("PRD-003", "Powder" , 12);
            dataGridView1.Rows.Add("PRD-004", "Mascara" , 25);
            dataGridView1.Rows.Add("PRD-005", "Blush", 18);
            dataGridView1.Rows.Add("PRD-006", "Concealer", 10);

            dataGridView1.ClearSelection();

            

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
       
        // stock in
        private void button1_Click(object sender, EventArgs e)
        {
            UpdateStock(true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateStock(false);
        }
        private void UpdateStock(bool stockIn)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first!");
                return;
            }

            DataGridViewRow row =
                dataGridView1.SelectedRows[0];

            int currentStock =
                Convert.ToInt32(row.Cells[2].Value);

            using (Form form = new Form())
            {
                form.Text = stockIn ? "Stock In" : "Stock Out";
                form.Size = new Size(320, 190);
                form.StartPosition =
                    FormStartPosition.CenterParent;
                form.FormBorderStyle =
                    FormBorderStyle.FixedDialog;

                Label label = new Label();
                label.Text = "Enter Quantity:";
                label.Location = new Point(20, 20);
                label.AutoSize = true;

                NumericUpDown quantity = new NumericUpDown();
                quantity.Location = new Point(140, 18);
                quantity.Minimum = 1;
                quantity.Maximum = stockIn
                    ? 100000
                    : Math.Max(1, currentStock);

                Button save = new Button();
                save.Text = "Save";
                save.Location = new Point(140, 75);
                save.Size = new Size(100, 35);

                save.Click += (s, args) =>
                {
                    int amount = (int)quantity.Value;

                    if (stockIn)
                    {
                        if (currentStock > int.MaxValue - amount)
                        {
                            MessageBox.Show("Stock quantity is too large!");
                            return;
                        }

                        currentStock += amount;
                    }
                    else
                    {
                        if (amount > currentStock)
                        {
                            MessageBox.Show("Not enough stock!");
                            return;
                        }

                        currentStock -= amount;
                    }

                    row.Cells[2].Value = currentStock;

                    MessageBox.Show(
                        "Stock Updated Successfully!");

                    form.DialogResult = DialogResult.OK;
                };

                form.Controls.Add(label);
                form.Controls.Add(quantity);
                form.Controls.Add(save);

                form.ShowDialog(this);
            }
        }
    }
}
