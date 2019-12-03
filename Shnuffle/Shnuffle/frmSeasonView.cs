using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmSeasonView : Form
{
    int Season;

    public frmSeasonView()
    {
        InitializeComponent();
    }

    public frmSeasonView(int Se)
    {
        InitializeComponent();
        Season = Se;
        
    }
    
    private void frmSeasonView_Load(object sender, EventArgs e)
    {
        lblSeason.Text = ((clsSeason)frmMain.openShow.Seasons[Season]).Get_ShowName() + "     Season: " 
                        + ((clsSeason)frmMain.openShow.Seasons[Season]).Get_SeasNumber().ToString();
        lblNumberOfEpisodes.Text = ((clsSeason)frmMain.openShow.Seasons[Season]).Get_NumOfEpisodes().ToString();

        foreach (clsEpisode ep in ((clsSeason)frmMain.openShow.Seasons[Season]).Episodes)
        {
            if (ep.Get_EpNumber() < 10)
            {
                lstDisplay2.Items.Add("Episode " + ep.Get_EpNumber().ToString().PadLeft(2) + "     " + ep.Get_EpName());
            }
            else
            {
                lstDisplay2.Items.Add("Episode " + ep.Get_EpNumber().ToString().PadLeft(2) + "    " + ep.Get_EpName());
            }
        }
    }

    private void btnOpen2_Click(object sender, EventArgs e)
    {
        if (lstDisplay2.SelectedIndex == -1)
        {
            MessageBox.Show("Please select an episode", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }

        clsEpisode episode = ((clsEpisode)((clsSeason)frmMain.openShow.Seasons[Season]).Episodes[lstDisplay2.SelectedIndex]);
        frmEpisodeView f4 = new frmEpisodeView(Season, lstDisplay2.SelectedIndex);
        f4.ShowDialog();
    }

    private void btnAdd2_Click(object sender, EventArgs e)
    {
        frmNewEpisode f4 = new frmNewEpisode(Season);
        f4.ShowDialog();

        lstDisplay2.Items.Clear();

        foreach (clsEpisode ep in ((clsSeason)frmMain.openShow.Seasons[Season]).Episodes)
        {
            if (ep.Get_EpNumber() < 10)
            {
                lstDisplay2.Items.Add("Episode " + ep.Get_EpNumber().ToString().PadLeft(2) + "     " + ep.Get_EpName());
            }
            else
            {
                lstDisplay2.Items.Add("Episode " + ep.Get_EpNumber().ToString().PadLeft(2) + "    " + ep.Get_EpName());
            }
        }
        lblNumberOfEpisodes.Text = ((clsSeason)frmMain.openShow.Seasons[Season]).Get_NumOfEpisodes().ToString();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnRandom3_Click(object sender, EventArgs e)
    {
        if (((clsSeason)frmMain.openShow.Seasons[Season]).Get_NumOfEpisodes() == 0)
        {
            MessageBox.Show("There are no episodes listed for this show", "No Episodes");
            return;
        }

        Random r = new Random();
        int ep = r.Next(((clsSeason)frmMain.openShow.Seasons[Season]).Get_NumOfEpisodes());

        frmEpisodeView f4 = new frmEpisodeView(Season, ep);
        f4.ShowDialog();
    }
}