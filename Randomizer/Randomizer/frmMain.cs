using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Randomizer
{
    public partial class frmMain : Form
    {
        Random rnd = new Random();
        int[] dups = null;
        int place = 0;

        public frmMain()
        {
            InitializeComponent();
        }

        private void btnGen_Click(object sender, EventArgs e)
        {
            int max = (int)Decimal.Truncate(nudMax.Value);

            if (max < 1)
            {
                lstNum.Items.Add("No numbers left");
                lstNum.SelectedIndex = lstNum.Items.Count - 1;
                return;
            }

            lstNum.Items.Add(rnd.Next(1, max + 1).ToString());
            lstNum.SelectedIndex = lstNum.Items.Count - 1;
        }

        private void btnGenAndSub_Click(object sender, EventArgs e)
        {
            int max = (int)Decimal.Truncate(nudMax.Value);

            if (max < 1)
            {
                lstNum.Items.Add("No numbers left");
                lstNum.SelectedIndex = lstNum.Items.Count - 1;
                return;
            }

            lstNum.Items.Add(rnd.Next(1, max + 1).ToString());
            lstNum.SelectedIndex = lstNum.Items.Count - 1;
            nudMax.Value--;
        }

        private void btnGenNoDup_Click(object sender, EventArgs e)
        {
            int max = (int) Decimal.Truncate(nudMax.Value);
            bool dup = false;

            if (max < 1)
            {
                lstNum.Items.Add("No numbers left");
                lstNum.SelectedIndex = lstNum.Items.Count - 1;
                return;
            }
            
            if (dups == null)
            {
                dups = new int[max];
            }
            else if (dups.Length != max)
            {
                var confirm = MessageBox.Show("The max has changed. Generating now will reset the duplicate array", "Confirm", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.No)
                {
                    return;
                }
                else
                {
                    dups = new int[max];
                }
            }

            if (place == max)
            {
                lstNum.Items.Add("No numbers left");
                lstNum.SelectedIndex = lstNum.Items.Count - 1;
                return;
            }

            int num;

            do
            {
                dup = false;
                num = rnd.Next(1, max + 1);

                for (int i = 0; i < dups.Length; i++)
                {
                    if (dups[i] == num)
                    {
                        dup = true;
                        break;
                    }
                }
            } while (dup);

            dups[place] = num;
            place++;
            lstNum.Items.Add(num.ToString());
            lstNum.SelectedIndex = lstNum.Items.Count - 1;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("The duplicate array will be reset. Are you sure?", "Confirm Reset", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                dups = null;
                place = 0;
                lstNum.Items.Clear();
            }
        }
    }
}
