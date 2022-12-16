using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace HistoricalWeather
{
  public partial class FrmHistoricalData : Form
  {
    private const string _url = "https://www.timeanddate.com/scripts/cityajax.php?n=usa/st-louis&mode=historic&hd={0}&month={1}&year={2}&json=1";

    public FrmHistoricalData()
    {
      InitializeComponent();
    }

    private void btnFetch_Click(object sender, EventArgs e)
    {
      string html;

      using (WebClient client = new WebClient())
        html = client.DownloadString(string.Format(_url, dtpDate.Value.ToString("yyyyMMdd"), dtpDate.Value.Month, dtpDate.Value.Year));

      html = html.Replace("c:", "\"c\":").Replace("h:", "\"h\":").Replace("s:", "\"s\":");//.TrimStart('[').TrimEnd(']')


      dynamic json = JsonConvert.DeserializeObject(html);
      dynamic json2 = json[0];



      //string data = html.Split('\n').FirstOrDefault(x => x.StartsWith("var data="));
      //data = data.Substring(data.IndexOf("{"));
      //data = data.Substring(0, data.LastIndexOf("}") + 1);

      //dynamic json = JsonConvert.DeserializeObject(data);

      //var detail = json["detail"];
      //var temp = json["temp"];
    }
  }
}
