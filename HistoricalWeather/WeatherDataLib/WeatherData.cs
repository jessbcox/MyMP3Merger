using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using Newtonsoft.Json;

namespace WeatherDataLib
{
  public class WeatherData
  {
    public static string NoDataMessage = "No data available for the given date. Try selecting a different day.";
    private const string _baseUrl = "https://www.timeanddate.com/scripts/cityajax.php?n=usa/st-louis&mode=historic&hd={0}&json=1";
    private const string _dateParams = "{0}&month={1}&year={2}";

    public static DataTable GenerateSummaryTable()
    {
      DataTable dt = new DataTable();

      dt.Columns.Add(" ");
      dt.Columns.Add("Temperature");
      dt.Columns.Add("WindSpeed");
      dt.Columns.Add("Humidity");
      dt.Columns.Add("Pressure");
      dt.Columns.Add("Visibility");

      return dt;
    }

    public DateTime Date { get; set; }
    public List<WeatherDetail> Details;

    public double? HighTemp
    {
      get
      {
        WeatherDetail detail;
        List<WeatherDetail> tempDetails;

        tempDetails = Details.Where(x => x.Temperature != null).ToList();
        detail = tempDetails.OrderByDescending(x => x.Temperature).ThenBy(x => x.Time).FirstOrDefault();

        return detail?.Temperature;
      }
    }

    public double? LowTemp
    {
      get
      {
        WeatherDetail detail;
        List<WeatherDetail> tempDetails;

        tempDetails = Details.Where(x => x.Temperature != null).ToList();
        detail = tempDetails.OrderBy(x => x.Temperature).ThenBy(x => x.Time).FirstOrDefault();

        return detail?.Temperature;
      }
    }

    public WeatherData(DateTime date)
    {
      Date = date;
      string html = "";
      Details = new List<WeatherDetail>();

      using (WebClient client = new WebClient())
      {
        string urlParams;

        if (date > DateTime.Now.AddDays(-3))
          urlParams = date.ToString("yyyyMMdd");
        else
          urlParams = string.Format(_dateParams, date.ToString("yyyyMMdd"), date.Month, date.Year);

        string url = string.Format(_baseUrl, urlParams);

        try
        {
          html = client.DownloadString(url);
        }
        catch (Exception e)
        {
          html = "No data available for the given date";
        }
      }

      if (html.Contains("No data available for the given date"))
        return;

      string html2 = html.TrimStart('[').TrimEnd(']');

      dynamic json = JsonConvert.DeserializeObject(html);
      string jsonStr = json.ToString().Replace(Environment.NewLine, "");

      while (jsonStr.IndexOf("  ") > -1)
        jsonStr = jsonStr.Replace("  ", "");

      jsonStr = jsonStr.Replace("[", "").Replace("]", "").Replace("\\", "").Replace("{", "").Replace("}", "").Replace(", ", ",").Replace(": ", ":");
      bool moreData = true;
      bool firstLine = true;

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

        Details.Add(new WeatherDetail(line, firstLine));

        if (firstLine)
          firstLine = false;
      }
    }

    public void LoadSummary(DataTable summary)
    {
      summary.Rows.Clear();

      summary.Rows.Add(GetSummaryRow(SummaryType.High));
      summary.Rows.Add(GetSummaryRow(SummaryType.Low));
    }

    public object[] GetSummaryRow(SummaryType type)
    {
      if (type == SummaryType.Average)
        throw new NotImplementedException();

      string temp = "";
      string windSpeed = "";
      string humidity = "";
      string pressure = "";
      string visibility = "";

