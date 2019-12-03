using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmShowView : Form
{
    int Season, Episode;
    bool OpenEpisode;

    public frmShowView()
    {
        InitializeComponent();
    }

    public frmShowView(int se, int ep, bool open)
    {
        Season = se;
        Episode = ep;
        OpenEpisode = open;
        InitializeComponent();
    }

    private void frmShowView_Load(object sender, EventArgs e)
    {
        lblShow.Text = frmMain.openShow.Get_ShowName();
        lblNumberOfSeasons.Text = frmMain.openShow.Get_NumOfSeasons().ToString();
        
        foreach (clsSeason s in frmMain.openShow.Seasons)
        {
            lstDisplay.Items.Add("Season " + s.Get_SeasNumber().ToString().PadRight(4) + s.Get_AirYears().PadLeft(12));
        }

        if (OpenEpisode == true)
        {
            frmEpisodeView f3 = new frmEpisodeView(Season, Episode);
            f3.ShowDialog();
        }
    }

    private void btnOpen_Click(object sender, EventArgs e)
    {
        if (lstDisplay.SelectedIndex == -1)
        {
            MessageBox.Show("Please select a season", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }

        clsSeason season = ((clsSeason)frmMain.openShow.Seasons[lstDisplay.SelectedIndex]);
        frmSeasonView f3 = new frmSeasonView(lstDisplay.SelectedIndex);
        f3.ShowDialog();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        frmNewSeason f3 = new frmNewSeason();
        f3.ShowDialog();

        lstDisplay.Items.Clear();

        foreach (clsSeason s in frmMain.openShow.Seasons)
        {
            lstDisplay.Items.Add("Season " + s.Get_SeasNumber().ToString().PadRight(4) + s.Get_AirYears().PadLeft(12));
        }
        lblNumberOfSeasons.Text = frmMain.openShow.Get_NumOfSeasons().ToString();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnRandom2_Click(object sender, EventArgs e)
    {
        bool flag = false;
        int ep, se, count = frmMain.openShow.Get_NumOfSeasons();
        if (count == 0)
        {
            MessageBox.Show("There are no episodes listed for this show", "No Episodes");
            return;
        }

        Random r = new Random();
        se = r.Next(count);

        while (flag == false)
        {
            if (((clsSeason)frmMain.openShow.Seasons[se]).Get_NumOfEpisodes() == 0)
            {
                se = r.Next(count);
            }
            else
            {
                flag = true;
            }
        }

        ep = r.Next(((clsSeason)frmMain.openShow.Seasons[se]).Get_NumOfEpisodes());

        frmEpisodeView f3 = new frmEpisodeView(se, ep);
        f3.ShowDialog();
    }

    private void frmShowView_FormClosing(object sender, FormClosingEventArgs e)
    {
        StreamWriter SW = null;
        string showName = frmMain.openShow.Get_ShowName() + ".txt";

        try
        {
            SW = new StreamWriter("Shows\\" + showName);

            SW.WriteLine(frmMain.openShow.Serialize());
            foreach (clsSeason season in frmMain.openShow.Seasons)
            {
                SW.WriteLine(season.Serialize());
                foreach (clsEpisode episode in season.Episodes)
                {
                    SW.WriteLine(episode.Serialize());
                }
            }
            SW.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save file \n" + ex.Message);
            return;
        }
    }
}