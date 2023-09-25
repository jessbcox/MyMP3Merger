using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
              MergeOrSplit();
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

    private void MergeOrSplit()
    {
      if (!_Settings.ContainsKey(Setting.MergeOrSplit))
        throw new Exception("Please specify if files need to primarily be merged or split in the Settings file.");

      List<FileInfo> files = GetFiles();
      List<ChapterData> chapterList = GetChapterList(files);

      switch (_Settings[Setting.MergeOrSplit])
      {
        case "Merge":
          MergeFiles(chapterList);
          break;
        case "Split":
          SplitFiles(chapterList);
          break;
      }
    }

    private void GetTitles()
    {
      Log("Getting titles");

      DirectoryInfo di = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original"));
      FileInfo[] fis = di.GetFiles("*.mp3");
      string xml = "<xml>";
      string location = fis.First().Name.Replace(fis.First().Extension, "");
      location = location.Substring(0, location.Length - 2);

      foreach (FileInfo fi in fis)
      {
        CheckCancel();

        TagLib.File newTagFile = TagLib.File.Create(fi.FullName);
        List<Frame> frames = ((TagLib.Id3v2.Tag)((TagLib.NonContainer.Tag)((TagLib.NonContainer.File)newTagFile).Tag).Tags[0]).GetFrames<Frame>().ToList();
        Frame frame = frames.First(x => x.ToString().StartsWith("[OverDrive MediaMarkers]"));
        xml += frame.ToString().Replace("[OverDrive MediaMarkers] <Markers>", "").Replace("</Markers>", "");
      }

      CheckCancel();

      xml += "</xml>";

      List<string> list = new List<string>();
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

      string metaPath = DirectoryCheck(Path.Combine(di.Parent.FullName, "Meta"));
      File.WriteAllLines(Path.Combine(metaPath, "Chapter List.txt"), list);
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

        TagLib.File newTagFile = TagLib.File.Create(fi.FullName);
        newTagFile.Tag.Title = fi.Name.Replace(fi.Extension, "");
        newTagFile.Tag.AlbumArtists = new[] { txtArtist.Text };
        newTagFile.Tag.Performers = new[] { txtArtist.Text };
        newTagFile.Tag.Album = txtAlbum.Text;
        newTagFile.Tag.Track = track++;
        newTagFile.Save();
      }
    }

    private void OpenSettingsDialog()
    {
      FrmSettings settings = new FrmSettings(txtFolder.Text);
      settings.ShowDialog();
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
      string[] lines = File.ReadAllLines(Path.Combine(txtFolder.Text, "Meta", "Chapter List.txt"));
      List<ChapterData> list = new List<ChapterData>();
      bool includePartNum = false;
      bool split = _Settings[Setting.MergeOrSplit].Equals("split", StringComparison.CurrentCultureIgnoreCase);

      if (_Settings.ContainsKey(Setting.IncludePartNum))
        bool.TryParse(_Settings[Setting.IncludePartNum], out includePartNum);

      TimeSpan offset = new TimeSpan();
      if (_Settings.ContainsKey(Setting.Offset))
        offset = new TimeSpan(0, 0, 0, 0, int.Parse(_Settings[Setting.Offset]));

      foreach (var l in lines.Where(x => x.HasValue()).Select((line, i) => new { line, i }))
      {
        List<string> parts = new List<string>();
        string title;
        string location;
        string time = "";

        foreach (string part in l.line.Split(" - "))
          parts.Add(part.Replace("/-", "-"));

        if (includePartNum && parts.Count == 4) //Double checking that there are 4 parts handles the odd case of having a file or 2 not need the "Part - " while the rest do
        {
          title = parts[0].AppendDelimited(parts[1], " - ");
          location = parts[2];

          if (split)
            time = parts[3];
        }
        else
        {
          title = parts[0];
          location = parts[1];

          if (split)
            time = parts[2];
        }

        ChapterData chapterData = new ChapterData
        {
          Track = l.i + 1,
          Title = title,
          Location = location,
          Time = time.HasValue() ? TimeSpan.Parse(time) : new TimeSpan()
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
          if (split)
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
            chapterFiles = files.Where(x => x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex].Location) >= 0
                                         && x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex + 1].Location) < 0).ToList();
        }
        else
          chapterFiles = files.Where(x => x.Name.Replace(".mp3", "").CompareTo(list[listItemIndex].Location) >= 0).ToList();

        list[listItemIndex].Files.AddRange(chapterFiles);
      }

      return list;
    }

    private void MergeFiles(List<ChapterData> chapterList)
    {
      DirectoryInfo temp = new DirectoryInfo(DirectoryCheck(Path.Combine(txtFolder.Text, "temp")));
      string condensed = DirectoryCheck(Path.Combine(txtFolder.Text, "Condensed"));

      foreach (var x in chapterList.Select((chapter, i) => new { chapter, i }))
      {
        Log($"Processing file {x.i + 1} of {chapterList.Count} - {x.chapter.Title}");

        List<byte> newFile = new List<byte>();

        foreach (var file in x.chapter.Files.Select((fi, i) => new { fi, i }))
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
        newTagFile.Tag.AlbumArtists = new[] { txtArtist.Text };
        newTagFile.Tag.Performers = new[] { txtArtist.Text };
        newTagFile.Tag.Album = txtAlbum.Text;
        newTagFile.Tag.Track = (uint)x.chapter.Track;
        newTagFile.Save();
      }

      temp.Delete(true);
    }

    private void SplitFiles(List<ChapterData> chapterList)
    {
      DirectoryInfo temp = new DirectoryInfo(DirectoryCheck(Path.Combine(txtFolder.Text, "temp")));
      DirectoryInfo original = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original"));
      string originalPath = original.FullName;
      Log("Writing temp files");

      foreach (FileInfo fi in original.GetFiles())
      {
        CheckCancel();

        fi.CopyTo(Path.Combine(temp.FullName, fi.Name));
      }

      try
      {
        string condensed = DirectoryCheck(Path.Combine(txtFolder.Text, "Condensed"));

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

            FileInfo stopFile = null; //stopFile here is the next file that needs to be split
            if (i + 1 < chapterList.Count)
              stopFile = chapter.Files.Last();

            foreach (FileInfo file in chapter.Files.Skip(1))
            {
              if (file != stopFile)
                newFile.AddRange(SplitFile(file.FullName, new TimeSpan(), new TimeSpan()));
              else
                newFile.AddRange(SplitFile(chapter.Files.Last().FullName, new TimeSpan(), chapterList[i + 1].Time));
            }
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
      catch (Exception ex)
      {
        throw ex;
      }
      finally
      {
        RemoveTempFiles();
      }
    }

    private void RemoveTempFiles()
    {
      DirectoryInfo temp = new DirectoryInfo(DirectoryCheck(Path.Combine(txtFolder.Text, "temp")));
      DirectoryInfo original = new DirectoryInfo(Path.Combine(txtFolder.Text, "Original"));

      if (temp.Exists)
      {
        Log("Removing temp files");

        if (temp.GetFiles().Count() == original.GetFiles().Count())
        {
          foreach (FileInfo fi in original.GetFiles())
            fi.Delete();
          original.Delete();
          temp.MoveTo(original.FullName);
        }
        else
        {
          foreach (FileInfo fi in temp.GetFiles())
            fi.Delete();
          temp.Delete();
        }
      }
    }

    private List<byte> SplitFile(string filePath, TimeSpan start, TimeSpan stop)
    {
      TagLib.File file = TagLib.File.Create(filePath);
      file.RemoveTags(TagTypes.AllTags);
      file.Save();
      List<byte> bytes = File.ReadAllBytes(filePath).ToList();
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
        txtArtist.Enabled = !enabled;
        txtAlbum.Enabled = !enabled;
        gbAction.Enabled = !enabled;
        btnGo.Enabled = !enabled;
        btnClear.Enabled = !enabled;
      }
    }

    private void CheckCancel()
    {
      if (_CancellationToken.IsCancellationRequested)
      {
        Log("Canceling...");

        RemoveTempFiles();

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

    private void txtFolder_Leave(object sender, EventArgs e)
    {
      txtFolder.Text = txtFolder.Text.Replace("\"", "");
    }

    private void rbTitles_CheckedChanged(object sender, EventArgs e)
    {
      txtArtist.Enabled = !rbTitles.Checked;
      txtAlbum.Enabled = !rbTitles.Checked;
    }

    private void rbSettings_CheckedChanged(object sender, EventArgs e)
    {
      txtArtist.Enabled = !rbSettings.Checked;
      txtAlbum.Enabled = !rbSettings.Checked;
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
