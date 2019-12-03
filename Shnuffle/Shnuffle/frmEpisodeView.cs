using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmEpisodeView : Form
{
    int Season, Episode;

    public frmEpisodeView()
    {
        InitializeComponent();
    }

    public frmEpisodeView(int se, int ep)
    {
        InitializeComponent();
        Season = se;
        Episode = ep;
    }

    private void frmEpisodeView_Load(object sender, EventArgs e)
    {
        lblEpisodeShow.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_ShowName();
        lblEpisodeSeason.Text = "Season: " + (Season + 1).ToString() + "     Episode: " + (Episode + 1).ToString();
        lblEpName.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_EpName();
        lblAirDate.Text =  ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_AirDate().ToShortDateString();
        rtfSynopsis.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_Synopsis();

        foreach (string s in ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Characters)
        {
            lstDisplay3.Items.Add(s);
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        string name = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_EpName();
        string syn = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_Synopsis();
        DateTime date = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_AirDate();

        frmUpdateEpisode f5 = new frmUpdateEpisode(Season, Episode);
        f5.ShowDialog();

        lblEpName.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_EpName();
        lblAirDate.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_AirDate().ToShortDateString();
        rtfSynopsis.Text = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Get_Synopsis();
    }

    private void btnAdd3_Click(object sender, EventArgs e)
    {
        frmNewCharacter f5 = new frmNewCharacter(Season, Episode);
        f5.ShowDialog();

        lstDisplay3.Items.Clear();

        foreach (string s in ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Characters)
        {
            lstDisplay3.Items.Add(s);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        int index = lstDisplay3.SelectedIndex;

        if (index == -1)
        {
            MessageBox.Show("Please select a character", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }

        ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Characters.RemoveAt(index);

        lstDisplay3.Items.Clear();

        foreach (string s in ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[Episode]).Characters)
        {
            lstDisplay3.Items.Add(s);
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}