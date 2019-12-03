using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Christmas_mkV
{
    public partial class Form2 : Form
    {
        public List<ClsPerson> List { get; set; }
        public string Name { get; set; }
        public int ID { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblName.Text = Name;

            foreach (ClsPerson p in List)
            {
                lstList.Items.Add(p.Name);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (lstList.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a person");
                return;
            }

            ID = List[lstList.SelectedIndex].ID;
            Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            ID = -1;
            Close();
        }
    }
}
