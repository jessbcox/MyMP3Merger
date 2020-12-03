using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Dialogs;
using TagLib;
using File = System.IO.File;

namespace MyMP3Merger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            List<FileInfo> files = GetFiles();
            List<ChapterData> chapterList = GetChapterList(files);

            foreach (ChapterData chapter in chapterList)
                MergeFiles(chapter);

            MessageBox.Show("Done!");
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

                list.Add(new ChapterData
                {
                    Track = l.i + 1,
                    Title = parts[0],
                    Location = parts[1]
                });
            }

            for(int i = 0; i < list.Count; i++)
            {
                foreach (FileInfo file in files)
                {
                    if (list[i].Location.CompareTo(file.Name.Replace(".mp3", "")) > 0)
                        continue;

                    if (i+1 < list.Count && list[i+1].Location.CompareTo(file.Name.Replace(".mp3", "")) <= 0)
                        break;
                    
                    list[i].Files.Add(file);
                }
            }

            return list;
        }

        private void MergeFiles(ChapterData chapter)
        {
            DirectoryInfo temp = new DirectoryInfo(Path.Combine(txtFolder.Text, "temp"));
            
            if (!temp.Exists)
                temp.Create();
            string condensed = Path.Combine(txtFolder.Text, "Condensed");
            List<byte> newFile = new List<byte>();

            foreach (var file in chapter.Files.Select((fi, i) => new {fi, i}))
            {
                string newPath = Path.Combine(temp.FullName, file.fi.Name);
                file.fi.CopyTo(newPath);

                TagLib.File tagFile = TagLib.File.Create(newPath);
                tagFile.RemoveTags(TagTypes.AllTags);
                tagFile.Save();

                newFile.AddRange(File.ReadAllBytes(newPath));
            }

            string condensedPath = Path.Combine(condensed, chapter.Title + ".mp3");
            File.WriteAllBytes(condensedPath, newFile.ToArray());

            TagLib.File newTagFile = TagLib.File.Create(condensedPath);
            newTagFile.Tag.Title = chapter.Title;
            newTagFile.Tag.AlbumArtists = new[] {txtArtist.Text};
            newTagFile.Tag.Performers = new[] {txtArtist.Text};
            newTagFile.Tag.Album = txtAlbum.Text;
            newTagFile.Tag.Track = (uint) chapter.Track;
            newTagFile.Save();

            temp.Delete(true);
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
    }
}
