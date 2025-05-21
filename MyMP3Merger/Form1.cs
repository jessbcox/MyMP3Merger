using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.WindowsAPICodePack.Dialogs;
using TagLib;
using TagLib.Id3v2;
using static MyMP3Merger.Extensions;
using File = System.IO.File;

namespace MyMP3Merger
{
  public partial class Form1 : Form
  {
    private const string _RemoveChapterName = "XRemoveX";
    private static CancellationTokenSource _TokenSource = null;
    private CancellationToken _CancellationToken = CancellationToken.None;
    private Dictionary<Setting, string> _Settings = null;
    delegate void LogDelegate(string text);
    delegate void SetCancelEnabledDelegate(bool enabled);

    public Form1()
    {
      InitializeComponent();
    }

    private void btnGo_Click(object sender, EventArgs e)
    {
      if (!txtFolder.Text.HasValue())
      {
        MessageBox.Show("Please enter the parent folder for the book", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      if (rbSettings.Checked)
        OpenSettingsDialog();
      else
      {
        _TokenSource = new CancellationTokenSource();
        _CancellationToken = _TokenSource.Token;
        SetCancelButtonEnabled(true);
        _Settings = LoadSettings(txtFolder.Text);

        Task.Run(() =>
        {
          try
          {
            if (rbMergeSplit.Checked)
              ProcessFiles();
            else if (rbTitles.Checked)
              GetTitles();
            else if (rbRetag.Checked)
              Retag();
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
    }

    private void GetTitles()
    {
      Log("Getting titles");

      string metaPath = DirectoryCheck(Path.Combine(txtFolder.Text, "Meta"));
      string fileName = Path.Combine(metaPath, "Chapter List.txt");

      if (new FileInfo(fileName).Exists)
      {
        DialogResult result = MessageBox.Show("A Chapter List file already exist. Overwrite?", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

        if (result == DialogResult.Cancel)
          return;
      }

      List<string> list = new List<string>();
      DirectoryInfo di = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original"));
      FileInfo[] fis = di.GetFiles("*.mp3");
      DirectoryInfo[] dis = di.GetDirectories();

      if (fis.Any())
      {
        string xml = "<xml>";
        string location = fis.First().Name.Replace(fis.First().Extension, "");
        location = location.Substring(0, location.Length - 2);

        foreach (FileInfo fi in fis)
        {
          CheckCancel();

          TagLib.File newTagFile = TagLib.File.Create(fi.FullName);
          List<Frame> frames = ((TagLib.Id3v2.Tag)((TagLib.NonContainer.Tag)((TagLib.NonContainer.File)newTagFile).Tag).Tags[0]).GetFrames<Frame>().ToList();
          Frame frame = frames.FirstOrDefault(x => x.ToString().StartsWith("[OverDrive MediaMarkers]"));

          if (frame != null)
            xml += frame.ToString().Replace("[OverDrive MediaMarkers] <Markers>", "").Replace("</Markers>", "");
        }

        CheckCancel();

        xml += "</xml>";

        XDocument doc = XDocument.Parse(xml);
        List<XElement> markers = doc.Elements("xml").Elements("Marker").ToList();
        TimeSpan previous = new TimeSpan();
        TimeSpan cmpPrevious = new TimeSpan(1);
        int part = 0;

        foreach (XElement marker in markers)
        {
          CheckCancel();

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

        CheckCancel();
      }
      else if (dis.Any() && _Settings[Setting.EndOfDisc].ToBool())
        for (int i = 0; i < dis.Count(); i++)
        {
          DirectoryInfo d = dis[i];

          if (i > 0)
            list.Add($" - {i + 1:00}-01 - 00:00:05.");

          if (i < dis.Count())
          {
            string lastFileName = d.GetFiles().ToList().Last().Name.Replace(".mp3", "");

            list.Add($"XRemoveX - {lastFileName} - 00:0");
          }
        }

      if (list.Count() == 0 || _Settings[Setting.EndOfDisc].ToBool())
      {
        list.Insert(0, "Opening Credits - ");
        list.Add("End Credits - ");
      }

      File.WriteAllLines(fileName, list);
    }

    private void Retag()
    {
      Log("Tagging Files");

      FileInfo[] files = new DirectoryInfo(Path.Combine(txtFolder.Text, "Condensed")).GetFiles("*.mp3", SearchOption.AllDirectories);
      uint track = 1;

      foreach (FileInfo fi in files)
      {
        CheckCancel();

        Log($"Processing file {track} of {files.Length} - {fi.Name}");

        CreateTag(fi, track++);
      }
    }

    private void CreateTag(FileInfo fi, uint track)
    {
      string title = fi.Name.Replace(fi.Extension, "");
      title = title.Substring(title.IndexOf("-") +  2);

      CreateTag(fi.FullName, title, track);
    }

    private void CreateTag(string path, string title, uint track)
    {
      string artist = _Settings.ContainsKey(Setting.Artist) ? _Settings[Setting.Artist] : "";
      string album = _Settings.ContainsKey(Setting.Album) ? _Settings[Setting.Album] : "";

      TagLib.File tagFile = TagLib.File.Create(path);
      tagFile.Tag.Title = title;
      tagFile.Tag.AlbumArtists = new[] { artist };
      tagFile.Tag.Performers = new[] { artist };
      tagFile.Tag.Album = album;
      tagFile.Tag.Track = track;
      tagFile.Save();
    }

    private void OpenSettingsDialog()
    {
      FrmSettings settings = new FrmSettings(txtFolder.Text);
      settings.ShowDialog();
    }

    private void ProcessFiles()
    {
      List<FileInfo> files = GetFiles();
      List<ChapterData> chapterList = GetChapterList(files);
      List<byte> longTermBytes = new List<byte>();

      string condensed = DirectoryCheck(Path.Combine(txtFolder.Text, "Condensed"));

      for (int i = 0; i < chapterList.Count; i++)
      {
        CheckCancel();

        ChapterData chapter = chapterList[i];

        List<byte> newFile = new List<byte>();

        if (chapter.Title != _RemoveChapterName && longTermBytes.Any())
        {
          newFile.AddRange(longTermBytes);
          longTermBytes = new List<byte>();
        }
        else if (chapter.Title != _RemoveChapterName)
          Log($"Processing file {chapter.Track} of {chapterList.Max(x => x.Track)} - {chapter.Title}");

        if (chapter.Files.Count == 1 && !newFile.Any()) //If newFile already has bytes at this point then we don't want to override them
          newFile = ProcessFile(chapter.Files.First().FullName, chapter.Time, i < chapterList.Count - 1 ? chapterList[i + 1].Time : new TimeSpan());
        else
        {
          newFile.AddRange(ProcessFile(chapter.Files.First().FullName, chapter.Time, new TimeSpan()));

          FileInfo stopFile = null; //stopFile here is the next file that needs to be split
          if (i + 1 < chapterList.Count)
            stopFile = chapter.Files.Last();

          foreach (FileInfo file in chapter.Files.Skip(1))
          {
            if (file != stopFile)
              newFile.AddRange(ProcessFile(file.FullName, new TimeSpan(), new TimeSpan()));
            else
              newFile.AddRange(ProcessFile(chapter.Files.Last().FullName, new TimeSpan(), chapterList[i + 1].Time));
          }
        }

        if (chapter.Title == _RemoveChapterName)
          continue;
                
        if (i + 2 < chapterList.Count //If there are at least 2 more chapters
         && chapterList[i + 1].Title == _RemoveChapterName //And the next chapter's title it the remove chapter indicator
         && chapterList[i + 2].Title == chapter.Title) //And the name of the chapter following the chapter to be removed is the same as the current chapter
        {
            longTermBytes.AddRange(newFile);
            continue;
        }//Otherwise save the current chapter as normal

        string condensedPath = Path.Combine(condensed, chapter.FileName(chapterList.Max(x => x.Track)));
        File.WriteAllBytes(condensedPath, newFile.ToArray());

        CreateTag(condensedPath, chapter.Title, (uint)chapter.Track);
      }
    }

    private List<FileInfo> GetFiles()
    {
      FileInfo[] files = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original")).GetFiles("*.mp3", SearchOption.AllDirectories);

      return files.OrderBy(x => x.Name).ToList();
    }

    private List<ChapterData> GetChapterList(List<FileInfo> files)
    {
      string[] lines = File.ReadAllLines(Path.Combine(txtFolder.Text, "Meta", "Chapter List.txt"));
      List<ChapterData> list = new List<ChapterData>();
      int currentTrackNum = 1;

      TimeSpan offset = new TimeSpan();
      if (_Settings.ContainsKey(Setting.Offset))
        offset = new TimeSpan(0, 0, 0, 0, int.Parse(_Settings[Setting.Offset]));

      foreach (var l in lines.Where(x => x.HasValue()).Select((line, i) => new { line, i }))
      {
        List<string> parts = new List<string>();
        string title;
        string location;
        string timeStr = "";
        TimeSpan time = new TimeSpan();
        string line = l.line;
        int tildaIndex = line.IndexOf(" ~ ");
        int track;

        if (tildaIndex > 0)
          line = line.Substring(0, tildaIndex);

        foreach (string part in line.Split(" - "))
          parts.Add(part.Replace("/-", "-"));

        title = parts[0];
        location = parts[1];

        if (parts.Count > 2)
          timeStr = parts[2];
        else 
          timeStr = "0";

        if (!TimeSpan.TryParse(timeStr, out time))
          throw new Exception($"Invalid timestamp on line {l.i + 1}");

        if (title == _RemoveChapterName)
          track = 0;
        else if (list.LastOrDefault()?.Title == _RemoveChapterName && title == list.LastOrDefault(x => x.Track == currentTrackNum - 1)?.Title)
          track = currentTrackNum - 1;
        else
          track = currentTrackNum++;

        ChapterData chapterData = new ChapterData
        {
          Track = track,
          Title = title,
          Location = location,
          Time = time
        };

        if (chapterData.Time > offset)
          chapterData.Time = chapterData.Time.Subtract(offset);

        list.Add(chapterData);
      }

      for (int listItemIndex = 0; listItemIndex < list.Count; listItemIndex++)
      {
        List<FileInfo> chapterFiles = new List<FileInfo>();
        bool nextChapterExists = listItemIndex + 1 < list.Count;

        if (nextChapterExists)
        {
          chapterFiles = files.Where(x => x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex].Location) >= 0
                                        && x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex + 1].Location) <= 0).ToList();

          foreach (FileInfo file in chapterFiles)
            if (list[listItemIndex + 1].Location.CompareTo(file.Name.Replace(".mp3", "")) == 0 && list[listItemIndex + 1].Time == new TimeSpan(0))
            {
              chapterFiles.Remove(file);
              break;
            }
        }
        else
          chapterFiles = files.Where(x => x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex].Location) >= 0).ToList();

        list[listItemIndex].Files.AddRange(chapterFiles);
      }

      return list;
    }

    private List<byte> ProcessFile(string filePath, TimeSpan start, TimeSpan stop)
    {
      TagLib.File file = TagLib.File.Create(filePath);
      int headerLength = (int)file.InvariantStartPosition;
      List<byte> fileBytes = File.ReadAllBytes(filePath).ToList();
      List<byte> bytes = fileBytes.Skip(headerLength).ToList();
      double interval = file.Properties.Duration.TotalMilliseconds / bytes.Count;

      int skip = (int)(start.TotalMilliseconds / interval);

      bytes = bytes.Skip(skip).ToList();

      if (stop.TotalMilliseconds > 0)
      {
        int take = (int)((stop.TotalMilliseconds - start.TotalMilliseconds) / interval);
        bytes = bytes.Take(take).ToList();
      }

      return bytes;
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
        txtFolder.Enabled = !enabled;
        btnOpenFolder.Enabled = !enabled;
        gbAction.Enabled = !enabled;
        btnGo.Enabled = !enabled;
        btnClear.Enabled = !enabled;
      }
    }

    private void CheckCancel()
    {
      if (_CancellationToken.IsCancellationRequested)
      {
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
        else //This is here to make it easier if there is a file included in the path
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
      txtLogs.Text = "";
      txtFolder.Focus();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      Log("Canceling...");

      _TokenSource?.Cancel();
    }

    private void txtFolder_Leave(object sender, EventArgs e)
    {
      txtFolder.Text = txtFolder.Text.Replace("\"", "");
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

    private void btnClose_Click(object sender, EventArgs e)
    {
      Close();
    }
  }
}
