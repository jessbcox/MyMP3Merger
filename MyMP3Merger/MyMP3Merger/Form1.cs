using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Dialogs;
using TagLib;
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
                    List<FileInfo> files = GetFiles();
                    List<ChapterData> chapterList = GetChapterList(files);

                    if (!chkSplit.Checked)
                        MergeFiles(chapterList);
                    else
                        SplitFiles(chapterList);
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
                string[] parts = l.line.Split(" - ");
                string title;
                string location;
                string time = "";

                if (chkPart.Checked)
                {
                    title = $"{parts[0]} - {parts[1]}";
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
                    Time = TimeSpan.Parse(time)
                });
            }

            for(int i = 0; i < list.Count; i++)
            {
                foreach (FileInfo file in files)
                {
                    if (list[i].Location.CompareTo(file.Name.Replace(".mp3", "")) > 0)
                        continue;

                    if (i+1 < list.Count && list[i+1].Location.CompareTo(file.Name.Replace(".mp3", "")) == 0 && !chkSplit.Checked)
                        break;

                    if (i + 1 < list.Count && list[i + 1].Location.CompareTo(file.Name.Replace(".mp3", "")) < 0)
                        break;
                    
                    list[i].Files.Add(file);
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

                temp.Delete(true);
            }
        }

        private void SplitFiles(List<ChapterData> chapterList)
        {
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
                btnCancel.Enabled = enabled;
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

        private void txtFolder_Leave(object sender, EventArgs e)
        {
            txtFolder.Text = txtFolder.Text.Replace("\"", "");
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

        private void chkSplit_CheckedChanged(object sender, EventArgs e)
        {
            btnMerge.Text = chkSplit.Checked ? "Split" : "Merge";
        }
    }
}
