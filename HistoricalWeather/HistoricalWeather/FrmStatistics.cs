using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeatherDataLib;

namespace HistoricalWeather
{
  public partial class FrmStatistics : Form
  {
    private int _Year;

    public FrmStatistics(int year)
    {
      InitializeComponent();

      _Year = year;
    }

    private void FrmStatistics_Load(object sender, EventArgs e)
    {
      DataTable statistics = WeatherData.GetStatistics(_Year);

      dgvStatistics.DataSource = statistics;
    }
  }
}
