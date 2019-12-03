using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmNewSeason : Form
{
    public frmNewSeason()
    {
        InitializeComponent();
    }

    private void btnAdd4_Click(object sender, EventArgs e)
    {
        int numSeas = frmMain.openShow.Get_NumOfSeasons();
        string show = frmMain.openShow.Get_ShowName();

        if (txtYears.Text == "")
        {
            MessageBox.Show("Please enter the years in which the season aired", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtYears.Focus();
            return;
        }

        clsSeason season = new clsSeason(numSeas + 1, show, txtYears.Text);
        frmMain.openShow.Seasons.Add(season);

        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }

}