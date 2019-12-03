using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NameShuffle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {

        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            if (!txtName.Text.HasValue())
            {
                MessageBox.Show("You must enter a name.");
                txtName.Focus();
            }

            if (lstNames.Items.Contains(txtName.Text))
            {
                MessageBox.Show("That name is already on the list. Enter a different one.");
                txtName.Focus();
            }

            lstNames.Items.Add(txtName.Text);
            txtName.Text = "";
        }

        private void lstNames_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var index = lstNames.IndexFromPoint(e.Location);

                if (index > -1)
                {
                    lstNames.SelectedIndex = index;
                    cmsNamesMenu.Show(Cursor.Position);
                }
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnAddName_Click(sender, e);
                txtName.Focus();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

        }

        private void lstPairs_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var index = lstNames.IndexFromPoint(e.Location);

                if (index > -1)
                {
                    lstNames.SelectedIndex = index;
                    cmsPairsMenu.Show(Cursor.Position);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
