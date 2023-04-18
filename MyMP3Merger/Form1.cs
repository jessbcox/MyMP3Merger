using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.WindowsAPICodePack.Dialogs;
using TagLib;
using TagLib.Id3v2;
using File = System.IO.File;

namespace MyMP3Merger
{
    public partial class Form1 : Form
    {
        private static CancellationTokenSource _TokenSource = null;
        private CancellationToken _CancellationToken = CancellationToken.None;
        delegate void LogDelegate(string text);
        delegate void SetCancelEnabledDelegate(bool enabled);

        public Form1()
        {
            InitializeComponent();
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            _TokenSource = new CancellationTokenSource();
            _CancellationToken = _TokenSource.Token;
            SetCancelButtonEnabled(true);

            Task.Run(() =>
            {
                try
                {
                    if (chkTag.Checked)
                    {
                        FileInfo[] files = new DirectoryInfo(Path.Combine(txtFolder.Text, "Condensed")).GetFiles("*.mp3", SearchOption.AllDirectories);
                        uint track = 1;

                        foreach (FileInfo fi in files)
                        {
                            Log($"Processing file {track} of {files.Length} - {fi.Name}");

                            TagLib.File newTagFile = TagLib.File.Create(fi.FullName);
                            newTagFile.Tag.Title = fi.Name.Replace(fi.Extension, "");
                            newTagFile.Tag.AlbumArtists = new[] { txtArtist.Text };
                            newTagFile.Tag.Performers = new[] { txtArtist.Text };
                            newTagFile.Tag.Album = txtAlbum.Text;
                            newTagFile.Tag.Track = track++;
                            newTagFile.Save();
                        }
                    }
                    else
                    {
                        List<FileInfo> files = GetFiles();
                        List<ChapterData> chapterList = GetChapterList(files);

                        if (!chkSplit.Checked)
                            MergeFiles(chapterList);
                        else
                            SplitFiles(chapterList);
                    }
                }
                catch (Exception ex)
                {
                    if (ex.GetType() != typeof(OperationCanceledException))
                        Log(ex.Message + Environment.NewLine + ex.StackTrace);
                }

                Log("Done!");

                SetCancelButtonEnabled(false);
            });
        }

        private List<FileInfo> GetFiles()
        {
            FileInfo[] originalFiles = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original")).GetFiles("*.mp3", SearchOption.AllDirectories);
            FileInfo[] editedFiles = new FileInfo[0];
            List<FileInfo> files = new List<FileInfo>();

            DirectoryInfo di = new DirectoryInfo(Path.Combine(txtFolder.Text, "Edited Files"));
                if (di.Exists)
                    editedFiles = di.GetFiles("*.mp3", SearchOption.AllDirectories);

            foreach (FileInfo fi in editedFiles)
            {
                string name = fi.Name;
                int nameIndex = name.IndexOf(" ");
                if (nameIndex > -1)
                    name = name.Substring(0, nameIndex) + ".mp3";

                int? index = originalFiles.Select((x, i) => new { x, i }).FirstOrDefault(x => x.x.Name == name)?.i;

                if (index.HasValue)
                    originalFiles[index.Value] = fi;
                else
                    files.Add(fi);
            }

            files.AddRange(originalFiles.ToList());

            return files.OrderBy(x => x.Name).ToList();
        }

