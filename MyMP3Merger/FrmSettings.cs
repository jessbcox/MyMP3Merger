using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static MyMP3Merger.Extensions;
using File = System.IO.File;

namespace MyMP3Merger
{
  public partial class FrmSettings : Form
  {
    private string _ParentFolder;
    private Dictionary<Setting, string> _Settings = null;

    public FrmSettings(string parentFolder)
    {
      InitializeComponent();
      nudOffset.Maximum = decimal.MaxValue;

      _ParentFolder = parentFolder;
      _Settings = LoadSettings(parentFolder);

      if (_Settings.ContainsKey(Setting.Artist))
        txtArtist.Text = _Settings[Setting.Artist];

      if (_Settings.ContainsKey(Setting.Album))
        txtAlbum.Text = _Settings[Setting.Album];

      if (_Settings.ContainsKey(Setting.Offset))
      {
        int.TryParse(_Settings[Setting.Offset], out int offset);
        nudOffset.Value = offset;
      }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      StringBuilder sb = new StringBuilder();

      sb.AppendLine($"Artist:{txtArtist.Text}");
      sb.AppendLine($"Album:{txtAlbum.Text}");
      sb.AppendLine($"Offset:{nudOffset.Value}");

      string path = Path.Combine(DirectoryCheck(Path.Combine(_ParentFolder, "Meta")), "Settings.txt");
      File.WriteAllText(path, sb.ToString());

      Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      Close();
    }
  }
}
