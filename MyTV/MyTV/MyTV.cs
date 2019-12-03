using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MyTV
{
    public partial class MyTV : Form
    {
        public List<Show> Library;
        public string TvShowFilePath = ConfigurationManager.AppSettings["TvShowFilePath"];
        public string SessionDirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sessions");
        List<Session> Sessions = new List<Session>();

        public MyTV()
        {
            Library = new List<Show>();
            InitializeComponent();

            if (!Directory.Exists(SessionDirectoryPath))
                Directory.CreateDirectory(SessionDirectoryPath);
        }

        private void MyTV_Load(object sender, EventArgs e)
        {
            LoadLibrary();
            pnlCreate.Hide();

            chkLstShows.CheckOnClick = true;
            foreach (Show show in Library)
            {
                chkLstShows.Items.Add(show.Name);
            }
        }

        #region Main Panel

        private void btnCreate_Click(object sender, EventArgs e)
        {
            pnlCreate.Show();
            ClearCreatePanel();
            pnlMain.Hide();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            pnlLoad.Show();
            ClearLoadPanel();
            pnlMain.Hide();
            DisplaySessions();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            pnlLoad.Hide();
            pnlCreate.Hide();
            pnlMain.Show();
        }

        public void LoadLibrary()
        {
            string[] showList = Directory.GetDirectories(TvShowFilePath);
            int index = 0;

            foreach (string showDir in showList)
            {
                Show show  = new Show();

                string name = showDir.Replace(TvShowFilePath, "");
                show.DirectoryName = name;
                string showType = name.Substring(0, 2);
                name = name.Substring(3);

                if ((name.IndexOf(", The") == (name.Length - 5)) && name.Length > 6)
                    name = "The " + name.Substring(0, name.Length - 5);

                show.Name = name;

                switch (showType.Trim())
                {
                    case "00":
                        show.Type = ShowType.Sitcom;
                        break;
                    case "01":
                        show.Type = ShowType.Hour;
                        break;
                    case "02":
                        show.Type = ShowType.Full_Hour;
                        break;
                    case "03":
                        show.Type = ShowType.Mini_Series;
                        break;
                    case "04":
                        show.Type = ShowType.Special;
                        break;
                }

                List<Season> seasons = new List<Season>();
                string[] seasonList = Directory.GetDirectories(showDir);

                if (seasonList.Any())
                    foreach (string seasonDir in seasonList)
                    {
                        Season season = new Season();
                        string numStr = seasonDir.Replace(showDir, "");
                        season.DirectoryName = numStr.Replace(@"\", "");
                        int num;

                        if (numStr.IndexOf(" - ") != -1)
                            numStr = numStr.Substring(0, numStr.IndexOf(" - "));

                        if (int.TryParse(numStr.Substring(numStr.LastIndexOf(" ") + 1), out num))
                            season.SeasonNum = num;
                        else
                            continue;

                        season.Episodes = GetEpisodes(seasonDir);

                        seasons.Add(season);
                    }
                else
                {
                    Season season = new Season();

                    season.DirectoryName = string.Empty;
                    season.SeasonNum = 1;
                    season.Episodes = GetEpisodes(showDir);

                    seasons.Add(season);
                }

                show.SeasonList = seasons.OrderBy(x => x.SeasonNum).ToArray();
                show.Index = index;

                Library.Add(show);
                index++;
            }
        }

        public Episode[] GetEpisodes(string seasonDir)
        {
            List<Episode> episodes = new List<Episode>();
            string[] episodeList = Directory.GetFiles(seasonDir);
            int index = 0;

            foreach (string ep in episodeList)
            {
                Episode episode = new Episode();
                episode.EpisodeIndex = index;
                episode.Name = ep.Replace(seasonDir, "").Substring(1);
                episodes.Add(episode);

                index++;
            }

            return episodes.ToArray();
        }

        #endregion End - Main Panel

        #region Create Panel

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            Session session = Save();
            Play(session);
        }

        #region Select Type Button Clicks

        private void btnSitcom_Click(object sender, EventArgs e)
        {
            CheckUncheckType(ShowType.Sitcom);
        }

        private void btnHour_Click(object sender, EventArgs e)
        {
            CheckUncheckType(ShowType.Hour);
        }

        private void btnFullHour_Click(object sender, EventArgs e)
        {
            CheckUncheckType(ShowType.Full_Hour);
        }

        private void btnMiniSeries_Click(object sender, EventArgs e)
        {
            CheckUncheckType(ShowType.Mini_Series);
        }

        private void btnSpecial_Click(object sender, EventArgs e)
        {
            CheckUncheckType(ShowType.Special);
        }

        #endregion End - Select Type Button Clicks

        #region Saved Label

        public void SavedLabel(bool show)
        {
            if (show)
                lblSaved.Show();
            else
                lblSaved.Hide();
        }

        private void HideSaveLabel(object sender, EventArgs e)
        {
            SavedLabel(false);
        }

        private void HideSaveLabel(object sender, ItemCheckEventArgs e)
        {
            SavedLabel(false);
        }

        #endregion End - Saved Label

        public bool AllAreChecked(ShowType type)
        {
            foreach (Show show in Library.Where(x => x.Type == type))
            {
                if (chkLstShows.CheckedItems.Contains(show.Name))
                    continue;

                return false;
            }

            return true;
        }

        private void CheckUncheckType(ShowType type)
        {
            if (AllAreChecked(type))
            {
                foreach (Show show in Library.Where(x => x.Type == type))
                    chkLstShows.SetItemChecked(show.Index, false);
            }
            else
            {
                foreach (Show show in Library.Where(x => x.Type == type))
                    chkLstShows.SetItemChecked(show.Index, true);
            }
        }

        public Session Save()
        {
            string SessionFilePath = Path.Combine(SessionDirectoryPath, txtName.Text + ".xml");

            if (File.Exists(SessionFilePath))
            {
                DialogResult dialogResult = MessageBox.Show("A session already exists with that name. Do you want to overwrite it?", "Session already exists", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.No)
                    return null;
            }
            
            Session session = new Session();
            List<Show> shows = (from string item in chkLstShows.CheckedItems
                                select Library.Single(x => x.Name == item)).ToList();
            
            session.CurrentPosition = 1;
            session.Shows = shows.ToArray();
            session.Type = GetSessionType();
            session.MaxShows = int.Parse(string.IsNullOrWhiteSpace(txtMax.Text) ? "0" : txtMax.Text);
            session.FilePath = SessionFilePath;

            GeneratePlayOrder(ref session);
            GenerateCurrentPosition(ref session);

            session.Save();
            SavedLabel(true);

            return session;
        }

        public void GeneratePlayOrder(ref Session session)
        {
            List<int> order = new List<int>();
            Random r = new Random();
            int maxShows = session.MaxShows;
            int num;

            do
            {
                num = r.Next(session.Shows.Length);
                if (!order.Contains(num + 1))
                    order.Add(num + 1);
            } while (order.Count < session.Shows.Length);

            num = 0;
            foreach (Show show in session.Shows)
            {
                if (maxShows == 0 || order[num] <= maxShows)
                {
                    if (session.Type == SessionType.Repeating)
                        show.PlayOrder = order[num];
                    else if (order[num] == 1)
                        show.PlayOrder = 1;
                    else
                        show.PlayOrder = 0;

                    show.Skip = true;
                }
                else
                {
                    show.PlayOrder = -1;
                    show.Skip = false;
                }

                num++;
            }
        }

        public void GenerateCurrentPosition(ref Session session)
        {
            if (chkRandom.Checked)
                foreach (Show show in session.Shows)
                {
                    Random r = new Random();

                    Episode current = new Episode();
                    int seasonNum = r.Next(show.SeasonList.Count());
                    current.Season = seasonNum + 1;
                    int episodeNum = r.Next(show.SeasonList[seasonNum].Episodes.Count());
                    current.EpisodeIndex = episodeNum;
                    current.Name = show.SeasonList[seasonNum].Episodes[episodeNum].Name;
                    current.Position = 0;

                    show.CurrentPosition = current;
                }
            else
                foreach (Show show in session.Shows)
                    show.CurrentPosition = show.GetFirstEpisode();
        }

        public SessionType GetSessionType()
        {
            RadioButton checkedButton = grpPlayOrder.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);

            if (checkedButton.Name.Contains("Random"))
                return SessionType.Random;

            return SessionType.Repeating;
        }

        public void ClearCreatePanel()
        {
            SavedLabel(false);
            txtMax.Clear();
            txtName.Clear();
            radRandom.Checked = true;
            chkRandom.Checked = false;

            foreach (int i in chkLstShows.CheckedIndices)
                chkLstShows.SetItemCheckState(i, CheckState.Unchecked);
        }

        #endregion End - Create Panel

        #region Load Panel

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            Session session = Sessions[lstSessions.SelectedIndex];
            Play(session);
        }

        public void DisplaySessions()
        {
            FileInfo[] sessionsFiles = new DirectoryInfo(SessionDirectoryPath).GetFiles();
            XmlSerializer serializer = new XmlSerializer(typeof(Session));
            Session session;

            foreach (FileInfo sessionFile in sessionsFiles)
            {
                lstSessions.Items.Add(sessionFile.Name.Replace(".xml", ""));

                using (FileStream fs = new FileStream(sessionFile.FullName, FileMode.Open))
                    session = (Session) serializer.Deserialize(fs);

                Sessions.Add(session);
            }

            lstSessions.SelectedIndex = 0;
        }

        private void lstSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSessions.SelectedIndex == -1)
                return;

            lstShows.Items.Clear();
            Session session = Sessions[lstSessions.SelectedIndex];


            foreach (Show show in session.Shows)
                lstShows.Items.Add(show.Name);

            txtMax2.Text = session.MaxShows == 0 ? "" : session.MaxShows.ToString();
            txtPlayOrder.Text = session.Type.ToString();
        }

        public void ClearLoadPanel()
        {
            lstSessions.Items.Clear();
            lstShows.Items.Clear();
            txtMax2.Clear();
            txtPlayOrder.Clear();
        }

        #endregion End - Load Panel

        public void Play(Session session)
        {
            this.Hide();
            MyTVPlayer myTVPlayer = new MyTVPlayer(session);
            myTVPlayer.Closed += (s, args) => this.Close();
            myTVPlayer.Show();
        }
    }
}
