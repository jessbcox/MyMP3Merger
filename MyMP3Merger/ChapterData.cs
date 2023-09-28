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
    public string FileName => $"{Track} - {Title}.mp3";
    public string Location { get; set; }
    public TimeSpan Time { get; set; }
    public List<FileInfo> Files { get; }
  }
}