      if (Details.Any())
      {
        WeatherDetail detail;
        List<WeatherDetail> tempDetails;

        #region Temperature
        tempDetails = Details.Where(x => x.Temperature != null).ToList();
        detail = type == SummaryType.High
          ? tempDetails.OrderByDescending(x => x.Temperature).ThenBy(x => x.Time).FirstOrDefault()
          : tempDetails.OrderBy(x => x.Temperature).ThenBy(x => x.Time).FirstOrDefault();
        if (detail == null)
          detail = Details.OrderBy(x => x.Time).First();
        temp = $"{detail.Temperature} °F ({detail.Time:h:mm tt})";
        #endregion

        #region Wind Speed
        tempDetails = Details.Where(x => x.WindSpeed != null).ToList();
        detail = type == SummaryType.High
          ? tempDetails.OrderByDescending(x => x.WindSpeed).ThenBy(x => x.Time).FirstOrDefault()
          : tempDetails.OrderBy(x => x.WindSpeed).ThenBy(x => x.Time).FirstOrDefault();
        if (detail == null)
          detail = Details.OrderBy(x => x.Time).First();
        windSpeed = $"{detail.WindSpeed} mph ({detail.Time:h:mm tt})";
        #endregion

        #region Humidity
        tempDetails = Details.Where(x => x.Humidity != null).ToList();
        detail = type == SummaryType.High
          ? tempDetails.OrderByDescending(x => x.Humidity).ThenBy(x => x.Time).FirstOrDefault()
          : tempDetails.OrderBy(x => x.Humidity).ThenBy(x => x.Time).FirstOrDefault();
        if (detail == null)
          detail = Details.OrderBy(x => x.Time).First();
        humidity = $"{detail.Humidity}% ({detail.Time:h:mm tt})";
        #endregion

        #region Pressure
        tempDetails = Details.Where(x => x.Pressure != null).ToList();
        detail = type == SummaryType.High
          ? tempDetails.OrderByDescending(x => x.Pressure).ThenBy(x => x.Time).FirstOrDefault()
          : tempDetails.OrderBy(x => x.Pressure).ThenBy(x => x.Time).FirstOrDefault();
        if (detail == null)
          detail = Details.OrderBy(x => x.Time).First();
        pressure = $"{detail.Pressure} \"Hg ({detail.Time:h:mm tt})";
        #endregion

        #region Visibility
        tempDetails = Details.Where(x => x.Visibility != null).ToList();
        detail = type == SummaryType.High
          ? tempDetails.OrderByDescending(x => x.Visibility).ThenBy(x => x.Time).FirstOrDefault()
          : tempDetails.OrderBy(x => x.Visibility).ThenBy(x => x.Time).FirstOrDefault();
        if (detail == null)
          detail = Details.OrderBy(x => x.Time).First();
        visibility = $"{detail.Visibility} mi ({detail.Time:h:mm tt})";
        #endregion
      }

      return new[] { type.ToString(), temp, windSpeed, humidity, pressure, visibility };
    }

    public void LoadDetails(DataTable details)
    {
      details.Rows.Clear();

      Details.ForEach(x => details.Rows.Add(x.GetDetailRow()));
    }

    public static DataTable GetStatistics(int year)
    {
      List<double> temps = new List<double>()//;
      { -20, -18, -15, -7, 0, 9, 12, 13, 16, 17, 20, 22, 22, 22, 23, 23, 23, 23, 23, 23, 24, 24, 25, 25, 26, 26, 27, 29, 29, 30, 30, 30, 31, 31, 31, 31, 31, 31, 31, 32, 32, 32, 33, 33, 33, 33, 34, 34, 34, 34, 34, 34, 34, 34, 36, 37, 37, 37, 37, 37, 37, 38, 38, 38, 38, 38, 38, 38, 38, 39, 39, 39, 39, 40, 40, 40, 40, 40, 41, 41, 41, 41, 41, 42, 42, 42, 43, 43, 43, 43, 44, 44, 44, 44, 44, 45, 45, 45, 45, 45, 45, 45, 45, 46, 47, 47, 47, 47, 48, 48, 48, 48, 50, 50, 51, 51, 52, 52, 52, 52, 53, 53, 54, 54, 54, 55, 56, 56, 56, 58, 58, 59, 59, 59, 59, 60, 61, 61, 62, 62, 62, 62, 63, 64, 64, 65, 65, 65, 66, 72, 72, 74, 82, 85, 90, 93, 99, 101, 107, 110, 150 };

      DateTime d1 = new DateTime(year, 1, 1);
      DateTime d2 = new DateTime(year + 1, 1, 1);
      DateTime date = d1;

      //while (date != d2)
      //{
      //  WeatherData data = new WeatherData(date);

      //  if (data.HighTemp != null)
      //    temps.Add((double)data.HighTemp);

      //  if (data.LowTemp != null)
      //    temps.Add((double)data.LowTemp);

      //  date = date.AddDays(1);
      //}

      //temps.Sort();

      List<double> ranges = new List<double> { -100, 0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110 };
      var grouppedItems = temps.GroupBy(x => ranges.LastOrDefault(i => i <= x));
      DataTable statistics = new DataTable();
      statistics.Columns.Add("Label");
      statistics.Columns.Add("Count");

      foreach (var group in grouppedItems)
      {
        string groupName = "[Not Set]";

        switch (group.Key)
        {
          case -100:
            groupName = "Below 0";
            break;
          case 0:
            groupName = "0-9";
            break;
          case 10:
            groupName = "10-19";
            break;
          case 20:
            groupName = "20-29";
            break;
          case 30:
            groupName = "30-39";
            break;
          case 40:
            groupName = "40-49";
            break;
          case 50:
            groupName = "50-59";
            break;
          case 60:
            groupName = "60-69";
            break;
          case 70:
            groupName = "70-79";
            break;
          case 80:
            groupName = "80-89";
            break;
          case 90:
            groupName = "90-99";
            break;
          case 100:
            groupName = "100-109";
            break;
          case 110:
            groupName = "110+";
            break;
        }

        statistics.Rows.Add(groupName, group.Count());
      }

      return statistics;
    }
  }
}