        private List<ChapterData> GetChapterList(List<FileInfo> files)
        {
            string[] lines = File.ReadAllLines(Path.Combine(txtFolder.Text, "Original", "Chapter List.txt"));
            List<ChapterData> list = new List<ChapterData>();

            foreach (var l in lines.Where(x => x.HasValue()).Select((line, i) => new { line, i }))
            {
                List<string> parts = new List<string>();
                string title;
                string location;
                string time = "";

                foreach (string part in l.line.Split(" - "))
                    parts.Add(part.Replace("/-", "-"));

                if (chkPart.Checked)
                {
                    //Using AppendDelimited handles the odd case of having a file or 2 not need the "Part - " while the rest do
                    title = parts[0].AppendDelimited(parts[1], " - ");
                    location = parts[2];

                    if (chkSplit.Checked)
                        time = parts[3];
                }
                else
                {
                    title = parts[0];
                    location = parts[1];

                    if (chkSplit.Checked)
                        time = parts[2];
                }

                list.Add(new ChapterData
                {
                    Track = l.i + 1,
                    Title = title,
                    Location = location,
                    Time = time.HasValue() ? TimeSpan.Parse(time) : new TimeSpan()
                });
            }

            for(int listItemIndex = 0; listItemIndex < list.Count; listItemIndex++)
            {
                foreach (FileInfo file in files)
                {
                    if (chkSplit.Checked)
                    {
                        if (list[listItemIndex].Location.CompareTo(file.Name.Replace(".mp3", "")) > 0)
                            continue;

                        if (!list[listItemIndex].Files.Contains(file))
                            list[listItemIndex].Files.Add(file);

                        if (listItemIndex + 1 < list.Count && list[listItemIndex + 1].Location.CompareTo(file.Name.Replace(".mp3", "")) == 0)
                            break;

                        if (listItemIndex + 1 < list.Count && list[listItemIndex + 1].Location.CompareTo(file.Name.Replace(".mp3", "")) != 0 && list[listItemIndex + 1].Time == new TimeSpan(0))
                            break;
                    }
                    else
                    {
                        if (list[listItemIndex].Location.CompareTo(file.Name.Replace(".mp3", "")) > 0)
                            continue;

                        if (listItemIndex + 1 < list.Count && list[listItemIndex + 1].Location.CompareTo(file.Name.Replace(".mp3", "")) <= 0)
                            break;

                        list[listItemIndex].Files.Add(file);
                    }
                }
            }

            return list;
        }

        private void MergeFiles(List<ChapterData> chapterList)
        {
            DirectoryInfo temp = new DirectoryInfo(Path.Combine(txtFolder.Text, "temp"));
            if (!temp.Exists)
                temp.Create();

            string condensed = Path.Combine(txtFolder.Text, "Condensed");
            DirectoryInfo cond = new DirectoryInfo(condensed);
            if (!cond.Exists)
                cond.Create();

            foreach (var x in chapterList.Select((chapter, i) => new { chapter, i }))
            {
                Log($"Processing file {x.i + 1} of {chapterList.Count} - {x.chapter.Title}");

                List<byte> newFile = new List<byte>();

                foreach (var file in x.chapter.Files.Select((fi, i) => new {fi, i}))
                {
                    CheckCancel();

                    string newPath = Path.Combine(temp.FullName, file.fi.Name);
                    file.fi.CopyTo(newPath, true);

                    TagLib.File tagFile = TagLib.File.Create(newPath);
                    tagFile.RemoveTags(TagTypes.AllTags);
                    tagFile.Save();

                    newFile.AddRange(File.ReadAllBytes(newPath));
                }

                string condensedPath = Path.Combine(condensed, x.chapter.Title + ".mp3");
                File.WriteAllBytes(condensedPath, newFile.ToArray());

                TagLib.File newTagFile = TagLib.File.Create(condensedPath);
                newTagFile.Tag.Title = x.chapter.Title;
                newTagFile.Tag.AlbumArtists = new[] {txtArtist.Text};
                newTagFile.Tag.Performers = new[] {txtArtist.Text};
                newTagFile.Tag.Album = txtAlbum.Text;
                newTagFile.Tag.Track = (uint) x.chapter.Track;
                newTagFile.Save();
            }

            temp.Delete(true);
        }

