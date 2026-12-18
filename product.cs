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
    public partial class product : Form
    {
        public product()
        {
            InitializeComponent();

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Rows.Add("PRD-001", "lipstick", "Maybelline", "Lips", 299, 20);
            dataGridView1.Rows.Add("PRD-002", "Foundation", "L'Oreal", "Face", 550, 15);
            dataGridView1.Rows.Add("PRd-003", "Powder", "MAC", "Face", 480, 12);
            dataGridView1.Rows.Add("PRD-004", "Mascara", "Maybelline", "Eyes", 320, 25);
            dataGridView1.Rows.Add("PRD-005", "Blush", "NARS", "Cheeks", 450, 18);
            dataGridView1.Rows.Add("PRD-006", "Concealer", "Fenty", "Face", 500, 10);

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            object[] result = ShowProductDialog("Add New Product", null);
            if (result != null)
            {
                dataGridView1.Rows.Add(result);
                MessageBox.Show("Product Added Successfully!");
            }
        }

        private object[] ShowProductDialog(string title, object[] values)
        {
            using (Form form = new Form())
            {
                form.Text = title;
                form.Size = new Size(400, 400);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;

                string[] labels =
                {
            "Product ID",
            "Product Name",
            "Brand",
            "Category",
            "Price",
            "Quantity"
        };

                TextBox[] textBoxes = new TextBox[6];

                for (int i = 0; i < 6; i++)
                {
                    Label label = new Label();
                    label.Text = labels[i];
                    label.Location = new Point(20, 20 + i * 45);
                    label.Size = new Size(110, 25);

                    TextBox textbox = new TextBox();
                    textbox.Location = new Point(140, 20 + i * 45);
                    textbox.Size = new Size(200, 25);

                    if (values != null)
                        textbox.Text = Convert.ToString(values[i]);

                    textBoxes[i] = textbox;

                    form.Controls.Add(label);
                    form.Controls.Add(textbox);
                }

                Button save = new Button();
                save.Text = "Save";
                save.Location = new Point(140, 300);
                save.Size = new Size(100, 35);

                save.Click += (sender, e) =>
                {
                    foreach (TextBox tb in textBoxes)
                    {
                        if (string.IsNullOrWhiteSpace(tb.Text))
                        {
                            MessageBox.Show("Please fill in all fields!");
                            return;
                        }
                    }

                    decimal price;
                    int quantity;

                    if (!decimal.TryParse(textBoxes[4].Text, out price)
                        || price < 0)
                    {
                        MessageBox.Show("Invalid price!");
                        return;
                    }

                    if (!int.TryParse(textBoxes[5].Text, out quantity)
                        || quantity < 0)
                    {
                        MessageBox.Show("Invalid quantity!");
                        return;
                    }

                    form.DialogResult = DialogResult.OK;
                };

                form.Controls.Add(save);
                form.AcceptButton = save;

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    return new object[]
                    {
                textBoxes[0].Text.Trim(),
                textBoxes[1].Text.Trim(),
                textBoxes[2].Text.Trim(),
                textBoxes[3].Text.Trim(),
                decimal.Parse(textBoxes[4].Text),
                int.Parse(textBoxes[5].Text)
                    };
                }
            }
                return null;
            }

        
            

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit!");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            object[] currentValues = new object[6];

            for (int i = 0; i < 6; i++)
            {
                currentValues[i] = row.Cells[i].Value;
            }

            object[] updated = ShowProductDialog(
                "Edit Product",
                currentValues
            );

            if (updated != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    row.Cells[i].Value = updated[i];
                }

                MessageBox.Show("Product Updated Successfully!");
            }

        }
        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product row to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
        }

    }
}
