using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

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
    }

    private void btnFetch_Click(object sender, EventArgs e)
    {
      WeatherData.WeatherData data = new WeatherData.WeatherData(dtpDate.Value);

      _dt.Rows.Add("temp", "wind", "humidity", "pressure", "visibility");

      _dt.Rows.Add();
    }
  }
}
