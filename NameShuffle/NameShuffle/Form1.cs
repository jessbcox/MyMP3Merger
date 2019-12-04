using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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

            lstNames.DisplayMember = "Name";
            lstPairs.DisplayMember = "PairStr";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnAddName_Click(sender, e);
                txtName.Focus();
            }
        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            if (!txtName.Text.HasValue())
            {
                MessageBox.Show("You must enter a name.");
                txtName.Focus();
                return;
            }

            if (lstNames.Items.Contains(txtName.Text))
            {
                MessageBox.Show("That name is already on the list. Enter a different one.");
                txtName.Focus();
                return;
            }

            lstNames.Items.Add(new Person(txtName.Text));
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

                    if (lstNames.Items.Count < 3)
                        tsmiExclusions.Visible = false;
                    else
                        tsmiExclusions.Visible = true;
                        
                    cmsNamesMenu.Show(Cursor.Position);
                }
            }
        }

        private void tsmiRemove_Click(object sender, EventArgs e)
        {
            if (lstPairs.Items.Count > 0)//TODO: Need to remove them from exclusions as well
            {
                DialogResult result = MessageBox.Show("This will also clear the shuffle results. Are you sure?", "Warning", MessageBoxButtons.OKCancel);

                if (result == DialogResult.Cancel)
                    return;
            }

            lstNames.Items.Remove(lstNames.SelectedItem);
            lstNames.Items.OfType<Person>().ToList().ForEach(x => x.PairName = Person.NoPairStr);
            lstPairs.Items.Clear();
        }

        private void tsmiExclusions_MouseHover(object sender, EventArgs e)
        {
            foreach (string exclusion in ((Person)lstNames.SelectedItem).Exclusions)
                tsmiExclusions.DropDownItems.Add(exclusion);
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            FrmExclusions frm = new FrmExclusions(lstNames.Items.OfType<Person>().Select(x => x.Name).ToArray(), (Person)lstNames.SelectedItem);
            frm.ShowDialog();
        }

        private void btnClearNames_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("This will also clear any shuffle results. Are you sure?", "Warning", MessageBoxButtons.OKCancel);

            if (result == DialogResult.Cancel)
                return;

            lstNames.Items.Clear();
            lstPairs.Items.Clear();
            txtName.Focus();
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            if (lstNames.Items.Count < 3)
            {
                MessageBox.Show("Please add more people");
                return;
            }

            Random r = new Random();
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

    public class MyClass
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public static MyClass Desserialize(byte[] data)
        {
            MyClass result = new MyClass();
            using (MemoryStream m = new MemoryStream(data))
            {
                using (BinaryReader reader = new BinaryReader(m))
                {
                    result.Id = reader.ReadInt32();
                    result.Name = reader.ReadString();
                }
            }
            return result;
        }

    }
}
