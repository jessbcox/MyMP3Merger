using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class frmMain : Form
{
    public static clsShow openShow;

    public static void Main()
    {
        frmMain main = new frmMain();
        Application.Run(main);
    }

    public frmMain()
    {
        InitializeComponent();
    }

    private void btnOpenShow_Click(object sender, EventArgs e)
    {
        int numShows;
        string showName, line;
        StreamReader SR = null;
        openShow = new clsShow();
        
        if (!validate())
        {
            return;
        }

        showName = txtShowName.Text + ".txt";

        #region Open and Read Show Profile
        try
        {
            #region New Show Profile
            if (!File.Exists("Shows\\" +showName))
            {
                StreamWriter SW = null;
                ArrayList shows = new ArrayList();

                #region Create Show Profile
                File.Create("Shows\\" + showName).Close();
                SW = new StreamWriter("Shows\\" + showName);
                SW.WriteLine("sh\t" + txtShowName.Text);
                SW.Close();
                #endregion

                #region Get Profile Info For All Shows
                SR = new StreamReader("Shows\\Info\\ShowProfiles.txt");
                numShows = int.Parse(SR.ReadLine()) + 1;
                while (SR.Peek() != -1)
                {
                    shows.Add(SR.ReadLine());
                }
                SR.Close();
                shows.Add(txtShowName.Text);
                sortAlphabetical(shows);
                #endregion

                #region Write new Profile Info
                SW = new StreamWriter("Shows\\Info\\ShowProfiles.txt");
                SW.WriteLine(numShows.ToString());
                foreach (string s in shows)
                {
                    SW.WriteLine(s);
                }
                SW.Close();
                #endregion
            }
            #endregion

            int seasNum = -1;
            clsSeason season;
            clsEpisode episode;
            SR = new StreamReader("Shows\\" + showName);

            #region Read Show Profile
            while (SR.Peek() != -1)
            {
                line = SR.ReadLine();

                if (line.Substring(0, 2).Equals("sh"))
                {
                    if (openShow.Deserialize(line) == false)
                    {
                        break;
                    }
                }
                if (line.Substring(0, 2).Equals("se"))
                {
                    season = new clsSeason();

                    if(season.Deserialize(line) == false)
                    {
                        break;
                    }
                    openShow.Seasons.Add(season);
                    seasNum++;
                }
                if (line.Substring(0, 2).Equals("ep"))
                {
                    episode = new clsEpisode();

                    if (episode.Deserialize(line) == false)
                    {
                        break;
                    }
                    ((clsSeason)openShow.Seasons[seasNum]).Episodes.Add(episode);
                }
            }
            #endregion

            SR.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not open file \n" + ex.Message);
            return;
        }
        #endregion

        frmShowView f2 = new frmShowView();
        f2.ShowDialog();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnRandom_Click(object sender, EventArgs e)
    {
        string line;
        int num, showIndex = 0, sh = 0, se = 0, ep = 0;
        bool showFlag = false, seasonFlag = false;
        ArrayList shows = new ArrayList();
        ArrayList showProfiles = new ArrayList();
        clsShow newShow;
        clsSeason newSeason;
        clsEpisode newEpisode;
        StreamReader SR = null;
        Random r = new Random();

        #region Read Show Profiles
        try
        {
            SR = new StreamReader("Shows\\Info\\ShowProfiles.txt");
            num = int.Parse(SR.ReadLine());
            while (SR.Peek() != -1)
            {
                shows.Add(SR.ReadLine());
            }
            SR.Close();

            foreach (string s in shows)
            {
                int seasonIndex = -1;
                newShow = new clsShow();
                SR = new StreamReader("Shows\\" + s + ".txt");
                line = SR.ReadLine();
                newShow.Deserialize(line);
                showProfiles.Add(newShow);

                while (SR.Peek() != -1)
                {
                    line = SR.ReadLine();

                    if (line.Substring(0, 2).Equals("se"))
                    {
                        newSeason = new clsSeason();
                        if (newSeason.Deserialize(line) == false)
                        {
                            break;
                        }
                        ((clsShow)showProfiles[showIndex]).Seasons.Add(newSeason);
                        seasonIndex++;
                    }
                    if (line.Substring(0, 2).Equals("ep"))
                    {
                        newEpisode = new clsEpisode();
                        if (newEpisode.Deserialize(line) == false)
                        {
                            break;
                        }
                        ((clsSeason)((clsShow)showProfiles[showIndex]).Seasons[seasonIndex]).Episodes.Add(newEpisode);
                    }
                }
                showIndex++;
                SR.Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error");
            return;
        }
        #endregion

        while (showFlag == false)
        {
            sh = r.Next(shows.Count);
            if (((clsShow)showProfiles[sh]).Get_NumOfSeasons() == 0)
            {
                continue;
            }
            else if (((clsShow)showProfiles[sh]).Get_NumOfEpisodes() == 0)
            {
                continue;
            }
            else
            {
                while (seasonFlag == false)
                {
                    se = r.Next(((clsShow)showProfiles[sh]).Get_NumOfSeasons());
                    if (((clsSeason)((clsShow)showProfiles[sh]).Seasons[se]).Get_NumOfEpisodes() == 0)
                    {
                        continue;
                    }
                    else
                    {
                        ep = r.Next(((clsSeason)((clsShow)showProfiles[sh]).Seasons[se]).Get_NumOfEpisodes());
                        seasonFlag = true;
                        showFlag = true;
                    }
                }
            }
        }
        openShow = ((clsShow)showProfiles[sh]);
        frmShowView f2 = new frmShowView(se, ep, true);
        f2.ShowDialog();
    }

    private void btnDisplayShows_Click(object sender, EventArgs e)
    {

    }

    private bool validate()
    {
        if (txtShowName.Text == "")
        {
            MessageBox.Show("Please enter a show name", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtShowName.Focus();
            return false;
        }
        return true;
    }

    private void sortAlphabetical(ArrayList shows)
    {
        string temp;
        int i, k, l;

        for (i = 0; i < shows.Count; i++)
        {
            for (k = 0; k < shows.Count - 1; k++)
            {
                l = ((string)shows[k]).CompareTo(((string)shows[k + 1]));
                if (l > 0)
                {
                    temp = (string)shows[k];
                    shows[k] = shows[k + 1];
                    shows[k + 1] = temp;
                    //swap(ref ((string)list[k]), ref ((string)list[k + 1]));
                }
            } //end of for k loop
        } //end of for i loop
    }
}