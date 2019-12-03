using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmMain : Form
{
    ArrayList mPeople = new ArrayList();
    public static string fileName;

    public static void Main()
    {
        frmMain main = new frmMain();
        Application.Run(main);
    }

    public frmMain()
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

        clsPerson aPerson = new clsPerson(txtName.Text);
        mPeople.Add(aPerson);
        lstList.Items.Add(txtName.Text);
        txtName.Clear();
        txtName.Focus();
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        if (lstList.SelectedIndex == -1)
        {
            MessageBox.Show("Please select a name");
            return;
        }

        mPeople.RemoveAt(lstList.SelectedIndex);

        lstList.Items.Clear();

        foreach (clsPerson p in mPeople)
        {
            lstList.Items.Add(p.name);
        }
    }

    private void btnDisplay_Click(object sender, EventArgs e)
    {
        lstList.Items.Clear();

        foreach (clsPerson p in mPeople)
        {
            lstList.Items.Add(p.name);
        }
    }

    private void btnShuffle_Click(object sender, EventArgs e)
    {
        int count = mPeople.Count;

        if (count == 1)
        {
            MessageBox.Show("Please enter more people");
            return;
        }

        int i = 0;
        int n = -1;
        int[] badNum = new int[count];
        bool flag = false;
        Random rand = new Random();

        if (((string)lstList.Items[0]).Length < 14)
        {
            foreach (clsPerson p in mPeople)
            {
                p.num = i;
                i++;
            }
        }

        Begin:
        for (i = 0; i < count; i++)
        {
            badNum[i] = -1;
        }

        foreach (clsPerson p in mPeople)
        {
            while (flag == false)
            {
                n = rand.Next(count);

                for (i = 0; i < count; i++)
                {
                    if (n == badNum[i])
                    {
                        break;
                    }
                    if (n == p.num)
                    {
                        if (p.num == mPeople.Count - 1)
                        {
                            goto Begin;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (i == count) //if the number is good
                {
                    flag = true;
                }
            }
            p.pairNum = n;
            badNum[p.num] = n;
            flag = false;
        }
        
        lstList.Items.Clear();

        foreach (clsPerson p in mPeople)
        {
            lstList.Items.Add(p.name + " will buy for " + ((clsPerson)mPeople[p.pairNum]).name);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        lstList.Items.Clear();
        mPeople.Clear();
    }

    private void btnLoad_Click(object sender, EventArgs e)
    {
        frmFile f2 = new frmFile();
        f2.ShowDialog();

        if (fileName.Equals("-1"))
        {
            return;
        }

        StreamReader SR = null;

        try
        {
            int le;
            string na;
            clsPerson aPerson;
            SR = new StreamReader(fileName);

            lstList.Items.Clear();

            while (SR.Peek() != -1)
            {
                lstList.Items.Add(SR.ReadLine());
            }

            mPeople.Clear();
            le = ((string)lstList.Items[0]).IndexOf(" will buy for");
            if (le == -1)
            {
                foreach (string s in lstList.Items)
                {
                    aPerson = new clsPerson(s);
                    mPeople.Add(aPerson);
                }
            }
            else
            {
                foreach (string s in lstList.Items)
                {
                    le = s.IndexOf(" will buy for");
                    na = s.Substring(0, le);

                    aPerson = new clsPerson(na);
                    mPeople.Add(aPerson);
                }
            }
        }
        catch (FileNotFoundException ex)
        {
            MessageBox.Show("Could not find the file");
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        SR.Close();
        fileName = "";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        frmFile f2 = new frmFile();
        f2.ShowDialog();

        StreamWriter SW = new StreamWriter(fileName);

        int i;

        for (i = 0; i < lstList.Items.Count; i++)
        {
            SW.WriteLine((string)lstList.Items[i]);
        }

        SW.Close();
        fileName = "";
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Close();
    }
}