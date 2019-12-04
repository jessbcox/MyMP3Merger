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
    public partial class FrmExclusions : Form
    {
        private Person _Person;

        public FrmExclusions(string[] names, Person person)
        {
            InitializeComponent();

            _Person = person;
            lblName.Text = _Person.Name;
            lstNames.Items.AddRange(names);
            lstNames.Items.Remove(person.Name);

            foreach (string exclusion in _Person.Exclusions)
            {
                lstNames.Items.Remove(exclusion);
                lstExclusions.Items.Add(exclusion);
            }
        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            List<string> items = lstNames.SelectedItems.OfType<string>().ToList();

            if (lstNames.Items.Count - items.Count == 0)
            {
                MessageBox.Show("There must be at least 1 person who is not excluded.");
                return;
            }

            foreach (string item in items)
            {
                lstNames.Items.Remove(item);
                lstExclusions.Items.Add(item);
                _Person.Exclusions.Add(item);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            List<string> items = lstExclusions.SelectedItems.OfType<string>().ToList();

            foreach (string item in items)
            {
                lstExclusions.Items.Remove(item);
                lstNames.Items.Add(item);
                _Person.Exclusions.Remove(item);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }
    }
}
