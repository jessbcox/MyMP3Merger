using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Magic8Ball
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbItem.Text))
            {
                MessageBox.Show("There must be a value to add");
                return;
            }

            lstItems.Items.Add(cmbItem.Text);
            cmbItem.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstItems.Items.Clear();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstItems.Items.Count  < 2)
            {
                MessageBox.Show("Add more items!!!");
                return;
            }

            Random r = new Random();

            int index = r.Next(lstItems.Items.Count - 1);

            MessageBox.Show($"You should:{Environment.NewLine}{lstItems.Items[index]}");
        }
    }
}
