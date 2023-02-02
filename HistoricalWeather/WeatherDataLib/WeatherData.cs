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

    public WeatherData(DateTime date)
    {
      Date = date;
      string html;
      List<WeatherDetail> details = new List<WeatherDetail>();

      using (WebClient client = new WebClient())
      {
        string urlParams;

        if (date > DateTime.Now.AddDays(-3))
          urlParams = date.ToString("yyyyMMdd");
        else
          urlParams = string.Format(_dateParams, date.ToString("yyyyMMdd"), date.Month, date.Year);

        string url = string.Format(_baseUrl, urlParams);

        html = client.DownloadString(url);
      }

      if (html.Contains("No data available for the given date"))
      {
        Details = details.ToList();

        return;
      }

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

        details.Add(new WeatherDetail(line, firstLine));

        if (firstLine)
          firstLine = false;
      }

      Details = details.ToList();
    }

    public void LoadSummary(DataTable summary)
    {
      summary.Rows.Clear();

      summary.Rows.Add(GetSummaryRow(summary, SummaryType.High));
      summary.Rows.Add(GetSummaryRow(summary, SummaryType.Low));

    }

    //TODO:Maybe create an overload that doesn't take in a DataTable
    public DataRow GetSummaryRow(DataTable dt, SummaryType type)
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

      DataRow dr = dt.NewRow();
      dr.ItemArray = new[] { type.ToString(), temp, windSpeed, humidity, pressure, visibility };
      return dr;
    }

    public void LoadDetails(DataTable details)
    {
      details.Rows.Clear();

      Details.ForEach(x => details.Rows.Add(x.GetDetailRow(details)));
    }
  }
}
