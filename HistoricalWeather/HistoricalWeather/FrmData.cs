using System;
using System.Data;
using System.Windows.Forms;
using WeatherDataLib;

namespace HistoricalWeather
{
  public partial class FrmData : Form
  {
    private DateTime _From { get; set; }
    private DateTime _To { get; set; }

    public FrmData(DateTime from, DateTime to)
    {
      InitializeComponent();

      _From = from;
      _To = to;
    }

    private void FrmData_Load(object sender, EventArgs e)
    {
      DataTable data = WeatherData.MassFetch(_From, _To);

      dgvData.DataSource = data;
      dgvData.AutoResizeColumns();
      dgvData.RowHeadersWidth = 20;

      foreach (DataGridViewColumn column in dgvData.Columns)
        column.SortMode = DataGridViewColumnSortMode.NotSortable;
    }
  }
}
