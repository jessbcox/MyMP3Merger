using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            ofdLoad.InitialDirectory = "";
            ofdLoad.ShowHelp = true;
            ofdLoad.Filter = "xmas files (*.xmas)|*.xmas";
            ofdLoad.FilterIndex = 1;
            DialogResult result = ofdLoad.ShowDialog();

            if (result != DialogResult.OK)
                return;

            byte[] bytes = File.ReadAllBytes(ofdLoad.FileName);
            List<Person> list = new List<Person>();

            using (MemoryStream ms = new MemoryStream(bytes))
            using (BinaryReader br = new BinaryReader(ms))
            {
                while (br.PeekChar() > -1)
                {
                    List<string> fields = new List<string>();
                    string field = "";

                    while ((field = br.ReadString()) != Person.EndOfPersonStr)
                        fields.Add(field);

                    list.Add(new Person(fields));
                }
            }

            lstNames.Items.AddRange(list.ToArray());

            if (list.Any(x => x.PairName.HasValue()))
                lstPairs.Items.AddRange(list.ToArray());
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
            if (lstPairs.Items.Count > 0)
            {
                DialogResult result = MessageBox.Show("This will also clear the shuffle results. Are you sure?", "Warning", MessageBoxButtons.OKCancel);

                if (result == DialogResult.Cancel)
                    return;
            }

            Person p = (Person) lstNames.SelectedItem;
            List<Person> exclusions = lstNames.Items.OfType<Person>().Where(x => x.Exclusions.Contains(p.Name)).ToList();

            if (exclusions.Any())
            {
                DialogResult result = MessageBox.Show($"This will also remove them from any Exclusion lists.\nThey are currently excluded by {exclusions.Select(x => x.Name).Aggregate((c, n) => $"{c}, {n}")}\nAre you sure?", "Warning", MessageBoxButtons.OKCancel);

                if (result == DialogResult.Cancel)
                    return;

                foreach (Person exclusion in exclusions)
                    exclusion.Exclusions.Remove(p.Name);
            }
                
            lstNames.Items.Remove(lstNames.SelectedItem);
            lstNames.Items.OfType<Person>().ToList().ForEach(x => x.PairName = Person.NoPairStr);
            lstPairs.Items.Clear();
        }

        private void tsmiExclusions_MouseHover(object sender, EventArgs e)
        {
            for (int i = tsmiExclusions.DropDownItems.Count - 1; i > 1; i--)
                tsmiExclusions.DropDownItems.RemoveAt(i);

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
            bool good = false;

            do
            {
                List<string> available = lstNames.Items.OfType<Person>().Select(x => x.Name).ToList();
                Dictionary<string, string> taken = new Dictionary<string, string>();

                foreach (Person person in lstNames.Items)
                {
                    List<string> possibilities = new List<string>();
                    possibilities.AddRange(available);
                    possibilities.Remove(person.Name);
                    person.Exclusions.ForEach(x => possibilities.Remove(x));

                    if (taken.ContainsKey(person.Name))
                        possibilities.Remove(taken[person.Name]);

                    if (possibilities.Count == 0)
                        break;

                    int rand = r.Next(0, possibilities.Count);
                    person.PairName = possibilities[rand];
                    available.Remove(person.PairName);

                    taken.Add(person.PairName, person.Name);
                }

                if (available.Count == 0)
                    good = true;
            } while (!good);

            lstPairs.Items.Clear();
            lstPairs.Items.AddRange(lstNames.Items);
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

        private void btnSave_Click(object sender, EventArgs e)
        {

            sfdSave.DefaultExt = ".xms";
            sfdSave.Filter = "Christmas List files (*.xms)|*.xms";
            DialogResult result = sfdSave.ShowDialog();

            if (result == DialogResult.Cancel)
                return;

            List<Person> list = lstNames.Items.OfType<Person>().ToList();
            List<byte> bytes = new List<byte>();

            foreach (Person person in list)
                bytes.AddRange(person.Serialize());

            File.WriteAllBytes(sfdSave.FileName, bytes.ToArray());

            MessageBox.Show("Done!", "Success!", MessageBoxButtons.OK);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string text = lstNames.Items.OfType<Person>().Select(x => x.PairStr).Aggregate((c, n) => $"{c}{Environment.NewLine}{n}");
            FrmDisplay frm = new FrmDisplay(text);
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
