using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WeatherDataLib;

namespace HistoricalWeather
{
  public partial class FrmHistoricalData : Form
  {
    private DataTable _summary;
    private DataTable _details;

    public FrmHistoricalData()
    {
      InitializeComponent();
    }

    private void CreateSummarySource()
    {
      _summary = WeatherData.GenerateSummaryTable();

      dgvSummary.DataSource = _summary;
      dgvSummary.Columns.Cast<DataGridViewColumn>().ToList().ForEach(f => f.SortMode = DataGridViewColumnSortMode.NotSortable);
    }

    private void CreateDetailsSource()
    {
      _details = WeatherDetail.GenerateDetailTable();

      dgvDetails.DataSource = _details;
      dgvDetails.Columns.Cast<DataGridViewColumn>().ToList().ForEach(f => f.SortMode = DataGridViewColumnSortMode.NotSortable);
    }

    private void FrmHistoricalData_Load(object sender, EventArgs e)
    {
      CreateSummarySource();
      CreateDetailsSource();


      DateTime date = DateTime.Now.AddDays(-1);
      dtpDate.Value = date;

      FetchData(date);
    }

    private void btnFetchPrevDay_Click(object sender, EventArgs e)
    {
      MoveDay(-1);
    }

    private void btnFetchNextDay_Click(object sender, EventArgs e)
    {
      MoveDay(1);
    }

    private void MoveDay(int numDays)
    {
      DateTime date = dtpDate.Value.AddDays(numDays);
      dtpDate.Value = date;
      FetchData(date);
    }

    private void dtpDate_ValueChanged(object sender, EventArgs e)
    {
      FetchData(dtpDate.Value);
    }

    private void FetchData(DateTime date)
    {
      SetDateLabel(date);

      WeatherData data = new WeatherData(date);

      SetSummary(data);

      SetDetails(data);
    }

    private void SetDateLabel(DateTime date)
    {
      lblCurDate.Text = $"St. Louis Weather History for {date:MMMM d, yyyy}:";
    }

    private void SetSummary(WeatherData data)
    {
      data.LoadSummary(_summary);

      dgvSummary.AutoResizeColumns();
      dgvSummary.Columns[0].Width = 35;
    }

    private void SetDetails(WeatherData data)
    {
      data.LoadDetails(_details);

      SetNoDetailsLbl(data.Details.Count);

      dgvDetails.AutoResizeColumns();
    }

    private void SetNoDetailsLbl(int numDetails)
    {
      if (numDetails > 0)
      {
        lblNoDetails.ForeColor = SystemColors.ControlText;
        lblNoDetails.Text = $"({numDetails} records)";
      }
      else
      {
        lblNoDetails.ForeColor = Color.Red;
        lblNoDetails.Text = WeatherData.NoDataMessage;
      }
    }

    private void btnMassFetch_Click(object sender, EventArgs e)
    {
      FrmDateRange frmRange = new FrmDateRange();
      frmRange.ShowDialog();

      if (frmRange.From == DateTime.MinValue || frmRange.To == DateTime.MinValue)
        return;

      var result = MessageBox.Show("Doing this too often may cause your IP address to be blocked. Are you sure you want to continue?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

      if (result == DialogResult.Yes)
      {
        FrmData frmData = new FrmData(frmRange.From, frmRange.To);
        frmData.ShowDialog();
      }
    }
  }
}
