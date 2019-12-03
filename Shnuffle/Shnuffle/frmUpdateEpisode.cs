using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmUpdateEpisode : Form
{
    int Season, Episode;

    public frmUpdateEpisode(int se, int ep)
    {
        InitializeComponent();
        Season = se;
        Episode = ep;
    }

    private void frmUpdateEpisode_Load(object sender, EventArgs e)
    {
        txtName2.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_EpName();
        rtfSyn2.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_Synopsis();
        txtAir.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_AirDate().ToShortDateString();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {

        if (!validate())
        {
            return;
        }
        DateTime date = DateTime.Parse(txtAir.Text);

        ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Set_EpName(txtName2.Text);
        ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Set_Synopsis(rtfSyn2.Text);
        ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Set_AirDate(date);

        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }

    private bool validate()
    {
        DateTime date;

        if (txtName2.Text == "")
        {
            MessageBox.Show("Please enter the episode name", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtName2.Focus();
            return false;
        }
        if (txtAir.Text == "")
        {
            MessageBox.Show("Please enter the air date of the episode in MM/DD/YYYY format", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtAir.Focus();
            return false;
        }
        if (DateTime.TryParse(txtAir.Text, out date) == false)
        {
            MessageBox.Show("Please enter the air date of the episode in MM/DD/YYYY format", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtAir.Focus();
            return false;
        }
        if (rtfSyn2.Text == "")
        {
            MessageBox.Show("Please enter the episode synopsis", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            rtfSyn2.Focus();
            return false;
        }
        return true;
    }
}