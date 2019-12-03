using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmNewEpisode : Form
{
    int SeasonNumber;

    public frmNewEpisode(int seasNum)
    {
        InitializeComponent();
        SeasonNumber = seasNum;

        
    }

    private void btnAdd5_Click(object sender, EventArgs e)
    {

        int epNum = ((clsSeason)frmMain.openShow.Seasons[SeasonNumber]).Episodes.Count + 1;
        string show = frmMain.openShow.Get_ShowName();

        if (!validate())
        {
            return;
        }

        DateTime date = DateTime.Parse(txtDate.Text);

        clsEpisode episode = new clsEpisode(SeasonNumber + 1, epNum, txtName.Text, rtfSyn.Text, show, date);
        ((clsSeason)frmMain.openShow.Seasons[SeasonNumber]).Episodes.Add(episode);

        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }

    private bool validate()
    {
        DateTime date;

        if (txtName.Text == "")
        {
            MessageBox.Show("Please enter the episode name", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtName.Focus();
            return false;
        }
        if (txtDate.Text == "")
        {
            MessageBox.Show("Please enter the air date of the episode in MM/DD/YYYY format", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtDate.Focus();
            return false;
        }
        if (DateTime.TryParse(txtDate.Text, out date) == false)
        {
            MessageBox.Show("Please enter the air date of the episode in MM/DD/YYYY format", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtDate.Focus();
            return false;
        }
        if (rtfSyn.Text == "")
        {
            MessageBox.Show("Please enter the episode synopsis", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            rtfSyn.Focus();
            return false;
        }
        return true;
    }

    private void frmNewEpisode_Load(object sender, EventArgs e)
    {
        rtfSyn.Text = "None";
        txtName.Focus();
    }
}