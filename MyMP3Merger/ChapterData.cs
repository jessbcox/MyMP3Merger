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

        private string _Title;
        public string Title
        {
            get => _Title;
            set => _Title = value.Replace("--", "-");
        }

        public string Location { get; set; }
        public TimeSpan Time { get; set; }
        public List<FileInfo> Files { get; }
    }
}
