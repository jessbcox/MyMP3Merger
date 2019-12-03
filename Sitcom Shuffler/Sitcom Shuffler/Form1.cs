using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sitcom_Shuffler
{
    public partial class Form1 : Form
    {
        int last1 = -1;
        int last2 = -1;
        int brokenCount = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            bool good = false;
            brokenCount = 0;

            int BBT = int.Parse(txtBBT.Text);
            int HIMYM = int.Parse(txtHIMYM.Text);
            int Scrubs = int.Parse(txtScrubs.Text);
            int T7S = int.Parse(txtT7S.Text);

            int total = BBT + HIMYM + Scrubs + T7S;
            int num = -1;
            int show = -1;

            //lblExtra1.Text = "Total: " + total;

            while (!good)
            {
                good = true;        //Bad coding, I know. This was a quick fix

                if (brokenCount > 99)
                {
                    lstList.Items.Add("List Needs to be Reset");
                    return;
                }

                num = rand.Next(total);

                if (BBT > 0 && num >= 0 && num < BBT)
                {
                    show = 1;
                }
                else if (HIMYM > 0 && num >= BBT && num < (BBT + HIMYM))
                {
                    show = 2;
                }
                else if (Scrubs > 0 && num >= (BBT + HIMYM) && num < (BBT + HIMYM + Scrubs))
                {
                    show = 3;
                }
                else if (T7S > 0)
                {
                    show = 4;
                }
                else if (BBT == 0 && HIMYM == 0 && Scrubs == 0 && T7S == 0)
                {
                    lstList.Items.Add("No More Episodes");
                    break;
                }
                else
                {
                    continue;
                }

                if (!isValid(show))
                {
                    good = false;
                    brokenCount++;
                }
            }

            switch (show)
            {
                case 1:
                    lstList.Items.Add("The Big Bang Theory");
                txtBBT.Text = (BBT - 1).ToString();
                    break;
                case 2:
                    lstList.Items.Add("How I Met Your Mother");
                txtHIMYM.Text = (HIMYM - 1).ToString();
                    break;
                case 3:
                    lstList.Items.Add("Scrubs");
                txtScrubs.Text = (Scrubs - 1).ToString();
                    break;
                case 4:
                    lstList.Items.Add("That '70s Show");
                txtT7S.Text = (T7S - 1).ToString();
                    break;
                default:
                    break;
            }

            last2 = last1;
            last1 = show;

            //lblExtra2.Text = "Items: " + lstList.Items.Count;
            //lstList.Items.Add("The Big Bang Theory: 0-" + (BBT - 1));
            //lstList.Items.Add("How I Met Your Mother: " + BBT + "-" + (BBT + HIMYM - 1));
            //lstList.Items.Add("Scrubs: " + (BBT + HIMYM) + "-" + (BBT + HIMYM + Scrubs - 1));
            //lstList.Items.Add("That '70s Show: " + (BBT + HIMYM + Scrubs) + "-" + (total - 1));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtBBT.Clear();
            txtHIMYM.Clear();
            txtScrubs.Clear();
            txtT7S.Clear();
            lstList.Items.Clear();
        }

        public bool isValid(int num)
        {
            if (num == last1 && num == last2)
            {
                return false;
            }

            return true;
        }
    }
}
