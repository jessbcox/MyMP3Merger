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

      if (html.Contains("No data available for the given date"))
        throw new DataException();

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

    public DataRow GetSummaryRow(DataTable dt, SummaryType type)
    {
      if (type == SummaryType.Average)
        throw new NotImplementedException();

      WeatherDetail detail;

      //Temperature
      detail = type == SummaryType.High 
        ? Details.OrderByDescending(x => x.Temperature).ThenBy(x => x.Time).First() 
        : Details.OrderBy(x => x.Temperature).ThenBy(x => x.Time).First();
      string temp = $"{detail.Temperature} °F ({detail.Time:h:mm tt})";

      //Wind Speed
      detail = type == SummaryType.High
        ? Details.OrderByDescending(x => x.WindSpeed).ThenBy(x => x.Time).First()
        : Details.OrderBy(x => x.WindSpeed).ThenBy(x => x.Time).First();
      string windSpeed = $"{detail.WindSpeed} mph ({detail.Time:h:mm tt})";

      //Humidity
      detail = type == SummaryType.High
        ? Details.OrderByDescending(x => x.Humidity).ThenBy(x => x.Time).First()
        : Details.OrderBy(x => x.Humidity).ThenBy(x => x.Time).First();
      string humidity = $"{detail.Humidity}% ({detail.Time:h:mm tt})";

      //Pressure
      detail = type == SummaryType.High
        ? Details.OrderByDescending(x => x.Pressure).ThenBy(x => x.Time).First()
        : Details.OrderBy(x => x.Pressure).ThenBy(x => x.Time).First();
      string pressure = $"{detail.Pressure} \"Hg ({detail.Time:h:mm tt})";

      //Visibility
      detail = type == SummaryType.High
        ? Details.OrderByDescending(x => x.Visibility).ThenBy(x => x.Time).First()
        : Details.OrderBy(x => x.Visibility).ThenBy(x => x.Time).First();
      string visibility = $"{detail.Visibility} mi ({detail.Time:h:mm tt})";

      DataRow dr = dt.NewRow();
      dr.ItemArray = new[] {type.ToString(), temp, windSpeed, humidity, pressure, visibility};
      return dr;
    }
  }
}
