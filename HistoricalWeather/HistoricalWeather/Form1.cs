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
    public FrmHistoricalData()
    {
      InitializeComponent();
    }

    private void btnFetch_Click(object sender, EventArgs e)
    {
      WeatherData.WeatherData data = new WeatherData.WeatherData(dtpDate.Value);


    }
  }
}
