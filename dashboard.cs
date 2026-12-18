using System;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            product p = new product();
            p.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            stocks s = new stocks();
            s.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            report r = new report();
            r.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
