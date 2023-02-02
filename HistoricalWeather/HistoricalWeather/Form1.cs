using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WeatherData;

namespace HistoricalWeather
{
  public partial class FrmHistoricalData : Form
  {
    private DataTable _summary = new DataTable();
    private DataTable _details = new DataTable();

    public FrmHistoricalData()
    {
      InitializeComponent();
    }

    private void CreateSummarySource()
    {
      _summary.Columns.Add(" ");
      _summary.Columns.Add("Temperature");
      _summary.Columns.Add("Wind Speed");
      _summary.Columns.Add("Humidity");
      _summary.Columns.Add("Pressure");
      _summary.Columns.Add("Visibility");

      dgvSummary.DataSource = _summary;
      dgvSummary.Columns.Cast<DataGridViewColumn>().ToList().ForEach(f => f.SortMode = DataGridViewColumnSortMode.NotSortable);
    }

    private void CreateDetailsSource()
    {
      _details.Columns.Add("Time");
      _details.Columns.Add("Temp");
      _details.Columns.Add("Weather");
      _details.Columns.Add("Wind Speed");
      _details.Columns.Add("Humidity");
      _details.Columns.Add("Pressure");
      _details.Columns.Add("Visibility");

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

    private void btnFetch_Click(object sender, EventArgs e)
    {
      FetchData(dtpDate.Value);
    }

    private void FetchData(DateTime date)
    {
      SetDateLabel(date);

      WeatherData.WeatherData data = new WeatherData.WeatherData(date);

      SetSummary(data);

      SetDetails(data);
    }

    private void SetDateLabel(DateTime date)
    {
      lblCurDate.Text = $"St. Louis Weather History for {date:MMMM d, yyyy}:";
    }

    private void SetSummary(WeatherData.WeatherData data)
    {
      data.LoadSummary(_summary);

      dgvSummary.AutoResizeColumns();
      dgvSummary.Columns[0].Width = 35;
    }

    private void SetDetails(WeatherData.WeatherData data)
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
        lblNoDetails.Text = WeatherData.WeatherData.NoDataMessage;
      }
    }
  }
}
