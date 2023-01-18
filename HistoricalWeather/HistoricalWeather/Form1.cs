using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using WeatherData;

namespace HistoricalWeather
{
  public partial class FrmHistoricalData : Form
  {
    private DataTable _dt = new DataTable();

    public FrmHistoricalData()
    {
      InitializeComponent();

      _dt.Columns.Add(" ");
      _dt.Columns.Add("Temperature");
      _dt.Columns.Add("Wind Speed");
      _dt.Columns.Add("Humidity");
      _dt.Columns.Add("Pressure");
      _dt.Columns.Add("Visibility");

      dgvSummary.DataSource = _dt;

      SetEmptySummary();

      dgvSummary.AutoResizeColumns();
    }

    private void btnFetch_Click(object sender, EventArgs e)
    {
      SetSummary(dtpDate.Value);
    }

    private void SetSummary(DateTime date)
    {
      try
      {
        WeatherData.WeatherData data = new WeatherData.WeatherData(date);

        _dt.Rows.Clear();

        _dt.Rows.Add(data.GetSummaryRow(_dt, SummaryType.High));
        _dt.Rows.Add(data.GetSummaryRow(_dt, SummaryType.Low));
      }
      catch (DataException de)
      {
        MessageBox.Show("No data available for the given date. Try selecting a different day.");
        
        SetEmptySummary();
      }

        dgvSummary.AutoResizeColumns();
    }

    private void SetEmptySummary()
    {
      _dt.Rows.Clear();

      _dt.Rows.Add(SummaryType.High.ToString(), "", "", "", "", "");
      _dt.Rows.Add(SummaryType.Low.ToString(), "", "", "", "", "");
    }
  }
}