        private void SplitFiles(List<ChapterData> chapterList)
        {
            DirectoryInfo temp = new DirectoryInfo(Path.Combine(txtFolder.Text, "temp"));
            if (!temp.Exists)
                temp.Create();

            DirectoryInfo original = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original"));
            string originalPath = original.FullName;
            Log("Writing temp files");
            foreach (FileInfo fi in original.GetFiles())
            {
                CheckCancel();

                fi.CopyTo(Path.Combine(temp.FullName, fi.Name));
            }

            string condensed = Path.Combine(txtFolder.Text, "Condensed");
            DirectoryInfo cond = new DirectoryInfo(condensed);
            if (!cond.Exists)
                cond.Create();

            for (int i = 0; i < chapterList.Count; i++)
            {
                CheckCancel();

                ChapterData chapter = chapterList[i];
                Log($"Processing file {i + 1} of {chapterList.Count} - {chapter.Title}");

                List<byte> newFile = new List<byte>();

                if (chapter.Files.Count == 1)
                    newFile = SplitFile(chapter.Files.First().FullName, chapter.Time, i < chapterList.Count - 1 ? chapterList[i + 1].Time : new TimeSpan());
                else
                {
                    newFile.AddRange(SplitFile(chapter.Files.First().FullName, chapter.Time, new TimeSpan()));
                    newFile.AddRange(SplitFile(chapter.Files.Last().FullName, new TimeSpan(), chapterList[i + 1].Time));
                }

                string condensedPath = Path.Combine(condensed, chapter.Title + ".mp3");
                File.WriteAllBytes(condensedPath, newFile.ToArray());

                TagLib.File newTagFile = TagLib.File.Create(condensedPath);
                newTagFile.Tag.Title = chapter.Title;
                newTagFile.Tag.AlbumArtists = new[] { txtArtist.Text };
                newTagFile.Tag.Performers = new[] { txtArtist.Text };
                newTagFile.Tag.Album = txtAlbum.Text;
                newTagFile.Tag.Track = (uint)chapter.Track;
                newTagFile.Save();
            }

            Log("Removing temp files");
            foreach (FileInfo fi in original.GetFiles())
                fi.Delete();
            original.Delete();
            temp.MoveTo(originalPath);
        }

        private List<byte> SplitFile(string filePath, TimeSpan start, TimeSpan stop)
        {
            TagLib.File file = TagLib.File.Create(filePath);
            file.RemoveTags(TagTypes.AllTags);
            file.Save();
            List<byte> bytes = File.ReadAllBytes(filePath).ToList();
            double interval = file.Properties.Duration.TotalMilliseconds / bytes.Count;

            int skip = (int) (start.TotalMilliseconds / interval);

            bytes = bytes.Skip(skip).ToList();

            if (stop.TotalMilliseconds > 0)
            {
                int take = (int) ((stop.TotalMilliseconds - start.TotalMilliseconds) / interval);
                bytes = bytes.Take(take).ToList();
            }

            return bytes;
        }

        private void Log(string text)
        {
            if (txtLogs.InvokeRequired)
            {
                LogDelegate d = Log;
                Invoke(d, text);
            }
            else
            {
                txtLogs.Text = txtLogs.Text.AppendDelimited(text, Environment.NewLine);

                txtLogs.Select(txtLogs.Text.Length, 0);
                txtLogs.ScrollToCaret();
            }
        }

        private void SetCancelButtonEnabled(bool enabled)
        {
            if (btnCancel.InvokeRequired)
            {
                SetCancelEnabledDelegate d = SetCancelButtonEnabled;
                Invoke(d, enabled);
            }
            else
            {
                btnMerge.Enabled = !enabled;
                btnCancel.Enabled = enabled;
                btnClear.Enabled = !enabled;
            }
        }

