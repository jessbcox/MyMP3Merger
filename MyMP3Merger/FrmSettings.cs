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

      if (_Settings.ContainsKey(Setting.MergeOrSplit))
      {
        rbMerge.Checked = _Settings[Setting.MergeOrSplit] == "Merge";
        rbSplit.Checked = _Settings[Setting.MergeOrSplit] == "Split";
      }

      if (_Settings.ContainsKey(Setting.IncludePartNum))
      {
        rbYes.Checked = _Settings[Setting.IncludePartNum] == "True";
        rbNo.Checked = _Settings[Setting.IncludePartNum] == "False";
      }

      if (_Settings.ContainsKey(Setting.Offset))
      {
        int.TryParse(_Settings[Setting.Offset], out int offset);
        nudOffset.Value = offset;
      }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      StringBuilder sb = new StringBuilder();

      sb.AppendLine($"MergeOrSplit:{(rbMerge.Checked ? "Merge" : "Split")}");
      sb.AppendLine($"IncludePartNum:{(rbYes.Checked ? "True" : "False")}");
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
