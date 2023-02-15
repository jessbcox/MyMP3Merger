using System;
using System.Windows.Forms;
using static Magic8BallLib.Magic8BallExtensions;

namespace Magic8Ball
{
  public partial class frmMain : Form
  {
    public frmMain()
    {
      InitializeComponent();
      cmbItem.Items.InitializeList();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
      if (!lstItems.Items.AddItem(cmbItem.Text))
        MessageBox.Show("There must be a value to add", "Error!");
      else
        cmbItem.Text = "";
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
      lstItems.Items.ClearItems();
    }

    private void btnSelect_Click(object sender, EventArgs e)
    {
      string choice = lstItems.Items.SelectItem();

      MessageBox.Show(choice);
    }
  }
}