        private void CheckCancel()
        {
            if (_CancellationToken.IsCancellationRequested)
            {
                Log("Canceling...");

                _CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            string beginningFolder = "";

            if (txtFolder.Text.HasValue())
            {
                DirectoryInfo di = new DirectoryInfo(txtFolder.Text);
                if (di.Exists)
                    beginningFolder = di.FullName;
                else
                {
                    FileInfo fi = new FileInfo(txtFolder.Text);
                    if (fi.Exists)
                        beginningFolder = fi.DirectoryName;
                }
            }

            ofdFile.IsFolderPicker = true;
            ofdFile.InitialDirectory = beginningFolder;

            CommonFileDialogResult result = ofdFile.ShowDialog();

            if (result == CommonFileDialogResult.Ok)
            {
                txtFolder.Text = ofdFile.FileName;
                txtFolder.Visible = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFolder.Text = "";
            txtAlbum.Text = "";
            txtArtist.Text = "";
            txtLogs.Text = "";
            txtFolder.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _TokenSource?.Cancel();
        }

        private void btnGetTitles_Click(object sender, EventArgs e)
        {
            Log("Getting titles");

            try
            {
                string filepath = txtFolder.Text;
                FileInfo[] fis = new DirectoryInfo(filepath).GetFiles("*.mp3");
                string xml = "<xml>";
                string location = fis.First().Name.Replace(fis.First().Extension, "");
                location = location.Substring(0, location.Length - 2);

                foreach (FileInfo fi in fis)
                {
                    TagLib.File newTagFile = TagLib.File.Create(fi.FullName);
                    List<Frame> frames = ((TagLib.Id3v2.Tag)((TagLib.NonContainer.Tag)((TagLib.NonContainer.File)newTagFile).Tag).Tags[0]).GetFrames<Frame>().ToList();
                    Frame frame = frames.First(x => x.ToString().StartsWith("[OverDrive MediaMarkers]"));
                    xml += frame.ToString().Replace("[OverDrive MediaMarkers] <Markers>", "").Replace("</Markers>", "");
                }

                xml += "</xml>";

                List<string> list = new List<string>();
                XDocument doc = XDocument.Parse(xml);
                List<XElement> markers = doc.Elements("xml").Elements("Marker").ToList();
                TimeSpan previous = new TimeSpan();
                TimeSpan cmpPrevious = new TimeSpan(1);
                int part = 0;

                foreach (XElement marker in markers)
                {
                    string name = marker.Element("Name").Value;
                    string timeStr = marker.Element("Time").Value;

                    string[] parts = timeStr.Split(':');
                    int mins = int.Parse(parts[0]);

                    if (mins < 60)
                        timeStr = $"00:{timeStr}";
                    else
                        timeStr = $"01:{mins - 60:00}:{parts[1]}";

                    TimeSpan time = TimeSpan.Parse(timeStr);

                    if (previous == cmpPrevious)
                        previous = time;

                    if (time <= previous)
                        part++;

                    previous = time;

                    string timeFormat = time == new TimeSpan() ? "hh\\:mm\\:ss\\.fff" : "hh\\:mm\\:ss\\.";
                    list.Add($"{name} - {location}{part:00} - {time.ToString(timeFormat)}");
                }

                File.WriteAllLines(Path.Combine(txtFolder.Text, "Chapter List.txt"), list);
            }
            catch (Exception ex)
            {
                Log(ex.Message + Environment.NewLine + ex.StackTrace);
            }

            Log("Done!");
        }

        private void chkSplit_CheckedChanged(object sender, EventArgs e)
        {
            chkTag.Checked = false;
            btnMerge.Text = chkSplit.Checked ? "Split" : "Merge";
            chkTag.Enabled = !chkSplit.Checked;
        }

        private void chkTag_CheckedChanged(object sender, EventArgs e)
        {
            chkSplit.Checked = false;
            btnMerge.Text = chkTag.Checked ? "Re-Tag" : "Merge";
            btnClear.Enabled = !chkTag.Checked;
            chkSplit.Enabled = !chkTag.Checked;
        }

        private void txtFolder_Leave(object sender, EventArgs e)
        {
            txtFolder.Text = txtFolder.Text.Replace("\"", "");
        }
    }
}
