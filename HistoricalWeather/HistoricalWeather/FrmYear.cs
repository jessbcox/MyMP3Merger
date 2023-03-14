using System;
using System.Windows.Forms;

namespace HistoricalWeather
{
  public partial class FrmYear : Form
  {
    public int Year { get; set; }

    public FrmYear()
    {
      InitializeComponent();

      for(int i = 0; i < 20; i++)
      {
        int start = DateTime.Now.Year;
        cmbYear.Items.Add(start - i);
      }
    }

    private void btnGo_Click(object sender, EventArgs e)
    {
      if (!int.TryParse(cmbYear.Text, out int year))
      {
        MessageBox.Show("The year must be a whole number written as a digit");
        return;
      }

      Year = year;

      Close();
    }
  }
}
