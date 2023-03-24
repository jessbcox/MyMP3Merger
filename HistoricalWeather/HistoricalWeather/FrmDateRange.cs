using System;
using System.Linq;
using System.Windows.Forms;

namespace HistoricalWeather
{
  public partial class FrmDateRange : Form
  {
    public DateTime From { get; set; }
    public DateTime To { get; set; }

    public FrmDateRange()
    {
      InitializeComponent();
    }

    private void btnGo_Click(object sender, EventArgs e)
    {
      RadioButton selected = GetCheckedRadioButton();

      if (selected == rbYear)
      {
        From = new DateTime(dtpYear.Value.Year, 1, 1);
        To = new DateTime(dtpYear.Value.Year, 12, 31);
      }
      else if (selected == rbMonth)
      {
        From = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
        To = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month + 1, 1).AddDays(-1);
      }
      else
      {
        From = dtpFrom.Value;
        To = dtpTo.Value;
      }

      Close();
    }

    private void RadioCheckedChanged(object sender, EventArgs e)
    {
      RadioButton selected = GetCheckedRadioButton();

      if (selected == rbYear)
      {
        pnlYear.Visible = true;
        pnlMonth.Visible = false;
        pnlCustom.Visible = false;
      }
      else if (selected == rbMonth)
      {
        pnlYear.Visible = false;
        pnlMonth.Visible = true; 
        pnlCustom.Visible = false;
      }
      else
      {
        pnlYear.Visible = false;
        pnlMonth.Visible = false;
        pnlCustom.Visible = true;
      }
    }

    private RadioButton GetCheckedRadioButton()
    {
      return gbRangeType.Controls.OfType<RadioButton>().First(x => x.Checked);
    }
  }
}
