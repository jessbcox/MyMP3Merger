using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WMPLib;

namespace MyTV
{
    public partial class MyTVPlayer : Form
    {//todo: figure out how to make the "next" button work and what to do about the previous button
        public string TvShowFilePath = ConfigurationManager.AppSettings["TvShowFilePath"];
        public bool Pause = false;
        public Session Session;
        public bool FullScreen;

        public MyTVPlayer(Session session)
        {
            FullScreen = false;
            InitializeComponent();
            Session = session;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PlayNext();
        }

        private void PlayFile(String url, double position = 0)
        {
            WMP1.URL = url;
            WMP1.Ctlcontrols.currentPosition = position;
            WMP1.Ctlcontrols.play();
        }

        private void WMP1_ClickEvent(object sender, AxWMPLib._WMPOCXEvents_ClickEvent e)
        {
            if (Pause)
            { 
                WMP1.Ctlcontrols.play();
                Pause = false;
            }
            else
            {
                WMP1.Ctlcontrols.pause();
                Pause = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (WMP1.playState == WMPPlayState.wmppsStopped)
            {
                UpdateCurrent();
                PlayNext();
            }
        }

        public void PlayNext()
        {
            Show show = Session.Shows.First(x => x.PlayOrder == Session.CurrentPosition);
            Season season = show.SeasonList.Single(x => x.SeasonNum == show.CurrentPosition.Season);
            
            string playUrl = Path.Combine(TvShowFilePath, show.DirectoryName, season.DirectoryName, show.CurrentPosition.Name);
            PlayFile(playUrl, show.CurrentPosition.Position);
        }

        public void UpdateCurrent()
        {
            Show show = Session.Shows.FirstOrDefault(x => x.PlayOrder == Session.CurrentPosition);
            show.CurrentPosition = GetNextEpisode(show);

            if (Session.Type == SessionType.Random)
                show.PlayOrder = 0;

            if (show.CurrentPosition == null)
            {
                #region Replace Finished Show

                show.CurrentPosition = show.GetFirstEpisode();

                if (Session.MaxShows < Session.Shows.Length)
                {
                    if (Session.Shows.All(x => x.Skip))
                        foreach (Show watchedShow in Session.Shows.Where(x => x.PlayOrder == -1))
                            watchedShow.Skip = false;
                    
                    int numNotToSkip = Session.Shows.Count(x => !x.Skip);
                    Show newShow;

                    if (numNotToSkip != 0)
                    {
                        if (numNotToSkip == 1)
                            newShow = Session.Shows.Single(x => !x.Skip);
                        else
                        {
                            Random r = new Random();
                            int i = r.Next(numNotToSkip);
                            newShow = Session.Shows.Where(x => !x.Skip).ToList()[i];
                        }

                        newShow.PlayOrder = show.PlayOrder;
                        newShow.Skip = true;

                        show.PlayOrder = -1;
                    }
                }

                #endregion End - Replace Finished Show
            }

            int max = Session.MaxShows > 0 ? Session.MaxShows : Session.Shows.Length;

            if (Session.Type == SessionType.Repeating)
            { 
                if (Session.CurrentPosition < max)
                    Session.CurrentPosition++;
                else
                    Session.CurrentPosition = 1;
            }
            else
            {
                Random r = new Random();
                int num = r.Next(max);
                Session.Shows.Where(x => x.PlayOrder == 0).ToList()[num].PlayOrder = 1;
            }
        }

        public Episode GetNextEpisode(Show show)
        {
            Episode current = show.CurrentPosition;
            Episode episode = new Episode();

            if (current.EpisodeIndex < show.SeasonList[current.Season - 1].Episodes.Length - 1)
            {
                episode.Season = current.Season;
                episode.EpisodeIndex = current.EpisodeIndex + 1;
            }
            else
            {
                if (current.Season + 1 > show.SeasonList.Length)
                    return null;

                episode.Season = current.Season + 1;
                episode.EpisodeIndex = 0;
            }

            episode.Name = show.SeasonList[episode.Season - 1].Episodes[episode.EpisodeIndex].Name;
            episode.Position = 0;

            return episode;
        }
        
        private void MyTVPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            Show show = Session.Shows.FirstOrDefault(x => x.PlayOrder == Session.CurrentPosition);
            show.CurrentPosition.Position = WMP1.Ctlcontrols.currentPosition;
            Session.Save();
        }

        private void WMP1_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            WMPPlayState newState = (WMPPlayState) e.newState;

            if (newState == WMPPlayState.wmppsPlaying)
            {
                WMP1.fullScreen = FullScreen;
            }

            if (newState == WMPPlayState.wmppsPaused)
            {
                FullScreen = WMP1.fullScreen;
            }
        }
    }
}
