using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace WeatherDataLib
{
  public class WeatherDetail
  {
    public DateTime Time { get; }
    public double? Temperature { get; }
    public string Description { get; }
    public int? WindSpeed { get; }
    public Direction WindDirection { get; }
    public int? Humidity { get; }
    public double? Pressure { get; }
    public int? Visibility { get; }

    private string _Line;
    private int _Offset = 5;

    public static DataTable GenerateDetailTable()
    {
      DataTable dt = new DataTable();

      dt.Columns.Add("Time");
      dt.Columns.Add("Temp");
      dt.Columns.Add("Weather");
      dt.Columns.Add("Wind Speed");
      dt.Columns.Add("Humidity");
      dt.Columns.Add("Pressure");
      dt.Columns.Add("Visibility");

      return dt;
    }

    public WeatherDetail(string line, bool firstLine)
    {
      _Line = line;
      List<string> parts = line.Split(',').ToList();

      if (firstLine)
      {
        parts[0] += parts[1];
        parts.RemoveAt(1);
      }

      parts = parts.Where(x => !x.StartsWith("\"s")).ToList();

      Time = DateTime.Parse(GetPartSubstring(parts[0], "m", -1));

      if (int.TryParse(GetPartSubstring(parts[2], "&"), out int temp))
        Temperature = temp;
      
      Description = GetPartSubstring(parts[3], "~", 1);

      if (int.TryParse(GetPartSubstring(parts[4], " "), out int windspeed))
        WindSpeed = windspeed;

      //Wind Direction

      if (int.TryParse(GetPartSubstring(parts[6], "%"), out int humidity))
        Humidity = humidity;

      if (double.TryParse(GetPartSubstring(parts[7], " "), out double pressure))
        Pressure = pressure;

      if (int.TryParse(GetPartSubstring(parts[8], "&"), out int visibility))
        Visibility = visibility;
    }

    private string GetPartSubstring(string part, string character, int offsetMod = 0)
    {
      int index = part.IndexOf(character) > -1 ? part.IndexOf(character) : part.Length;

      return part.Substring(_Offset, index - _Offset - offsetMod);
    }

    //TODO:Maybe create an overload that doesn't take in a DataTable
    public DataRow GetDetailRow(DataTable dt)
    {
      string time = $"{Time:h:mm tt}";
      string temp = Temperature != null ? $"{Temperature} °F" : "N/A";
      string windSpeed = WindSpeed != null ? $"{WindSpeed} mph" : "N/A";
      string humidity = Humidity != null ? $"{Humidity}%" : "N/A";
      string pressure = Pressure != null ? $"{Pressure} \"Hg" : "N/A";
      string visibility = Visibility != null ? $"{Visibility} mi" : "N/A";

      DataRow dr = dt.NewRow();
      dr.ItemArray = new[] { time, temp, Description, windSpeed, humidity, pressure, visibility };
      return dr;
    }
  }
}
