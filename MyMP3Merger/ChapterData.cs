using System;
using System.Collections.Generic;
using System.IO;

namespace MyMP3Merger
{
  public class ChapterData
  {
    public ChapterData()
    {
      Files = new List<FileInfo>();
    }

    public int Track { get; set; }
    public string Title { get; set; }
    public string Location { get; set; }
    public TimeSpan Time { get; set; }
    public List<FileInfo> Files { get; }

    public string FileName(int trackCount)
    {
      string trackNum = Track.ToString().PadLeft(trackCount.ToString().Length, '0');
      string title = Title.Replace("\t", " ");

      string[] illegals = new[] { "\\", "/", ":", "*", "?", "\"", "<", ">", "|" };

      foreach (string illegal in illegals)
        title = title.Replace(illegal, "_");

      return $"{trackNum} - {title}.mp3";
    }
  }
}
