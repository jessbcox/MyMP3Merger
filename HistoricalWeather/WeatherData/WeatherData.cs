using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Data;
using System.Linq;
using System.Net;
using Newtonsoft.Json;

namespace WeatherData
{
  public class WeatherData
  {
    private const string _url = "https://www.timeanddate.com/scripts/cityajax.php?n=usa/st-louis&mode=historic&hd={0}&month={1}&year={2}&json=1";

    public DateTime Date { get; set; }
    public ImmutableList<WeatherDetail> Details;

    public WeatherData(DateTime date)
    {
      string html;

      using (WebClient client = new WebClient())
        html = client.DownloadString(string.Format(_url, date.ToString("yyyyMMdd"), date.Month, date.Year));

      string html2 = html.TrimStart('[').TrimEnd(']');

      dynamic json = JsonConvert.DeserializeObject(html);
      string jsonStr = json.ToString().Replace("\r\n", "");
      
      Date = date;

      while (jsonStr.IndexOf("  ") > -1)
        jsonStr = jsonStr.Replace("  ", "");

      jsonStr = jsonStr.Replace("[", "").Replace("]", "").Replace("\\", "").Replace("{", "").Replace("}", "").Replace(", ", ",").Replace(": ", ":");
      bool moreData = true;
      bool firstLine = true;
      List<WeatherDetail> details = new List<WeatherDetail>();

      while (moreData)
      {
        int begin = jsonStr.IndexOf(":") + 1;
        int end = jsonStr.IndexOf(",\"c");
        string line;

        moreData = end > -1;

        if (moreData)
        {
          line = jsonStr.Substring(begin, end - 4);
          jsonStr = jsonStr.Substring(end + 4);
        }
        else
        {
          line = jsonStr.Substring(begin);
          jsonStr = "";
        }

        details.Add(new WeatherDetail(line, firstLine));

        if (firstLine)
          firstLine = false;
      }

      Details = details.ToImmutableList();
    }

    public void GetHighs(DataTable dt)
    {
      WeatherDetail detail;

      //Temperature
      detail = Details.OrderByDescending(x => x.)
      string temp = Details


      //data.Details.Max(x => x.Temperature), data.Details.Max(x => x.WindSpeed), data.Details.Max(x => x.Humidity)
    }
  }
}
