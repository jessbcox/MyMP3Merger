using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Christmas_mkV
{
    public partial class Form1 : Form
    {
        //public List<ClsPerson> mPeople = new List<ClsPerson> { new ClsPerson("Steve", 0), new ClsPerson("Janet", 1), new ClsPerson("Adam", 2) };
        //public List<ClsPerson> mPeople = {new ClsPerson("Steve"), new ClsPerson("Janet"), new ClsPerson("Adam"), new ClsPerson("Chrissy"), new ClsPerson("Jessica")};
        public List<ClsPerson> mPeople = new List<ClsPerson>();

        public Form1()
        {
            InitializeComponent();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter a name");
                txtName.Focus();
                return;
            }
            
            lstList.Items.Add(mPeople.AddPerson(new ClsPerson(txtName.Text)));
            txtName.Clear();
            txtName.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstList.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a name.");
                return;
            }

            ClsPerson selectedPerson = mPeople.GetPersonByID(lstList.SelectedIndex);
            ClsPerson upperPair = mPeople.SingleOrDefault(p => p.PairID == selectedPerson.ID);

            if (upperPair != null)
            {
                if (selectedPerson.PairID != -1)
                {
                    if (upperPair.ID == selectedPerson.PairID)
                    {
                        MessageBox.Show("This will result in a person having their own name.");
                        return;
                    }

                    upperPair.PairID = selectedPerson.PairID;
                }
                else
                    upperPair.PairID = -1;
            }
            
            mPeople.RemovePerson(selectedPerson);
            
            Display();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            Display();
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            List<ClsPerson> pairs;
            int i = 0;
            int n = -1;
            int r = -1;
            bool good = false;
            Random rand = new Random();

            if (mPeople.Count < 3)
            {
                MessageBox.Show("Please enter more people");
                return;
            }

            do
            {
                pairs = mPeople.Copy();

                foreach (ClsPerson person in mPeople)
                {
                    do
                    {
                        if (pairs.Count == 1 && pairs[0].ID == person.ID)   //If there is only one person left and they will get themselves then start over from the beginning
                        {
                            n = -1;
                            good = false;
                            break;
                        }

                        if (pairs.Count == 1 && mPeople[pairs[0].ID].PairID == person.ID)   //If there is only one person left and the person they will get has them then start over from the beginning
                        {
                            n = -1;
                            good = false;
                            break;   
                        }
                        
                        r = rand.Next(pairs.Count);   //Generate the random number
                        n = pairs[r].ID;
                    } while (n == person.ID || HaveEachOther(person.ID, n));   //Make sure the person doesn't get themselves or the person that has them

                    if (n > -1)
                    {
                        person.PairID = n;      //Set the person's pair id
                        pairs.Remove(pairs.GetPersonByID(n));     //Remove the pair as an option

                        if (pairs.Count == 0)   //If there is no one left the list is good
                            good = true;
                    }
                }
            } while (!good);

            Display();
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            int index = lstList.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Please select a person");
                return;
            }

            if (mPeople.Count < 3)
            {
                MessageBox.Show("Please enter more people");
                return;
            }

            ClsPerson person = mPeople[index];
            ClsPerson pair = mPeople.GetPersonByID(person.PairID);
            ClsPerson oldPair;
            List<ClsPerson> list = mPeople.Copy();

            using (Form2 form2 = new Form2())
            {
                list.Remove(person);
                list.Remove(pair);
                
                form2.Name = person.Name;
                form2.List = list;

                form2.ShowDialog();

                if (form2.ID == -1)
                {
                    Display();
                    return;
                }

                oldPair = mPeople.GetPersonByPairID(form2.ID);   //Check if someone already has them
                pair = mPeople.GetPersonByID(form2.ID);   //Switch their pair
            }

            if (oldPair != null)
            {
                if (oldPair.ID == person.PairID)
                    oldPair.PairID = -1;
                else
                    oldPair.PairID = person.PairID;
            }

            person.PairID = pair.ID;

            Display();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstList.Items.Clear();
            mPeople.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.OpenFile()))
                {
                    writer.Write(mPeople.Aggregate(string.Empty, (c, n) => c + n.Serialize() + Environment.NewLine));

                    writer.WriteLine("---");

                    writer.Write(mPeople.Aggregate(string.Empty, (c, n) => n.PairID != -1
                        ? $"{c}{n.Name} will buy for {mPeople[n.PairID].Name}{Environment.NewLine}"
                        : $"{c}{n.Name} has not been paired{Environment.NewLine}"));
                    
                    writer.Flush();
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "TXT files|*.txt";
            openFileDialog.InitialDirectory = @"C:\";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog.FileName;
                string[] filelines = File.ReadAllLines(filename);

                mPeople.Clear();

                foreach (string line in filelines)
                {
                    if (line == "---")
                        break;

                    ClsPerson newPerson = new ClsPerson();
                    newPerson.Deserialize(line);
                    mPeople.Add(newPerson);
                }
            }

            Display();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Display()
        {
            lstList.Items.Clear();

            foreach (ClsPerson p in mPeople)
            {
                if (p.PairID != -1)
                    lstList.Items.Add(p.Name + " will buy for " + (mPeople[p.PairID]).Name);
                else
                    lstList.Items.Add(p.Name);
            }
        }

        private bool HaveEachOther(int id1, int id2)
        {
            ClsPerson person1 = mPeople.Single(p => p.ID == id1);
            ClsPerson person2 = mPeople.Single(p => p.ID == id2);

            return person1.PairID == person2.ID && person2.PairID == person1.ID;
        }
    }
}
